using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game.Services;
using UnityEngine;

namespace Blackjack.Game
{
    /// <summary>The round: entering a table, betting, dealing, the paced NPC and dealer turns, and what a settlement triggers.</summary>
    public sealed partial class GameController
    {
        public const float NpcDecisionLead = 0.52f;
        public const float DealerRevealPause = 2f;
        private const float NpcHitPause = 0.6f;
        private const float NpcStandPause = 0.48f;
        private const float NpcHandOverPause = 0.38f;
        private const float DealerDrawPause = 0.6f;
        private const float DealerSettlePause = 0.48f;
        private const float ReviewPromptDelay = 1.5f;

        private TimerHandle _npcTimer, _dealerTimer, _reviewTimer;
        private bool _reviewPending;
        // True from a rewarded video's show call until it closes: the review card must never land on top of an ad.
        private bool _fullscreenAd;
        private IReadOnlyDictionary<string, bool> _flags = new Dictionary<string, bool>();

        private bool FlagEnabled(string flag) => !_flags.TryGetValue(flag, out var on) || on;

        private IReadOnlyList<string> SeatNames() =>
            Roster.TableSeats(State.Friends, Round.Stake?.Key).Select(f => f.FirstName).ToList();

        // ---- table entry ----------------------------------------------------------------------------

        public void EnterTable(TableStake stake)
        {
            if (!Levels.IsUnlocked(stake.Key, Level))
            {
                Report(AnalyticsEvent.TableLocked, ("stake", stake.Key), ("needs_level", Levels.UnlockLevel(stake.Key)), ("level", Level));
                ShowToast(Loc.T("toastTableLocked", ("level", Levels.UnlockLevel(stake.Key))));
                return;
            }
            // A dealer beat left over from leaving mid-turn must never draw into the new round.
            Cancel(ref _dealerTimer);
            Cancel(ref _dealerTotalTimer);
            Set(s => s with
            {
                Screen = AppScreen.Table,
                Round = RoundEngine.EnterTable(s.Round, stake, _rng),
            });
            PrepareNames();
            // Publish table presence at once rather than waiting up to a minute for the heartbeat.
            ReportScore();
            _svc.Analytics.LogEvent(AnalyticsEvent.TableEntered, new Dictionary<string, object> { ["stake"] = stake.Key });
        }

        public void ExitTable()
        {
            Cancel(ref _npcTimer);
            Cancel(ref _dealerTimer);
            Cancel(ref _dealerTotalTimer);
            FinishHandWithoutPacing();
            StopTableSpeech();
            // Leaving a tournament ends it: paid if its last hand has settled, forfeited otherwise. Counts the last hand either way.
            if (EndEventIfDue(leaving: true)) return;
            Set(s => s with
            {
                Screen = AppScreen.Lobby, TableMenuOpen = false, TableChatOpen = false, Round = RoundEngine.SetActingSeat(s.Round, null),
            });
            ReportScore();
        }

        /// <summary>
        /// Leaving mid-hand: the bet is already on the table, so the hero stands on what they hold and the hand plays out at once.
        /// </summary>
        private void FinishHandWithoutPacing()
        {
            if (Round.Phase is RoundPhase.Betting or RoundPhase.Settlement) return;
            var prev = Round;
            var hand = prev;
            if (hand.Phase == RoundPhase.Insurance)
            {
                hand = RoundEngine.DeclineInsurance(hand, SeatNames());
                if (hand.Phase == RoundPhase.Settlement)
                {
                    SetRound(_ => hand);
                    OnSettled(prev, hand, holeJustRevealed: false);
                    return;
                }
            }
            if (hand.Phase == RoundPhase.Npcs) hand = RoundEngine.HandOverAfterSeats(RoundEngine.PlaySeats(hand, _shoe, RoundPhase.Npcs));
            while (hand.Phase == RoundPhase.Playing) hand = RoundEngine.Stand(hand);
            SetRound(_ => hand);
            if (hand.Phase == RoundPhase.NpcsAfter) FinishSeatsAfterHeroWithoutPacing();
            else FinishDealerWithoutPacing();
        }

