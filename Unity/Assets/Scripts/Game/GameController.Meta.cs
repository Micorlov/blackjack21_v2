using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game.Services;

namespace Blackjack.Game
{
    /// <summary>
    /// The long game around the table: daily missions, XP and levels (which open the higher tables and set the VIP club),
    /// achievements, the season track, card backs, side bets, the strategy hint and tournaments against the practice seats.
    /// The rules live in <see cref="MetaEngine"/>; this file pays the chips, shows the toasts and saves.
    /// </summary>
    public sealed partial class GameController
    {
        /// <summary>Raised when an event ends, or was left early.</summary>
        public event Action<EventResult> EventFinished;

        // Set when an event's last hand settles; paid as that hand's result sheet is cleared.
        private EventResult _eventOver;
        private bool _sideBetWonThisHand;

        public int Level => State.Meta.Level;
        public bool InTournament => State.Meta.Tournament != null;

        /// <summary>The player's own chips: during a tournament the table shows the tournament stack, and these wait aside.</summary>
        public int Bankroll => InTournament ? State.Meta.Tournament.BankrollAside : State.Round.Chips;

        private static MetaProgress MetaOnLoad(SavedGame saved)
        {
            if (saved.Meta != null) return saved.Meta with { Tournament = null };
            // A save from before levels existed: credit the hands already played, without paying the levels in one lump.
            var xp = Levels.MigratedXp(saved.Stats.HandsPlayed);
            return new MetaProgress { Xp = xp, LevelPaid = Levels.LevelOf(xp) };
        }

        private void SetMeta(Func<MetaProgress, MetaProgress> change) => Set(s => s with { Meta = change(s.Meta) });

        /// <summary>The state with chips credited to the player's own bankroll, which waits aside during a tournament.</summary>
        private static AppState Credit(AppState s, int chips) => s.Meta.Tournament != null
            ? s with { Meta = s.Meta with { Tournament = s.Meta.Tournament with { BankrollAside = s.Meta.Tournament.BankrollAside + chips } } }
            : s with { Round = s.Round with { Chips = s.Round.Chips + chips } };

        private void AddChips(int chips)
        {
            if (chips > 0) Set(s => Credit(s, chips));
        }

        /// <summary>The daily bonus with the VIP club's percentage on top.</summary>
        public int WithVip(int chips) => chips * Levels.BonusPercent(Levels.TierOf(Level)) / 100;

        // ---- after every hand -----------------------------------------------------------------------

        // The hand that just settled, waiting to be counted: rewards land as its result sheet clears, so the sheet's balance
        // is that hand's alone.
        private (RoundState prev, RoundState next, bool sideBetWon)? _pendingMetaHand;

        /// <summary>At settlement: the tournament moves on at once; missions, XP and rewards wait for <see cref="ApplyPendingMeta"/>.</summary>
        private void OnMetaSettled(RoundState prev, RoundState next)
        {
            _pendingMetaHand = (prev, next, _sideBetWonThisHand);
            _sideBetWonThisHand = false;
            if (State.Meta.Tournament is { } playing && GameEvents.ByKey(playing.EventKey) is { } e && next.Stake?.Key == e.Key)
            {
                var run = GameEvents.AfterHand(e, playing, next);
                SetMeta(m => m with { Tournament = run });
                if (GameEvents.IsOver(e, run, next.Chips)) _eventOver = GameEvents.ResultOf(e, run, next.Chips);
            }
        }

        /// <summary>Counts the settled hand (Next Hand, leaving the table, or the app going to the background).</summary>
        private void ApplyPendingMeta()
        {
            if (_pendingMetaHand is not { } hand) return;
            _pendingMetaHand = null;
            OnMetaHand(hand.prev, hand.next, hand.sideBetWon);
            ScheduleSave();
        }

        private void OnMetaHand(RoundState prev, RoundState next, bool sideBetWon)
        {
            var now = _now();
            var dayKey = Points.DayKeyOf(now);
            var facts = HandFacts.From(prev, next, GameEvents.ByKey(next.Stake?.Key)?.IsTournament ?? false, sideBetWon);
            var levelBefore = Level;
            var payout = MetaEngine.AfterHand(State.Meta, facts, next.Stats, dayKey, Season.IndexOf(now), WeeklyGoal.KeyOf(now));
            Set(s => s with { Meta = payout.Meta });
            AddChips(payout.Chips);
            if (payout.WeeklyGoalPaid) QueueToast(Loc.T("toastWeeklyGoal", ("chips", TableCatalog.FormatChips(WeeklyGoal.Chips))));

            var today = Missions.ForDay(dayKey);
            foreach (var i in payout.MissionsCompleted)
            {
                QueueToast(Loc.T("toastMissionDone", ("mission", MissionText(today[i]))));
                Report(AnalyticsEvent.MissionCompleted, ("mission", today[i].Id));
            }
            Achieved(payout.AchievementIds);
            if (payout.LevelReached > levelBefore)
            {
                QueueToast(Loc.T("toastLevelUp", ("level", payout.LevelReached), ("chips", TableCatalog.FormatChips(Levels.RewardFor(payout.LevelReached)))));
                _svc.Analytics.LogEvent(AnalyticsEvent.LevelUp, new Dictionary<string, object> { ["level"] = payout.LevelReached });
            }
        }

