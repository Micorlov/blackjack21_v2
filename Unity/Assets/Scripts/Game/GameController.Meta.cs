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
        /// <summary>Raised when a tournament ends (place 1-based, prize chips; place 0 means it was left early).</summary>
        public event Action<int, int> TournamentFinished;

        // Set when the last tournament hand settles; paid as that hand's result sheet is cleared.
        private (int place, int prize)? _tournamentOver;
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
            if (InTournament && next.Stake?.Key == Tournament.Table.Key)
            {
                var run = Tournament.AfterHand(State.Meta.Tournament, next);
                SetMeta(m => m with { Tournament = run });
                if (Tournament.IsOver(run, next.Chips))
                {
                    var place = Tournament.Place(next.Chips, run.BotStacks);
                    _tournamentOver = (place, Tournament.PrizeFor(place));
                }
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
            var facts = HandFacts.From(prev, next, next.Stake?.Key == Tournament.Table.Key, sideBetWon);
            var levelBefore = Level;
            var payout = MetaEngine.AfterHand(State.Meta, facts, next.Stats, dayKey, Season.IndexOf(now), WeeklyGoal.KeyOf(now));
            Set(s => s with { Meta = payout.Meta });
            AddChips(payout.Chips);
            if (payout.WeeklyGoalPaid) QueueToast(Loc.T("toastWeeklyGoal", ("chips", TableCatalog.FormatChips(WeeklyGoal.Chips))));

            var today = Missions.ForDay(dayKey);
            foreach (var i in payout.MissionsCompleted)
                QueueToast(Loc.T("toastMissionDone", ("mission", MissionText(today[i]))));
            foreach (var id in payout.AchievementIds)
                QueueToast(Loc.T("toastAchievement", ("name", Loc.T("ach_" + id))));
            if (payout.LevelReached > levelBefore)
            {
                QueueToast(Loc.T("toastLevelUp", ("level", payout.LevelReached), ("chips", TableCatalog.FormatChips(Levels.RewardFor(payout.LevelReached)))));
                _svc.Analytics.LogEvent(AnalyticsEvent.LevelUp, new Dictionary<string, object> { ["level"] = payout.LevelReached });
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
            foreach (var id in ids) QueueToast(Loc.T("toastAchievement", ("name", Loc.T("ach_" + id))));
            if (Level > levelBefore) QueueToast(Loc.T("toastLevelUp", ("level", Level), ("chips", TableCatalog.FormatChips(Levels.RewardFor(Level)))));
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

        public bool SideBetsActive => State.Meta.SideBetsOn && Round.Stake != null && Round.Chips - Round.Bet >= SideBetStake * 2;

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
        public Advice? CurrentAdvice()
        {
            var r = Round;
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

        // ---- tournaments ------------------------------------------------------------------------------

        public void StartTournament()
        {
            var dayKey = Points.DayKeyOf(_now());
            var meta = State.Meta;
            if (InTournament || meta.TournamentsLeft(dayKey) <= 0) return;
            var played = meta.TournamentDay == dayKey ? meta.TournamentsToday : 0;
            Cancel(ref _dealerTimer);
            Cancel(ref _dealerTotalTimer);
            _tournamentOver = null;
            Set(s => s with
            {
                Meta = s.Meta with
                {
                    Tournament = Core.Tournament.Start(s.Round.Chips),
                    TournamentDay = dayKey,
                    TournamentsToday = played + 1,
                    TournamentsPlayed = s.Meta.TournamentsPlayed + 1,
                },
                Screen = AppScreen.Table,
                Round = RoundEngine.EnterTable(s.Round with { Chips = Core.Tournament.Stack }, Core.Tournament.Table, _rng),
            });
            ScheduleSave();
            ShowToast(Loc.T("toastTournamentStart", ("hands", Core.Tournament.Hands)));
            _svc.Analytics.LogEvent(AnalyticsEvent.TournamentStarted);
        }

        /// <summary>Ends the run: the bankroll comes back with any prize. Leaving early (place 0) forfeits the prize.</summary>
        private void FinishTournament(int place, int prize)
        {
            var run = State.Meta.Tournament;
            if (run == null) return;
            _tournamentOver = null;
            Set(s => s with
            {
                Round = RoundEngine.SetActingSeat(s.Round with { Chips = run.BankrollAside + prize, Bet = 0, LastBet = 0 }, null),
                Meta = s.Meta with { Tournament = null, TournamentsWon = s.Meta.TournamentsWon + (place == 1 ? 1 : 0) },
                Screen = AppScreen.Lobby,
            });
            var (paidMeta, achChips, ids) = MetaEngine.PayAchievements(State.Meta, State.Round.Stats);
            Set(s => s with { Meta = paidMeta });
            AddChips(achChips);
            foreach (var id in ids) QueueToast(Loc.T("toastAchievement", ("name", Loc.T("ach_" + id))));
            ScheduleSave();
            ReportScore();
            if (place == 1) PlaySfx(GameSfx.Blackjack);
            _svc.Analytics.LogEvent(AnalyticsEvent.TournamentFinished, new Dictionary<string, object> { ["place"] = place, ["prize"] = prize });
            TournamentFinished?.Invoke(place, prize);
        }

        /// <summary>Called by <see cref="NextHand"/> and <see cref="ExitTable"/>: true when the tournament ended here and took the player away.</summary>
        private bool EndTournamentIfDue(bool leaving)
        {
            ApplyPendingMeta();
            if (!InTournament) return false;
            if (_tournamentOver is { } over) { FinishTournament(over.place, over.prize); return true; }
            if (!leaving) return false;
            FinishTournament(0, 0);
            return true;
        }
    }
}