        // ---- betting --------------------------------------------------------------------------------

        public void PlaceBet(int amount)
        {
            var result = RoundEngine.PlaceBet(Round, amount);
            if (!result.Accepted) { ToastForRejection(result); return; }
            if (result.State == Round) return;
            SetRound(_ => result.State);
            PlaySfx(GameSfx.Chip);
            HapticSelection();
        }

        public void ClearBet()
        {
            if (Round.Bet == 0 && Round.Side == SideGame.None) return;
            SetRound(RoundEngine.ClearBet);
            HapticLight();
        }

        public void BetAllIn()
        {
            var result = RoundEngine.BetAllIn(Round);
            if (!result.Accepted) { ToastForRejection(result); return; }
            if (result.State == Round) return;
            SetRound(_ => result.State);
            PlaySfx(GameSfx.Chip);
            HapticMedium();
        }

        /// <summary>Re-stakes the last bet and deals in one tap.</summary>
        public void RebetAndDeal()
        {
            var result = RoundEngine.Rebet(Round);
            if (!result.Accepted) { ToastForRejection(result); return; }
            if (result.State == Round) return;
            SetRound(_ => result.State);
            PlaySfx(GameSfx.Chip);
            HapticSelection();
            DealRound();
        }

        private void ToastForRejection(BetResult r)
        {
            Report(AnalyticsEvent.BetRejected, ("reason", r.Rejection.ToString()), ("stake", Round.Stake?.Key ?? "none"), ("chips", Round.Chips));
            switch (r.Rejection)
            {
                case Rejection.NotEnoughChips: ShowToast(Loc.Or("toastNotEnoughChips", "Not enough chips")); break;
                case Rejection.TableMaximum:
                    ShowToast(Loc.Or("toastTableMax", "Table maximum is ${amount}", ("amount", TableCatalog.FormatChips(r.Limit)))); break;
                case Rejection.TableMinimum:
                    ShowToast(Loc.Or("toastTableMin", "Table minimum is ${amount}", ("amount", TableCatalog.FormatChips(r.Limit)))); break;
            }
        }

        // ---- dealing --------------------------------------------------------------------------------

        public int ShuffleCount => _shoe.Shuffles;
        private float Pace => Club.Speed == 1 ? 1.45f : Club.Speed == 2 ? .48f : 1f;
        public void ChooseSide(SideGame side)
        {
            if (Round.Phase != RoundPhase.Betting) return;
            int required = SideWager.Cost + Math.Max(Round.Bet, Round.Stake?.Min ?? 25);
            if (side != SideGame.None && Round.Chips < required)
            {
                ShowToast(Loc.T("gameMinimum", ("amount", required)));
                return;
            }
            SetRound(r => r with { Side = side });
        }

        public void DealRound()
        {
            if (!RoundEngine.CanDeal(Round)) return;
            StopTableSpeech();
            PrepareNames();
            var prev = Round;
            var sideBets = SideBetsActive;
            _dealtAt = Clock();
            var next = ApplySideBets(RoundEngine.Deal(prev, _shoe, SeatNames()), sideBets);
            PlaySfx(GameSfx.Deal);
            HapticMedium();
            Transition(prev, next, holeJustRevealed: true);
        }

        /// <summary>
        /// Applies a state produced by the engine and starts whatever the new phase calls for: the NPC turns,
        /// the dealer's turn, or the settlement effects.
        /// </summary>
        private void Transition(RoundState prev, RoundState next, bool holeJustRevealed)
        {
            SetRound(_ => next);
            switch (next.Phase)
            {
                case RoundPhase.Npcs:
                case RoundPhase.NpcsAfter: StartSeatTurns(); break;
                case RoundPhase.Playing: AnnounceTurn(); break; // Heads-Up skips the opponent phase.
                case RoundPhase.Dealer when next.Phase != prev.Phase: StartDealer(); break;
                case RoundPhase.Settlement when prev.Phase != RoundPhase.Settlement:
                    // The only way to settle straight out of a deal/insurance is a dealer natural.
                    AnnounceDealerTotal();
                    OnSettled(prev, next, holeJustRevealed);
                    break;
            }
        }