        private void Achieved(IEnumerable<string> ids)
        {
            foreach (var id in ids)
            {
                QueueToast(Loc.T("toastAchievement", ("name", Loc.T("ach_" + id))));
                Report(AnalyticsEvent.AchievementUnlocked, ("achievement_id", id));
            }
        }

        public static string MissionText(MissionDef m) => Loc.T("mission_" + m.Id, ("n", TableCatalog.FormatChips(m.Target)));

        // ---- missions ---------------------------------------------------------------------------------

        public void ClaimMission(int index)
        {
            var now = _now();
            var claimed = MetaEngine.ClaimMission(State.Meta.ForSeason(Season.IndexOf(now)), index, Points.DayKeyOf(now));
            if (claimed == null) return;
            var levelBefore = Level;
            var (paidMeta, achChips, ids) = MetaEngine.PayAchievements(claimed.Value.meta, State.Round.Stats);
            Set(s => s with { Meta = paidMeta });
            AddChips(claimed.Value.chips + achChips);
            ShowToast(Loc.T("toastChips", ("chips", TableCatalog.FormatChips(claimed.Value.chips))));
            Achieved(ids);
            if (Level > levelBefore)
            {
                QueueToast(Loc.T("toastLevelUp", ("level", Level), ("chips", TableCatalog.FormatChips(Levels.RewardFor(Level)))));
                Report(AnalyticsEvent.LevelUp, ("level", Level));
            }
            PlaySfx(GameSfx.Win);
            HapticMedium();
            ScheduleSave();
            _svc.Analytics.LogEvent(AnalyticsEvent.MissionClaimed, new Dictionary<string, object> { ["slot"] = index });
        }

        /// <summary>Keeps the day and the season current for the screens (a new day shows fresh missions before any hand).</summary>
        public MetaProgress CurrentMeta()
        {
            var now = _now();
            return State.Meta.ForDay(Points.DayKeyOf(now)).ForSeason(Season.IndexOf(now)).ForWeek(WeeklyGoal.KeyOf(now));
        }

        /// <summary>Missions done and waiting to be claimed: the number on the Rewards tab.</summary>
        public int MissionsToClaim
        {
            get
            {
                var m = CurrentMeta();
                var today = Missions.ForDay(m.MissionDay);
                var n = 0;
                for (var i = 0; i < today.Count; i++) if (!m.MissionClaimed[i] && m.MissionProgress[i] >= today[i].Target) n++;
                return n;
            }
        }

        // ---- card backs -------------------------------------------------------------------------------

        public void ChooseCardBack(string id)
        {
            var back = CardBacks.ById(id);
            if (!CardBacks.Owns(State.Meta, back, Level))
            {
                if (back.Price <= 0) return; // earned, not bought
                if (Bankroll < back.Price || InTournament) { ShowToast(Loc.T("toastNotEnoughChips")); return; }
                Set(s => s with
                {
                    Round = s.Round with { Chips = s.Round.Chips - back.Price },
                    Meta = s.Meta with { OwnedBacks = s.Meta.OwnedBacks.Append(back.Id).ToList() },
                });
                PlaySfx(GameSfx.Chip);
            }
            SetMeta(m => m with { CardBack = back.Id });
            ChangeClub(c => c with { Back = 0 }); // a back picked in the Club would keep covering this one
            HapticSelection();
            _svc.Analytics.LogEvent(AnalyticsEvent.CardBackChosen, new Dictionary<string, object> { ["back"] = back.Id });
            ScheduleSave();
        }

        // ---- side bets --------------------------------------------------------------------------------

        public void ToggleSideBets()
        {
            SetMeta(m => m with { SideBetsOn = !m.SideBetsOn });
            HapticSelection();
            ScheduleSave();
        }

        /// <summary>Each side bet is staked at the table minimum; with too few chips for both and the main bet they sit out.</summary>
        public int SideBetStake => Round.Stake?.Min ?? 0;

        public bool SideBetsActive => State.Meta.SideBetsOn && Round.Stake != null && Round.Chips - Round.Bet - Round.SideCost >= SideBetStake * 2;

        /// <summary>Settles both side bets on the fresh deal and reports a win at once, before anyone acts.</summary>
        private RoundState ApplySideBets(RoundState dealt, bool active)
        {
            if (!active || dealt.Hands.Count == 0 || dealt.Hands[0].Cards.Count < 2 || dealt.DealerHand.Count == 0) return dealt;
            var (net, best, pays) = SideBets.Settle(dealt.Hands[0].Cards, dealt.DealerHand[0], SideBetStake);
            if (pays > 0)
            {
                _sideBetWonThisHand = true;
                ShowToast(Loc.T("toastSideBet", ("hand", Loc.T("side_" + best)), ("chips", "$" + TableCatalog.FormatChips(SideBetStake * pays))));
                _svc.Analytics.LogEvent(AnalyticsEvent.SideBetWon, new Dictionary<string, object> { ["hand"] = best.ToString(), ["pays"] = pays });
            }
            // A loss is said too: the result sheet counts only the main bet, so the stakes would otherwise vanish unexplained.
            else ShowToast(Loc.T("toastSideBetLost", ("chips", "$" + TableCatalog.FormatChips(-net))));
            return dealt with { Chips = dealt.Chips + net };
        }