        // ---- insurance ------------------------------------------------------------------------------

        public void TakeInsurance()
        {
            var prev = Round;
            HapticSelection();
            Report(AnalyticsEvent.InsuranceAnswered, ("taken", true), ("bet", prev.Bet));
            Transition(prev, RoundEngine.TakeInsurance(prev, SeatNames()), holeJustRevealed: true);
        }

        public void DeclineInsurance()
        {
            var prev = Round;
            HapticSelection();
            Report(AnalyticsEvent.InsuranceAnswered, ("taken", false), ("bet", prev.Bet));
            Transition(prev, RoundEngine.DeclineInsurance(prev, SeatNames()), holeJustRevealed: true);
        }

        // ---- hero actions ---------------------------------------------------------------------------

        private bool CanAct => Round.Phase == RoundPhase.Playing;

        public void PlayerHit()
        {
            if (!CanAct) return;
            var prev = Round;
            ReportMove(prev, "hit");
            var next = RoundEngine.Hit(prev, _shoe);
            PlaySfx(GameSfx.Deal);
            HapticLight();
            AfterHeroAction(prev, next, announceHand: true);
        }

        public void PlayerStand()
        {
            if (!CanAct) return;
            var prev = Round;
            ReportMove(prev, "stand");
            HapticSelection();
            AfterHeroAction(prev, RoundEngine.Stand(prev), announceHand: false);
        }

        public void PlayerDouble()
        {
            if (!CanAct || !RoundEngine.CanDouble(Round)) return;
            var prev = Round;
            ReportMove(prev, "double");
            var next = RoundEngine.Double(prev, _shoe);
            PlaySfx(GameSfx.Deal);
            HapticMedium();
            AfterHeroAction(prev, next, announceHand: true);
        }

        public void PlayerSplit()
        {
            if (!CanAct || !RoundEngine.CanSplit(Round)) return;
            var prev = Round;
            ReportMove(prev, "split");
            var next = RoundEngine.Split(prev, _shoe);
            PlaySfx(GameSfx.Deal);
            HapticMedium();
            AfterHeroAction(prev, next, announceHand: true);
        }

        public void PlayerSurrender()
        {
            if (!CanAct || !RoundEngine.CanSurrender(Round)) return;
            var prev = Round;
            ReportMove(prev, "surrender");
            HapticLight();
            AfterHeroAction(prev, RoundEngine.Surrender(prev), announceHand: false);
        }

        /// <summary>
        /// Applies a hero move, says the resulting total, and hands over to the dealer once every hand is done.
        /// When play moves to the second split hand its total is announced too, so the circle on screen and the
        /// last thing spoken never disagree.
        /// </summary>
        private void AfterHeroAction(RoundState prev, RoundState next, bool announceHand)
        {
            SetRound(_ => next);
            var played = next.Hands[prev.ActiveHandIndex];
            if (played.Status == HandStatus.Busted)
            {
                // A split can advance to the next hand immediately. Keep its total separate.
                Cancel(ref _potTimer);
                Cancel(ref _handTotalTimer);
                AnnounceBust(State.DisplayName, hero: true);
            }
            else if (announceHand) AnnounceHandTotal(played.Cards);
            else if (next.Phase == RoundPhase.Dealer)
            {
                // A quick stand can beat the opening announcement. Call it before Maya reveals her hand.
                var pending = _potTimer?.Active == true || _handTotalTimer?.Active == true;
                Cancel(ref _potTimer);
                Cancel(ref _handTotalTimer);
                if (pending && played.Status == HandStatus.Stood) AnnounceHandTotal(played.Cards);
            }
            if (next.ActiveHandIndex != prev.ActiveHandIndex && next.Phase == RoundPhase.Playing)
                AnnounceHandTotal(next.ActiveHand.Cards);
            if (next.Phase == RoundPhase.NpcsAfter && prev.Phase != RoundPhase.NpcsAfter) StartSeatTurns();
            else if (next.Phase == RoundPhase.Dealer && prev.Phase != RoundPhase.Dealer) StartDealer();
        }

        // ---- opponent seats -------------------------------------------------------------------------

        /// <summary>
        /// Paces the seats of the current phase one decision at a time: every opponent seat plays in
        /// <see cref="RoundPhase.Npcs"/>, before the hero, who acts last (<see cref="RoundPhase.NpcsAfter"/> is empty).
        /// </summary>
        private void StartSeatTurns()
        {
            var seats = RoundEngine.SeatsActingIn(Round.Phase, Round.NpcSeats.Count).ToList();
            StepNpc(seats, 0);
        }

        /// <summary>
        /// "Skip to my turn": the seats still to act before the hero play out at once, from the same shoe and by the same rule
        /// as the paced turns, so only the waiting changes.
        /// </summary>
        public void SkipToMyTurn()
        {
            if (Round.Phase != RoundPhase.Npcs) return;
            Cancel(ref _npcTimer);
            SetRound(r => RoundEngine.PlaySeats(r, _shoe, RoundPhase.Npcs));
            _svc.Analytics.LogEvent(AnalyticsEvent.SeatsSkipped);
            HandOverAfterSeats();
        }

        private void StepNpc(IReadOnlyList<int> seats, int k)
        {
            if (State.Screen != AppScreen.Table) return;
            if (k >= seats.Count)
            {
                _npcTimer = After(NpcHandOverPause * Pace, FinishSeatTurns);
                return;
            }
            var seat = seats[k];
            SetRound(r => RoundEngine.SetActingSeat(r, seat));
            _npcTimer = After(NpcDecisionLead * Pace, () => NpcDecide(seats, k));
        }

        private void NpcDecide(IReadOnlyList<int> seats, int k)
        {
            if (State.Screen != AppScreen.Table) return;
            var index = seats[k];
            SetRound(r => RoundEngine.NpcAct(r, _shoe, index));
            var seat = Round.NpcSeats[index];
            if (!seat.Done)
            {
                _npcTimer = After(NpcHitPause * Pace, () => NpcDecide(seats, k));
                return;
            }

            var name = SeatNames()[index];
            var bust = seat.Action == "BUST";
            double? end;
            if (bust)
            {
                end = AnnounceBust(name);
                HapticLight();
            }
            else
            {
                end = VoiceAllowed ? _svc.Sound.PlayWords(TotalWords(name, seat.Cards)) : null;
                HapticSelection();
            }

            // A following bust can interrupt speech. Give each seat time to finish its call.
            double pause = (bust ? NpcHitPause : NpcStandPause) * Pace;
            if (end.HasValue) pause = Math.Max(pause, end.Value - Clock() - NpcDecisionLead * Pace);
            _npcTimer = After(pause, () => StepNpc(seats, k + 1));
        }

        private void FinishSeatTurns()
        {
            if (Round.Phase == RoundPhase.Npcs) HandOverAfterSeats();
            else if (Round.Phase == RoundPhase.NpcsAfter)
            {
                SetRound(RoundEngine.HandOverToDealer);
                StartDealer();
            }
        }

        /// <summary>
        /// Action passes to the hero once the first-base seats have played — unless they have nothing to decide
        /// (a natural), in which case the third-base seats play on.
        /// </summary>
        private void HandOverAfterSeats()
        {
            var prev = Round;
            SetRound(RoundEngine.HandOverAfterSeats);
            if (Round.Phase == RoundPhase.NpcsAfter) StartSeatTurns();
            else if (Round.Phase == RoundPhase.Dealer && prev.Phase != RoundPhase.Dealer) StartDealer();
            else if (Round.Phase == RoundPhase.Playing) NotifyPlayerTurn();
        }

        // ---- dealer ---------------------------------------------------------------------------------

        /// <summary>
        /// Reveals the hole card and hands the stage over before drawing, so the flip is its own beat. The
        /// dealer is paced like an NPC: it also waits out its own call-out before touching the next card.
        /// </summary>
        private void StartDealer()
        {
            if (Round.Phase != RoundPhase.Dealer) SetRound(RoundEngine.BeginDealer);
            // A natural skips the player's turn, including its opening call.
            if (Round.ActiveHand.Status == HandStatus.Blackjack) AnnounceHandTotal(Round.ActiveHand.Cards);
            DealerBeat(DealerRevealPause, DealerRevealVoiceLead, opening: true);
        }