        // ---- strategy hint ----------------------------------------------------------------------------

        /// <summary>What basic strategy says for the active hand right now, or null outside the hero's turn.</summary>
        public Advice? CurrentAdvice() => AdviceFor(Round);

        private static Advice? AdviceFor(RoundState r)
        {
            if (r.Phase != RoundPhase.Playing || r.DealerHand.Count == 0) return null;
            return BasicStrategy.Advise(r.ActiveHand.Cards, r.DealerHand[0], RoundEngine.CanDouble(r), RoundEngine.CanSplit(r), RoundEngine.CanSurrender(r));
        }

        public void ShowHint()
        {
            var advice = CurrentAdvice();
            if (advice == null) return;
            ShowToast(Loc.T("hintToast", ("move", Loc.T("advice_" + advice.Value))));
            HapticSelection();
            _svc.Analytics.LogEvent(AnalyticsEvent.HintShown);
        }

        // ---- events -----------------------------------------------------------------------------------

        public void StartEvent(GameEvent e)
        {
            var dayKey = Points.DayKeyOf(_now());
            var meta = State.Meta;
            if (InTournament || meta.PlaysLeft(e, dayKey) <= 0) return;
            Cancel(ref _dealerTimer);
            Cancel(ref _dealerTotalTimer);
            _eventOver = null;
            Set(s => s with
            {
                Meta = s.Meta.WithPlay(e, dayKey) with
                {
                    Tournament = GameEvents.Start(e, s.Round.Chips),
                    TournamentsPlayed = s.Meta.TournamentsPlayed + (e.IsTournament ? 1 : 0),
                },
                Screen = AppScreen.Table,
                Round = RoundEngine.EnterTable(s.Round with { Chips = e.Stack }, e.Table, _rng),
            });
            ScheduleSave();
            ShowToast(EventLine(e));
            _svc.Analytics.LogEvent(AnalyticsEvent.TournamentStarted, new Dictionary<string, object> { ["event"] = e.Key });
        }

        /// <summary>The event in one line: how long it is, or what it asks for, and the most it pays.</summary>
        public static string EventLine(GameEvent e)
        {
            var prize = TableCatalog.FormatChips(e.TopPrize);
            return e.Goal == EventGoal.WinStreak
                ? Loc.T("eventLineStreak", ("n", e.Target), ("chips", prize))
                : Loc.T("eventLineHands", ("hands", e.Hands), ("chips", prize));
        }

        /// <summary>Ends the run: the bankroll comes back with any prize. Leaving early (place 0) forfeits the prize.</summary>
        private void FinishEvent(EventResult result)
        {
            var run = State.Meta.Tournament;
            if (run == null) return;
            _eventOver = null;
            var (place, prize) = (result.Place, result.Prize);
            Set(s => WithEventPaid(s, result) with { Screen = AppScreen.Lobby, TableMenuOpen = false, TableChatOpen = false });
            SetRound(r => RoundEngine.SetActingSeat(r with { Bet = 0, LastBet = 0 }, null));
            var (paidMeta, achChips, ids) = MetaEngine.PayAchievements(State.Meta, State.Round.Stats);
            Set(s => s with { Meta = paidMeta });
            AddChips(achChips);
            Achieved(ids);
            ScheduleSave();
            ReportScore();
            if (place == 1) PlaySfx(GameSfx.Blackjack);
            _svc.Analytics.LogEvent(AnalyticsEvent.TournamentFinished, new Dictionary<string, object> { ["event"] = result.Event.Key, ["place"] = place, ["prize"] = prize });
            EventFinished?.Invoke(result);
        }

        /// <summary>The event closed and its prize in the bankroll. Also what a save holds while the last result sheet is still up.</summary>
        private static AppState WithEventPaid(AppState s, EventResult result) => s with
        {
            Round = s.Round with { Chips = s.Meta.Tournament.BankrollAside + result.Prize },
            Meta = s.Meta with { Tournament = null, TournamentsWon = s.Meta.TournamentsWon + (result.Place == 1 && result.Event.IsTournament ? 1 : 0) },
        };

        /// <summary>Called by <see cref="NextHand"/> and <see cref="ExitTable"/>: true when the event ended here and took the player away.</summary>
        private bool EndEventIfDue(bool leaving)
        {
            ApplyPendingMeta();
            if (State.Meta.Tournament is not { } run) return false;
            if (_eventOver != null) { FinishEvent(_eventOver); return true; }
            if (!leaving) return false;
            FinishEvent(new EventResult(GameEvents.ByKey(run.EventKey), 0, 0, run.Wins));
            return true;
        }
    }
}