        private void DealerBeat(float floor, float lead = DealerVoiceLead, bool opening = false)
        {
            Cancel(ref _dealerTimer);
            Cancel(ref _dealerTotalTimer);
            floor *= Pace;
            var floorEndsAt = Clock() + floor;
            _dealerTimer = After(floor, DealerDrawStep);

            var words = DealerTotalWords(opening);
            if (words == null) return;

            _dealerTotalTimer = After(lead, () =>
            {
                if (!VoiceAllowed) return;
                var endsAt = _svc.Sound.PlayWords(words);
                if (endsAt == null) return;
                // Only ever pushes the next card back, never pulls it forward.
                var until = endsAt.Value + DealerVoiceTail;
                if (until <= floorEndsAt) return;
                if (Round.Phase != RoundPhase.Dealer) return;
                Cancel(ref _dealerTimer);
                _dealerTimer = After(Math.Max(0, until - Clock()), DealerDrawStep);
            });
        }

        private void DealerDrawStep()
        {
            // If the player walked away mid-turn, finish at once: pacing is a nicety, settling is not optional.
            if (State.Screen != AppScreen.Table) { FinishDealerWithoutPacing(); return; }

            if (!RoundEngine.DealerShouldHit(Round.DealerHand))
            {
                Cancel(ref _dealerTimer);
                _dealerTimer = After(DealerSettlePause * Pace, () =>
                {
                    if (Round.Phase != RoundPhase.Dealer) return;
                    Settle(holeJustRevealed: false);
                });
                return;
            }

            SetRound(r => RoundEngine.DealerDraw(r, _shoe));
            PlaySfx(GameSfx.Deal);
            DealerBeat(DealerDrawPause);
        }

        private void FinishSeatsAfterHeroWithoutPacing()
        {
            SetRound(r => RoundEngine.HandOverToDealer(RoundEngine.PlaySeats(r, _shoe, RoundPhase.NpcsAfter)));
            FinishDealerWithoutPacing();
        }

        private void FinishDealerWithoutPacing()
        {
            var hand = Round;
            while (RoundEngine.DealerShouldHit(hand.DealerHand)) hand = RoundEngine.DealerDraw(hand, _shoe);
            SetRound(_ => hand with { HoleRevealed = true });
            Settle(holeJustRevealed: false);
        }

        private void Settle(bool holeJustRevealed)
        {
            var prev = Round;
            var next = Settlement.Settle(prev with { HoleRevealed = true }, SeatNames());
            SetRound(_ => next);
            OnSettled(prev, next, holeJustRevealed);
        }

        // ---- what a settlement triggers -------------------------------------------------------------

        private void OnSettled(RoundState prev, RoundState next, bool holeJustRevealed)
        {
            var heroBlackjack = next.Message.StartsWith("Blackjack");
            var heroTakesPot = next.SweepInfo != null && next.SweepInfo.HeroTook;

            // Tone first, then a spoken result — every outcome gets one, a push included.
            if (heroBlackjack)
            {
                PlayOutcomeTone(GameSfx.Blackjack, holeJustRevealed);
                if (heroTakesPot) CelebrateSweep();
                HapticCelebrate();
            }
            else if (next.MessageType == MessageType.Win)
            {
                PlayOutcomeTone(GameSfx.Win, holeJustRevealed);
                if (heroTakesPot)
                {
                    CelebrateSweep();
                    HapticCelebrate();
                }
                else
                {
                    HapticMedium();
                }
            }
            else if (next.MessageType == MessageType.Lose)
            {
                PlayOutcomeTone(GameSfx.Lose, holeJustRevealed);
                HapticLight();
            }
            else
            {
                PlayOutcomeTone(GameSfx.Push, holeJustRevealed);
                HapticSelection();
            }

            PlayResult(next);

            // Hourly/daily buckets roll over when the clock period changed, then absorb this round's net result.
            var now = _now();
            var hourKey = Points.HourKeyOf(now);
            var dayKey = Points.DayKeyOf(now);
            // Tournament chips are not the player's own, so they never reach the friends' race.
            var raceNet = InTournament ? 0 : next.RoundNet;
            var heroHourly = Points.Rolled(State.HeroHourlyPoints, State.HeroHourKey, hourKey) + raceNet;
            var heroDaily = Points.Rolled(State.HeroDailyPoints, State.HeroDayKey, dayKey) + raceNet;
            var advanced = PlayStreak.Advance(State.PlayDayStreak, State.LastPlayDayKey, now);
            var streakExtended = advanced.Streak != State.PlayDayStreak;

            Set(s => s with
            {
                Club = s.Club.Earn(next, ClubDay, _clubRandom),
                HeroHourlyPoints = heroHourly,
                HeroDailyPoints = heroDaily,
                HeroHourKey = hourKey,
                HeroDayKey = dayKey,
                PlayDayStreak = advanced.Streak,
                LastPlayDayKey = advanced.DayKey,
            });
            if (streakExtended && advanced.Streak > 1)
                ShowToast(Loc.Or("toastPlayStreak", "Day {days} play streak", ("days", advanced.Streak)));
            if (streakExtended) SyncStreakReminder();

            OnMetaSettled(prev, next);
            ReportScore();
            ScheduleSave();
            LogSettlementAnalytics(prev, next, heroTakesPot);
            if (next.MessageType == MessageType.Win)
            {
                var big = ReviewPrompt.IsBigWin(prev, next);
#if BJ_QA_NOTIF
                big |= QaForceBigWin;
#endif
                MaybeAskForReview(big);
                MaybeAskNotifPermission();
            }
        }

        private void LogSettlementAnalytics(RoundState prev, RoundState next, bool heroTakesPot)
        {
            ReportHand(prev, next, heroTakesPot);

            var before = prev.Stats.HandsPlayed;
            foreach (var milestone in new[] { 1, 3, 10, 25, 50, 100 })
                if (before < milestone && next.Stats.HandsPlayed >= milestone)
                    Report(milestone == 1 ? AnalyticsEvent.FirstHand : milestone == 10 ? AnalyticsEvent.TenHands : AnalyticsEvent.HandsMilestone, ("hands", milestone));

            if (!State.TutorialDismissed && State.TutorialRoundsSeen == Tutorial.Rounds - 1 && !State.TutorialCompletionLogged)
            {
                Set(s => s with { TutorialCompletionLogged = true });
                ScheduleSave();
                _svc.Analytics.LogEvent(AnalyticsEvent.TutorialComplete);
            }
        }

        /// <summary>Ask once a big win's result has been on screen a moment. Only an actual attempt starts the cooldown.</summary>
        private void MaybeAskForReview(bool bigWin)
        {
            if (_reviewPending || !FlagEnabled(FeatureFlag.ReviewPrompt)) return;
            if (!ReviewPrompt.ShouldPrompt(bigWin, _now(), State.FirstSeenAtMs, State.ReviewLastAttemptAtMs,
                    State.ReviewRequestCount, State.ReviewLastRequestSucceeded, _sessions)) return;

            _reviewPending = true;
            _reviewTimer = After(ReviewPromptDelay, () =>
            {
                if (_fullscreenAd || State.Screen != AppScreen.Table || Round.Phase != RoundPhase.Settlement) { _reviewPending = false; return; }
                Set(s => s with
                {
                    ReviewLastAttemptAtMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    ReviewLastRequestSucceeded = false,
                });
                _svc.Store.Save(Snapshot());
                UnityEngine.Debug.Log("[Review] big win: requesting the Google Play in-app review");
                _svc.Analytics.LogEvent(AnalyticsEvent.ReviewPrompted, new Dictionary<string, object> { ["hands"] = State.Round.Stats.HandsPlayed });
                _svc.Review.Request(completed =>
                {
                    _reviewPending = false;
                    Set(s => s with
                    {
                        ReviewPromptShown = s.ReviewPromptShown || completed,
                        ReviewLastRequestSucceeded = completed,
                        ReviewRequestCount = s.ReviewRequestCount + (completed ? 1 : 0),
                    });
                    ScheduleSave();
                    _svc.Analytics.LogEvent(AnalyticsEvent.ReviewRequestResult,
                        new Dictionary<string, object> { ["outcome"] = completed ? "request_completed" : "unavailable_or_failed" });
                });
            });
        }

        // ---- next hand / tutorial / rebuy -----------------------------------------------------------

        private void StopTableSpeech()
        {
            CancelVoiceTimers();
            _svc.Sound.SilenceVoice();
        }

        public void NextHand()
        {
            StopTableSpeech();
            if (EndEventIfDue(leaving: false)) return;
            // The tutorial advances here rather than at settlement, so the last card of a hand is still the recap.
            var tutorialSeen = Math.Min(State.TutorialRoundsSeen + 1, Tutorial.Rounds);
            var tutorialAdvanced = tutorialSeen != State.TutorialRoundsSeen;

            // Table chat only invents filler once there are real people in the group to talk to.
            var chat = State.ChatMessages.ToList();
            if (State.FriendsAreLive && State.Friends.Count > 0)
            {
                var speaker = State.Friends[_rng.Next(State.Friends.Count)].Name;
                var text = ChatPool[_rng.Next(ChatPool.Length)];
                chat.Add(new ChatMessage(speaker, text, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
            }

            Set(s => s with
            {
                Round = RoundEngine.NextHand(s.Round, _rng),
                ChatMessages = Trim(chat),
                TutorialRoundsSeen = tutorialSeen,
            });
            // Only the first few hands move this, so veterans pay no extra disk write.
            if (tutorialAdvanced) ScheduleSave();
            MaybeOfferLowChips();
        }

        /// <summary>
        /// The result sheet's "Deal $X again": Next Hand, then the same stake dealt, in one tap. The low-chips offer
        /// comes on this tap exactly as on Next Hand; when it opens, nothing is dealt and the player is left at betting.
        /// </summary>
        public void NextHandAndRebet()
        {
            var alreadyOffered = _lowChipsOffered;
            NextHand();
            if (_lowChipsOffered && !alreadyOffered) return;
            RebetAndDeal();
        }

        public static readonly string[] ChatPool = { "Nice hand!", "GG", "So close!", "Let's go!", "Tough beat", "Wow, 21!" };

        public void SkipTutorial()
        {
            if (State.TutorialDismissed) return;
            _svc.Analytics.LogEvent(AnalyticsEvent.TutorialSkipped, new Dictionary<string, object> { ["lesson"] = State.TutorialRoundsSeen + 1 });
            Set(s => s with { TutorialDismissed = true });
            ScheduleSave();
            HapticSelection();
            ShowToast(Loc.Or("toastTutorialOff", "Tutorial off — replay it any time from Settings"));
        }

        public void RestartTutorial()
        {
            Set(s => s with { TutorialRoundsSeen = 0, TutorialDismissed = false });
            ScheduleSave();
            HapticSelection();
            ShowToast(Loc.Or("toastTutorialOn", "Tutorial on — deal a hand to start it"));
        }

        /// <summary>Tops the bankroll back up (never down), gated by a cooldown so running out of chips costs something.</summary>
        public void Rebuy()
        {
            if (_fullscreenAd) return;
            var now = _now();
            if (!Core.Rebuy.IsReady(State.LastRebuyAt, now))
            {
                ShowToast(Loc.Or("toastRebuyIn", "Rebuy available in {time}",
                    ("time", Core.Rebuy.CountdownLabel(State.LastRebuyAt.Value, now))));
                return;
            }
            Set(s => s with
            {
                Round = s.Round with { Chips = Math.Max(s.Round.Chips, Core.Rebuy.Chips) },
                LastRebuyAt = now,
            });
            ScheduleSave();
            ShowToast(Loc.Or("toastRebuyChips", "+{chips} rebuy chips", ("chips", TableCatalog.FormatChips(Core.Rebuy.Chips))));
            PlaySfx(GameSfx.Win);
            HapticMedium();
            _svc.Analytics.LogEvent(AnalyticsEvent.Rebuy);
        }
    }
}
