using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Game;
using Blackjack.Game.Services;
using NUnit.Framework;
using UnityEngine;

namespace Blackjack.Core.Tests
{
    /// <summary>The paced controller, driven by a fake clock so a whole round runs in milliseconds.</summary>
    internal sealed class Rig
    {
        public readonly GameController C;
        public readonly NullSound Sound = new NullSound();
        public readonly MemorySaveStore Store = new MemorySaveStore();
        public readonly NullNotifier Notifier = new NullNotifier();
        public readonly NullAnalytics Analytics = new NullAnalytics();
        public readonly FakeSocial Social = new FakeSocial();
        public readonly NullAds Ads = new NullAds();
        public double Time;
        public DateTime Now = new DateTime(2026, 8, 10, 14, 0, 0);

        public Rig(int seed = 1, bool boot = false, bool keepPrefs = false)
        {
            if (!keepPrefs) PlayerPrefs.DeleteKey("bj_hands_since_ad");     // the break-ad count survives restarts; each rig starts fresh
            var go = new GameObject("TestController");
            C = go.AddComponent<GameController>();
            C.UseClock(() => Time);
            C.Init(new GameServices
            {
                Sound = Sound, Store = Store, Notifier = Notifier, Analytics = Analytics, Social = Social, Ads = Ads,
            }, () => Now, new System.Random(seed), boot);
            C.Set(s => s with { Screen = AppScreen.Lobby });
        }

        // Exercise the real launch counter without depending on other tests' PlayerPrefs.
        public static Rig ReturningPlayer()
        {
            const string key = "bj_review_sessions";
            var previous = PlayerPrefs.GetInt(key, -1);
            PlayerPrefs.SetInt(key, 1);
            try { return new Rig(boot: true); }
            finally
            {
                if (previous < 0) PlayerPrefs.DeleteKey(key);
                else PlayerPrefs.SetInt(key, previous);
            }
        }

        public RoundState Round => C.State.Round;

        public void Advance(double seconds, double step = 0.05)
        {
            for (var t = 0.0; t < seconds; t += step)
            {
                Time += step;
                C.Tick();
            }
        }

        public bool AdvanceUntil(Func<bool> done, double limit = 60)
        {
            for (var t = 0.0; t < limit && !done(); t += 0.05)
            {
                Time += 0.05;
                C.Tick();
            }
            return done();
        }

        public void Dispose() => UnityEngine.Object.DestroyImmediate(C.gameObject);
    }

    internal sealed class FakeSocial : ISocialService
    {
        public bool Available { get; set; } = true;
        public string Uid { get; set; } = "hero-uid";
        public Action<IReadOnlyList<Friend>> Watcher;
        public readonly List<string> Reports = new List<string>();

        // Account and data deletion: what the fake answers, and what the controller asked of it, in order.
        public bool GoogleLinked;
        public bool ReauthOk = true;
        public CloudDeleteResult CloudResult = CloudDeleteResult.Done;
        public DeleteStep AuthResult = DeleteStep.Done;
        public bool StartCommit = true;            // whether the fake reports "commit started" before answering
        public bool DeferCloud;
        public Action<CloudDeleteResult> PendingCloud;
        public bool DeferAuth;
        public Action<DeleteStep> PendingAuth;
        public readonly List<string> Calls = new List<string>();

        public void EnsureSignedIn(Action<bool> done) => done(true);
        public void FetchMyGroupCode(Action<string> done) => done("ABC234");
        public void IsGroupCreator(string code, Action<bool> done) => done(false);
        public void CreateGroup(string displayName, System.Random rng, Action<string> done) => done("NEW234");
        public void JoinGroup(string code, string displayName, Action<JoinResult> done) => done(JoinResult.Joined);
        public void ReportScore(string code, string name, int chips, int hourly, int daily, string hourKey, string dayKey,
            string tableKey, string appVersion, string platform, string country, int playSeconds) =>
            Reports.Add($"{name}:{chips}:{tableKey}");
        public int PlaySeconds;
        public void AddPlayTime(int seconds) => PlaySeconds += seconds;
        public void EnsureCreatedAtStamped() { }
        public IDisposable WatchMembers(string code, Action<IReadOnlyList<Friend>> onUpdate) { Watcher = onUpdate; return new Stop(); }
        public string SignInError;
        public void SignInWithGoogle(Action<GoogleProfile, string> done) =>
            done(SignInError == null ? new GoogleProfile("Maya Test", null) : null, SignInError);
        public void SignOut(Action done) { Calls.Add("signout"); done(); }
        public void LoadFeatureFlags(Action<IReadOnlyDictionary<string, bool>> done) => done(new Dictionary<string, bool>());
        public GoogleProfile RestoredProfile() => null;
        public bool IsGoogleLinked => GoogleLinked;
        public void Reauthenticate(Action<bool> done) { Calls.Add("reauth"); done(ReauthOk); }
        public void DeleteCloudRecords(string groupCode, Action commitStarted, Action<CloudDeleteResult> done)
        {
            Calls.Add("cloud:" + groupCode);
            if (StartCommit && CloudResult != CloudDeleteResult.NothingDeleted) commitStarted();
            if (DeferCloud) PendingCloud = done; else done(CloudResult);
        }
        public void DeleteAuthUser(Action<DeleteStep> done)
        {
            Calls.Add("auth");
            if (DeferAuth) { PendingAuth = done; return; }
            if (AuthResult == DeleteStep.Done) Uid = null;      // the account is really gone
            done(AuthResult);
        }
        private sealed class Stop : IDisposable { public void Dispose() { } }
    }

    public class ControllerRoundTests
    {
        private Rig _rig;

        [TearDown] public void TearDown() { _rig?.Dispose(); _rig = null; }

        [Test]
        public void OnlyBustedSeatsAreCalledInOrder()
        {
            _rig = new Rig();
            var c = _rig.C;
            c.Set(s => s with { Friends = new[] { new Friend("friend", "Alex K.", 500, true, 0, 0) } });
            c.EnterTable(T.Bronze);
            // Alex and Mia bust, Jordan hits 21, Sam stands. The hero doubles to exactly 21.
            c.UseShoe(T.Stacked("10","6", "10","5", "10","4", "10","8", "10","6", "10","7", "K","9","7","5"));
            c.PlaceBet(100);
            c.DealRound();
            Assert.IsTrue(_rig.AdvanceUntil(() => c.Round.Phase == RoundPhase.Playing));
            c.PlayerDouble();
            _rig.Advance(5);
            var calls = _rig.Sound.Spoken.Where(w => w.Contains("tease")).ToArray();
            Assert.AreEqual(2, calls.Length);
            StringAssert.StartsWith("nameAlex tease", calls[0]);
            StringAssert.StartsWith("nameMia tease", calls[1]);
            Assert.AreNotEqual(calls[0].Split(' ')[1], calls[1].Split(' ')[1]);
        }

        [Test]
        public void FinalTotalsUseFirstNamesInSeatOrderThenThePlayersName()
        {
            _rig = new Rig();
            var c = _rig.C;
            c.Set(s => s with { DisplayName = "Michael T.", Friends = new[] { new Friend("friend", "Alex K.", 500, true, 0, 0) } });
            c.EnterTable(T.Bronze);
            // Alex draws to 21. All other opponents stand immediately.
            c.UseShoe(T.Stacked("10","4", "10","8", "10","9", "10","7", "10","6", "10","7", "7","5"));
            c.PlaceBet(100);
            c.DealRound();
            Assert.IsTrue(_rig.AdvanceUntil(() => c.Round.Phase == RoundPhase.Playing));
            _rig.Advance(2);
            c.PlayerDouble();
            _rig.Advance(1);
            CollectionAssert.AreEqual(new[] { "nameAlex twenty one", "nameMia eighteen", "nameJordan nineteen",
                "nameSam seventeen", "nameMichael sixteen", "nameMichael twenty one" },
                _rig.Sound.Spoken.Where(w => w.StartsWith("name")));
            CollectionAssert.Contains(_rig.Sound.Spoken, "dealer_has seventeen");
        }

        [TestCase("דניאל לוי", "nameDaniel")]
        [TestCase("נועה לוי", "@נועה")]
        [TestCase("Guest", "you_have")]
        public void HeadsUpCallsTheOpeningAndHitTotals(string displayName, string prefix)
        {
            _rig = new Rig();
            var c = _rig.C;
            c.Set(s => s with { DisplayName = displayName });
            c.EnterTable(TableCatalog.ByKey("headsup"));
            c.UseShoe(T.Stacked("10", "4", "10", "7", "5"));
            c.PlaceBet(100);
            c.DealRound();
            _rig.Advance(1);
            c.PlayerHit();
            _rig.Advance(1);
            CollectionAssert.AreEqual(new[] { prefix + " fourteen", prefix + " nineteen" }, _rig.Sound.Spoken);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void SplitHandsUseTheSameNameAndRespectVoiceSettings(bool audible)
        {
            _rig = new Rig();
            var c = _rig.C;
            c.Set(s => s with { Screen = AppScreen.Table, DisplayName = "Sarah", VoiceOn = audible,
                Round = T.Playing(1000, 100, "8", "8") });
            c.UseShoe(T.Stacked("8", "7"));
            c.PlayerSplit();
            _rig.Advance(1);
            c.PlayerStand();
            _rig.Advance(1);
            CollectionAssert.AreEqual(audible ? new[] { "nameSarah sixteen", "nameSarah fifteen" } : Array.Empty<string>(),
                _rig.Sound.Spoken);
        }

        [TestCase("A", "K", "twenty one")]
        [TestCase("10", "8", "eighteen")]
        public void NaturalOrImmediateStandCallsThePlayerBeforeTheDealer(string first, string second, string total)
        {
            _rig = new Rig();
            var c = _rig.C;
            c.Set(s => s with { DisplayName = "Michael" });
            c.EnterTable(TableCatalog.ByKey("headsup"));
            c.UseShoe(T.Stacked(first, second, "10", "7"));
            c.PlaceBet(100);
            c.DealRound();
            if (c.Round.Phase == RoundPhase.Playing) c.PlayerStand();
            _rig.Advance(1);
            CollectionAssert.AreEqual(new[] { "nameMichael " + total, "dealer_has seventeen" }, _rig.Sound.Spoken);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void BothSplitBustsGetTheirOwnCallEvenWhenMuted(bool audible)
        {
            _rig = new Rig();
            var c = _rig.C;
            var captions = new List<string>();
            c.SilentBust += captions.Add;
            c.Set(s => s with { Screen = AppScreen.Table, DisplayName = "Michael T.", VoiceOn = audible,
                Round = T.Playing(1000, 100, "8", "8") });
            c.UseShoe(T.Stacked("8","7","9","10"));
            c.PlayerSplit();
            c.PlayerHit();
            c.PlayerDouble();
            _rig.Advance(1);
            var calls = _rig.Sound.Spoken.Where(w => w.Contains("tease")).ToArray();
            Assert.AreEqual(audible ? 2 : 0, calls.Length);
            Assert.AreEqual(audible ? 0 : 2, captions.Count);
            foreach (var call in calls.Concat(captions))
                StringAssert.StartsWith("nameMichael", call);
        }

        [Test]
        public void AllBustLinesPlayBeforeRepetition()
        {
            var bag = new BustCalls();
            var expected = Enumerable.Range(1, 40).Select(i => $"tease{i:00}").ToArray();
            var lines = Enumerable.Range(0, expected.Length * 2).Select(_ => bag.Next("nameSam")[1]).ToList();
            CollectionAssert.AreEquivalent(expected, lines.Take(expected.Length));
            CollectionAssert.AreEquivalent(expected, lines.Skip(expected.Length));
            Assert.AreNotEqual(lines[expected.Length - 1], lines[expected.Length]);
            Assert.AreEqual("namePriya", BustCalls.NameKey("PRIYA N."));
            Assert.AreEqual("nameDaniel", BustCalls.NameKey("דניאל לוי"));
            Assert.AreEqual("@נועה", BustCalls.NameKey("נועה לוי"));
            Assert.AreEqual("player_bust", BustCalls.NameKey("Guest", true));
            Assert.AreEqual("npc_bust", BustCalls.NameKey("name|tease01"));
        }

        [Test]
        public void ANaturalPlaysTheTableOutAndTakesTheSweepPotThroughThePacedTurns()
        {
            _rig = new Rig(seed: 3);
            var c = _rig.C;
            c.EnterTable(T.Bronze);
            // Deal order: four seats x2, the hero's pair, the dealer's pair, then seat one's hit card.
            c.UseShoe(T.Stacked("10", "6", "10", "8", "10", "8", "10", "8", "A", "K", "10", "7", "K"));
            var forfeited = _rig.Round.NpcSeats[0].Bet;
            var chipsBefore = _rig.Round.Chips;

            c.PlaceBet(100);
            c.DealRound();
            Assert.AreEqual(RoundPhase.Npcs, _rig.Round.Phase, "a natural does not end the round");

            Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Settlement));
            var r = _rig.Round;
            Assert.AreEqual(forfeited, r.SweepAmount);
            Assert.IsTrue(r.SweepInfo.HeroTook);
            Assert.AreEqual("Blackjack — you sweep", r.Message);
            Assert.AreEqual(chipsBefore + 150 + forfeited, r.Chips);

            _rig.Advance(4);
            CollectionAssert.Contains(_rig.Sound.Tones, GameSfx.Blackjack);
            CollectionAssert.Contains(_rig.Sound.Voices, GameVoice.PlayerBlackjackPot);
        }

        [Test]
        public void TheDealerRevealsAndDrawsOnItsOwnBeat_notAllAtOnce()
        {
            _rig = new Rig(seed: 4);
            var c = _rig.C;
            c.EnterTable(T.Bronze);
            // Hero 10+6, dealer 5+6 must draw; seats all stand on 18.
            c.UseShoe(T.Stacked("10", "8", "10", "8", "10", "8", "10", "8", "10", "6", "5", "6", "4", "10"));
            c.PlaceBet(100);
            c.DealRound();
            Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Playing));

            c.PlayerStand();
            Assert.AreEqual(RoundPhase.Dealer, _rig.Round.Phase, "the hero acts last: the dealer is next");
            Assert.IsTrue(_rig.Round.HoleRevealed);
            Assert.AreEqual(2, _rig.Round.DealerHand.Count, "no card is drawn on the reveal beat");

            _rig.Advance(1.0);
            Assert.AreEqual(2, _rig.Round.DealerHand.Count, "the reveal floor is two seconds");
            _rig.Advance(1.5);
            Assert.AreEqual(3, _rig.Round.DealerHand.Count, "one draw per beat");
            Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Settlement));
            Assert.AreEqual(1, _rig.Round.Stats.HandsPlayed);
        }

        [Test]
        public void RandomRoundsAlwaysSettleAndConserveChips()
        {
            for (var seed = 0; seed < 25; seed++)
            {
                _rig = new Rig(seed);
                var c = _rig.C;
                c.EnterTable(T.Bronze);
                for (var hand = 0; hand < 4; hand++)
                {
                    var before = _rig.Round.Chips;
                    c.PlaceBet(100);
                    c.DealRound();
                    if (_rig.Round.Phase == RoundPhase.Insurance) c.DeclineInsurance();
                    Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase is RoundPhase.Playing or RoundPhase.Settlement), $"seed {seed}");
                    while (_rig.Round.Phase == RoundPhase.Playing)
                    {
                        if (BlackjackRules.HandValue(_rig.Round.ActiveHand.Cards) >= 17) c.PlayerStand(); else c.PlayerHit();
                    }
                    Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Settlement), $"seed {seed}");
                    Assert.AreEqual(before + _rig.Round.RoundNet, _rig.Round.Chips, $"seed {seed} hand {hand}");
                    c.NextHand();
                }
                _rig.Dispose();
            }
            _rig = null;
        }

        [Test]
        public void SettlementPublishesTheScoreAndSavesTheGame()
        {
            _rig = new Rig(seed: 5);
            _rig.C.Set(s => s with { SocialReady = true });
            _rig.C.EnterTable(T.Bronze);
            _rig.C.UseShoe(T.Stacked("10", "8", "10", "8", "10", "8", "10", "8", "10", "9", "10", "7"));
            _rig.C.PlaceBet(100);
            _rig.C.DealRound();
            Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Playing));
            _rig.C.PlayerStand();
            Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Settlement));
            _rig.Advance(2);

            Assert.AreEqual(1, _rig.C.State.PlayDayStreak);
            Assert.IsNotNull(_rig.Store.Saved);
            Assert.AreEqual(_rig.Round.Chips, _rig.Store.Saved.Chips);
            Assert.AreEqual(1, _rig.Store.Saved.Stats.HandsPlayed);
            CollectionAssert.Contains(_rig.Analytics.Events, AnalyticsEvent.HandPlayed);
            CollectionAssert.Contains(_rig.Analytics.Events, AnalyticsEvent.FirstHand);
            StringAssert.Contains(":bronze", _rig.Social.Reports.Last());
        }

        [Test]
        public void ExitingMidDealerTurnStillSettlesTheHand()
        {
            _rig = new Rig(seed: 6);
            _rig.C.EnterTable(T.Bronze);
            _rig.C.UseShoe(T.Stacked("10", "8", "10", "8", "10", "8", "10", "8", "10", "6", "5", "6", "4", "10"));
            _rig.C.PlaceBet(100);
            _rig.C.DealRound();
            Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Playing));
            _rig.C.PlayerStand();
            _rig.C.ExitTable();
            _rig.Advance(3);
            Assert.AreEqual(RoundPhase.Settlement, _rig.Round.Phase, "a bet is never stranded");
            Assert.IsTrue(_rig.Round.NpcSeats.All(n => n.Done), "the seats after the hero still played");
        }

        [Test]
        public void ExitingMidDealerTurnSettlesToo()
        {
            _rig = new Rig(seed: 6);
            _rig.C.EnterTable(T.Bronze);
            _rig.C.UseShoe(T.Stacked("10", "8", "10", "8", "10", "8", "10", "8", "10", "6", "5", "6", "4", "10"));
            _rig.C.PlaceBet(100);
            _rig.C.DealRound();
            Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Playing));
            _rig.C.PlayerStand();
            Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Dealer));
            _rig.C.ExitTable();
            _rig.Advance(3);
            Assert.AreEqual(RoundPhase.Settlement, _rig.Round.Phase);
        }
    }

    public class ControllerMetaTests
    {
        private Rig _rig;

        [TearDown] public void TearDown() { _rig?.Dispose(); _rig = null; }

        [Test]
        public void DailyBonus_paysOncePerCooldown_andSchedulesTheNextReminder()
        {
            _rig = new Rig();
            var chips = _rig.Round.Chips;
            _rig.C.ClaimDailyBonus();
            Assert.AreEqual(chips + 250, _rig.Round.Chips);
            Assert.AreEqual(1, _rig.C.State.DailyBonusStreakDay);
            Assert.AreEqual(_rig.Now, _rig.Store.LastClaim);
            Assert.IsNotNull(_rig.Notifier.DailyAfter);
            Assert.AreEqual(TimeSpan.FromHours(24), _rig.Notifier.DailyAfter.Value);

            _rig.C.ClaimDailyBonus();
            Assert.AreEqual(chips + 250, _rig.Round.Chips, "still cooling down");

            _rig.Now = _rig.Now.AddHours(25);
            _rig.C.ClaimDailyBonus();
            Assert.AreEqual(2, _rig.C.State.DailyBonusStreakDay);
        }

        [Test]
        public void DailyBonus_addsThePlayStreakBonus()
        {
            _rig = new Rig();
            _rig.C.Set(s => s with { PlayDayStreak = 3, LastPlayDayKey = Points.DayKeyOf(_rig.Now) });
            var chips = _rig.Round.Chips;
            _rig.C.ClaimDailyBonus();
            Assert.AreEqual(chips + 250 + 150, _rig.Round.Chips);
        }

        [Test]
        public void Rebuy_topsUpOnceThenCoolsDown()
        {
            _rig = new Rig();
            _rig.C.Set(s => s with { Round = s.Round with { Chips = 10 } });
            _rig.C.Rebuy();
            Assert.AreEqual(1000, _rig.Round.Chips);
            _rig.C.Set(s => s with { Round = s.Round with { Chips = 10 } });
            _rig.C.Rebuy();
            Assert.AreEqual(10, _rig.Round.Chips, "cooldown");
            StringAssert.Contains("4h", _rig.C.State.Toast);
            _rig.Now = _rig.Now.AddHours(4);
            _rig.C.Rebuy();
            Assert.AreEqual(1000, _rig.Round.Chips);
        }

        [Test]
        public void WatchAd_paysOnceThenCoolsDown_andTheCooldownSurvivesASave()
        {
            _rig = new Rig();
            _rig.Ads.RewardedReady = true;
            _rig.C.Set(s => s with { Round = s.Round with { Chips = 10 } });
            _rig.C.WatchAdForChips();
            Assert.AreEqual(10 + AdReward.Chips, _rig.Round.Chips);
            _rig.C.WatchAdForChips();
            Assert.AreEqual(10 + AdReward.Chips, _rig.Round.Chips);
            _rig.C.FlushSave();
            Assert.AreEqual(new DateTimeOffset(_rig.Now).ToUnixTimeMilliseconds(), _rig.Store.Saved.LastAdRewardAtMs);
            _rig.Now += AdReward.Cooldown;
            _rig.C.WatchAdForChips();
            Assert.AreEqual(10 + 2 * AdReward.Chips, _rig.Round.Chips);
        }

        [Test]
        public void WatchAd_paysNothing_whenAbandonedOrNotLoaded()
        {
            _rig = new Rig();
            _rig.C.Set(s => s with { Round = s.Round with { Chips = 10 } });
            _rig.C.WatchAdForChips();
            Assert.AreEqual(10, _rig.Round.Chips);

            _rig.Ads.RewardedReady = true;
            _rig.Ads.RewardEarned = false;
            _rig.C.WatchAdForChips();
            Assert.AreEqual(10, _rig.Round.Chips);
            Assert.IsNull(_rig.C.State.LastAdRewardAt, "an abandoned video must not start the cooldown");
        }

        [Test]
        public void AdPaid_isLoggedWithItsValueInCurrencyUnits()
        {
            _rig = new Rig();
            _rig.Ads.RaiseAdPaid("banner", 1500, "USD");
            Assert.AreEqual(AnalyticsEvent.AdPaid, _rig.Analytics.Events[_rig.Analytics.Events.Count - 1]);
            Assert.AreEqual(0.0015, (double)_rig.Analytics.LastParameters["value"], 1e-12);
            Assert.AreEqual("USD", _rig.Analytics.LastParameters["currency"]);
            Assert.AreEqual("banner", _rig.Analytics.LastParameters["ad_format"]);
        }

        [Test]
        public void BreakAd_comesEveryFewHands_butNeverTwiceInsideTheGap()
        {
            _rig = Rig.ReturningPlayer();
            _rig.Ads.InterstitialReady = true;
            _rig.C.Set(s => s with { TutorialDismissed = true });
            for (var i = 1; i < AdPacing.HandsBetween; i++) _rig.C.NextHand();
            Assert.AreEqual(0, _rig.Ads.InterstitialsShown);
            _rig.C.NextHand();
            Assert.AreEqual(1, _rig.Ads.InterstitialsShown);

            for (var i = 0; i < AdPacing.HandsBetween; i++) _rig.C.NextHand();
            Assert.AreEqual(1, _rig.Ads.InterstitialsShown);
            _rig.Now += AdPacing.MinGap;
            _rig.C.NextHand();
            Assert.AreEqual(2, _rig.Ads.InterstitialsShown);
        }

        [TestCase(4)]
        [TestCase(12)]
        public void BreakAd_skipsFirstLaunchAndResumes_thenCountsHandsAcrossLaunches(int firstLaunchHands)
        {
            const string key = "bj_review_sessions";
            var previous = PlayerPrefs.GetInt(key, -1);
            PlayerPrefs.DeleteKey(key);
            try
            {
                _rig = new Rig(boot: true);
                _rig.Ads.InterstitialReady = true;
                _rig.Ads.RewardedReady = true;
                _rig.C.Set(s => s with { TutorialDismissed = true });
                Assert.IsTrue(_rig.C.RewardedOfferAvailable);
                _rig.C.WatchAdForChips();
                Assert.AreEqual(1, _rig.C.State.AdRewardsToday);
                for (var i = 0; i < firstLaunchHands; i++)
                {
                    if (i == 3) { _rig.C.OnAppPaused(); _rig.C.OnAppResumed(); }
                    _rig.C.NextHand();
                }
                Assert.AreEqual(0, _rig.Ads.InterstitialsShown);
                CollectionAssert.DoesNotContain(_rig.Analytics.Events, AnalyticsEvent.BreakAdShown);
                _rig.Dispose();
                _rig = new Rig(boot: true, keepPrefs: true);
                _rig.Ads.InterstitialReady = true;
                _rig.C.Set(s => s with { TutorialDismissed = true });
                Assert.AreEqual(0, _rig.Ads.InterstitialsShown, "never on launch");
                _rig.C.NextHand();
                Assert.AreEqual(1, _rig.Ads.InterstitialsShown, "only on the next eligible hand");
            }
            finally
            {
                if (previous < 0) PlayerPrefs.DeleteKey(key);
                else PlayerPrefs.SetInt(key, previous);
            }
        }

        [Test]
        public void BreakAd_opensOnTheNextHandTap_atOnce_withNoDelayAndNoInputBlock()
        {
            _rig = Rig.ReturningPlayer();
            _rig.Ads.InterstitialReady = true;
            _rig.C.Set(s => s with { TutorialDismissed = true });
            for (var i = 1; i < AdPacing.HandsBetween; i++) _rig.C.NextHand();
            Assert.AreEqual(0, _rig.Ads.InterstitialsShown);
            _rig.C.NextHand();
            Assert.AreEqual(1, _rig.Ads.InterstitialsShown, "shown in the same tap, as in 1.8.5");
        }

        [Test]
        public void NextHand_withNoAdDue_isNotDelayed()
        {
            _rig = Rig.ReturningPlayer();
            _rig.Ads.InterstitialReady = true;
            _rig.C.Set(s => s with { TutorialDismissed = true });
            _rig.C.NextHand();
        }

        [Test]
        public void BreakAd_withNothingLoaded_isShownOnceOneIs()
        {
            _rig = Rig.ReturningPlayer();
            _rig.C.Set(s => s with { TutorialDismissed = true });
            for (var i = 0; i < AdPacing.HandsBetween; i++) _rig.C.NextHand();
            Assert.AreEqual(0, _rig.Ads.InterstitialsShown);
            _rig.Ads.InterstitialReady = true;
            _rig.C.NextHand();
            Assert.AreEqual(1, _rig.Ads.InterstitialsShown);
        }

        [Test]
        public void Rebuy_neverReducesAStackAboveTheTopUp()
        {
            _rig = new Rig();
            _rig.C.Set(s => s with { Round = s.Round with { Chips = 5000 } });
            _rig.C.Rebuy();
            Assert.AreEqual(5000, _rig.Round.Chips);
        }

        [Test]
        public void Boot_restoresTheSavedPlayerAndSkipsTheGate()
        {
            var store = new MemorySaveStore
            {
                Saved = new SavedGame
                {
                    Chips = 4321, OnboardingDone = true, SoundOn = false, TutorialRoundsSeen = 2,
                    Stats = new StatsSummary(HandsPlayed: 7, Wins: 4),
                    HourKey = "stale", HourlyPoints = 99,
                },
            };
            var go = new GameObject("Boot");
            var c = go.AddComponent<GameController>();
            c.Init(new GameServices { Store = store }, () => new DateTime(2026, 8, 10, 14, 0, 0), new System.Random(1));
            Assert.AreEqual(4321, c.State.Chips);
            Assert.AreEqual(AppScreen.Lobby, c.State.Screen);
            Assert.IsFalse(c.State.SoundOn);
            Assert.AreEqual(7, c.State.Round.Stats.HandsPlayed);
            Assert.AreEqual(0, c.State.HeroHourlyPoints, "a stale hour's points are worth nothing");
            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void Boot_replacesSavedHebrewWithEnglish()
        {
            var store = new MemorySaveStore { Saved = new SavedGame { Chips = 4321, LanguageOverride = "he" } };
            var go = new GameObject("Boot");
            try
            {
                var c = go.AddComponent<GameController>();
                c.Init(new GameServices { Store = store });
                Assert.AreEqual("en", c.State.LanguageOverride);
                Assert.AreEqual("en", Loc.Code);
                Assert.IsFalse(Loc.IsRtl);
                Assert.AreEqual(4321, c.State.Chips);
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }

        [Test]
        public void Boot_withNoSaveStartsAtTheOnboardingGate()
        {
            var go = new GameObject("Fresh");
            var c = go.AddComponent<GameController>();
            c.Init(new GameServices(), null, new System.Random(1));
            Assert.AreEqual(AppScreen.Onboarding, c.State.Screen);
            Assert.AreEqual(1000, c.State.Chips);
            UnityEngine.Object.DestroyImmediate(go);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void PlayNow_savesTheReportsChoiceAndStartsBronzeAsGuest(bool allowReports)
        {
            _rig = new Rig();
            _rig.C.Set(s => s with { Screen = AppScreen.Onboarding });
            _rig.C.PlayNow(allowReports);
            Assert.IsFalse(_rig.C.State.SignedIn);
            Assert.AreEqual(allowReports, _rig.Analytics.Enabled);
            Assert.AreEqual(allowReports, _rig.Analytics.LastConsent.Value.AnalyticsStorage);
            var saved = SavedGameJson.FromJson(SavedGameJson.ToJson(_rig.Store.Saved));
            Assert.IsTrue(saved.OnboardingDone);
            Assert.IsTrue(saved.AnalyticsChoiceMade);
            Assert.AreEqual(allowReports, saved.AnalyticsOn);
            Assert.AreEqual(AppScreen.Table, _rig.C.State.Screen);
            Assert.AreEqual("bronze", _rig.Round.Stake.Key);
            Assert.AreEqual(0, _rig.Round.Bet);
            Assert.AreEqual(allowReports, _rig.Analytics.Events.Contains(AnalyticsEvent.OnboardingComplete));
        }

        [Test]
        public void PlayTimeOnlyIncludesTimeWithReportsEnabled()
        {
            _rig = new Rig(boot: true);
            _rig.Advance(5);
            _rig.C.SetAnalytics(true);
            _rig.Advance(3);
            _rig.C.OnAppPaused();
            Assert.AreEqual(3, _rig.Social.PlaySeconds);
            _rig.C.OnAppResumed();
            _rig.C.SetAnalytics(false);
            _rig.Advance(4);
            _rig.C.OnAppPaused();
            Assert.AreEqual(3, _rig.Social.PlaySeconds);
        }

        [Test]
        public void SignInGoogle_logsLoginOnSuccess_andSignInFailedOtherwise()
        {
            _rig = new Rig();
            _rig.C.SignInGoogle();
            CollectionAssert.Contains(_rig.Analytics.Events, AnalyticsEvent.Login);
            CollectionAssert.DoesNotContain(_rig.Analytics.Events, AnalyticsEvent.SignInFailed);

            _rig.Analytics.Events.Clear();
            _rig.Social.SignInError = "canceled";
            _rig.C.SignInGoogle();
            CollectionAssert.Contains(_rig.Analytics.Events, AnalyticsEvent.SignInFailed);
            CollectionAssert.DoesNotContain(_rig.Analytics.Events, AnalyticsEvent.Login);
        }

        [Test]
        public void TablePlay_neverAcceptsABetBeyondTheTableMaximum()
        {
            _rig = new Rig();
            _rig.C.EnterTable(T.Bronze);
            _rig.C.BetAllIn();
            Assert.AreEqual(500, _rig.Round.Bet);
            _rig.C.PlaceBet(25);
            Assert.AreEqual(500, _rig.Round.Bet);
            StringAssert.Contains("500", _rig.C.State.Toast);
        }

        private sealed class TestHaptics : IHaptics
        {
            public int Taps;
            public void Selection() => Taps++;
            public void Light() => Taps++;
            public void Medium() => Taps++;
            public void Heavy() => Taps++;
            public void Vibrate() => Taps++;
        }

        [Test]
        public void TableTapsRespectHapticsIndependentlyOfSound()
        {
            _rig = new Rig();
            var game = _rig.C;
            game.EnterTable(T.Bronze);
            var haptics = new TestHaptics();
            game.Services.Haptics = haptics;
            game.ToggleSound();
            game.PlaceBet(25);
            game.ClearBet();
            game.ClearBet();
            Assert.AreEqual(3, haptics.Taps);
            game.ToggleHaptics();
            game.ToggleSound();
            game.PlaceBet(25);
            game.ClearBet();
            game.SendChatMessage("GG");
            Assert.AreEqual(3, haptics.Taps);
        }

        [Test]
        public void SoundToggle_silencesPendingVoiceAndIsSaved()
        {
            _rig = new Rig();
            _rig.C.ToggleSound();
            Assert.IsFalse(_rig.C.State.SoundOn);
            _rig.Advance(1);
            Assert.IsNotNull(_rig.Store.Saved);
            Assert.IsFalse(_rig.Store.Saved.SoundOn);
        }

        [Test]
        public void ReferralReward_paysTheInviterOnceForEachJoinedFriend()
        {
            _rig = new Rig();
            _rig.C.Init(new GameServices { Sound = _rig.Sound, Store = _rig.Store, Notifier = _rig.Notifier, Analytics = _rig.Analytics, Social = _rig.Social },
                () => _rig.Now, new System.Random(1), boot: true);
            Assert.IsNotNull(_rig.Social.Watcher, "subscribed to the group");
            var chips = _rig.Round.Chips;
            var friend = new Friend("u2", "Maya T.", 1000, true, 0, 0, InvitedBy: "hero-uid");

            // Paid on the very first snapshot too: a friend who joined while this device was offline is still credited.
            _rig.Social.Watcher(new[] { friend });
            Assert.AreEqual(chips + 100, _rig.Round.Chips);
            Assert.AreEqual(1, _rig.C.State.ReferralsCount);
            Assert.IsEmpty(_rig.Notifier.Shown, "no notification for the baseline snapshot");
            _rig.Social.Watcher(new[] { friend });
            Assert.AreEqual(chips + 100, _rig.Round.Chips, "paid exactly once");
        }

        [Test]
        public void HandleBack_walksBackOneScreenAtATime()
        {
            _rig = new Rig();
            _rig.C.GoSettings();
            Assert.IsTrue(_rig.C.HandleBack());
            Assert.AreEqual(AppScreen.Lobby, _rig.C.State.Screen);
            Assert.IsFalse(_rig.C.HandleBack(), "the lobby leaves the app");
        }
    }

    public class SavedGameJsonTests
    {
        [Test]
        public void RoundTrips()
        {
            var game = new SavedGame
            {
                Chips = 777, OnboardingDone = true, LanguageOverride = "ar", AvatarColor = unchecked((int)0xFFB23A2E),
                Stats = new StatsSummary(12, 7, 4, 1, 2, 3, 5),
                History = new[] { RoundResult.Win, RoundResult.Loss, RoundResult.Push },
                RewardedReferralIds = new[] { "a", "b" }, LastRebuyAtMs = 1700000000000, PlayDayStreak = 4,
                TurnTimerOn = false, LastAdRewardAtMs = 1700000000001,
            };
            var back = Blackjack.Game.Services.SavedGameJson.FromJson(Blackjack.Game.Services.SavedGameJson.ToJson(game));
            Assert.AreEqual(777, back.Chips);
            Assert.AreEqual("ar", back.LanguageOverride);
            Assert.AreEqual(game.AvatarColor, back.AvatarColor);
            Assert.AreEqual(game.Stats, back.Stats);
            CollectionAssert.AreEqual(game.History, back.History);
            CollectionAssert.AreEqual(new[] { "a", "b" }, back.RewardedReferralIds.ToArray());
            Assert.AreEqual(1700000000000, back.LastRebuyAtMs);
            Assert.AreEqual(1700000000001, back.LastAdRewardAtMs);
            Assert.IsFalse(back.TurnTimerOn);
        }

        [Test]
        public void IsTolerantOfMissingAndMistypedFields()
        {
            var back = Blackjack.Game.Services.SavedGameJson.FromJson("{\"v\":1,\"chips\":\"lots\",\"stats\":{\"handsPlayed\":5},\"soundOn\":3}");
            Assert.AreEqual(1000, back.Chips);
            Assert.IsTrue(back.SoundOn);
            Assert.AreEqual(3, back.TutorialRoundsSeen, "hands played stands in, capped at the lesson count");
            Assert.IsTrue(back.OnboardingDone, "an old blob belongs to someone who got past the gate");
            Assert.IsTrue(back.TurnTimerOn, "a save from before the turn timer gets it switched on");
        }

        [Test]
        public void RejectsOtherSchemaVersionsAndGarbage()
        {
            Assert.IsNull(Blackjack.Game.Services.SavedGameJson.FromJson("{\"v\":2}"));
            Assert.IsNull(Blackjack.Game.Services.SavedGameJson.FromJson("not json"));
        }
    }

    /// <summary>The 20-second casino turn clock: auto-stand, pauses, a fresh clock per split hand, and when it is off.</summary>
    public class TurnTimerTests
    {
        private Rig _rig;

        [TearDown] public void TearDown() { _rig?.Dispose(); _rig = null; }

        private void DealToTheHero(params string[] heroAndDealerAndDraws)
        {
            _rig = new Rig(seed: 7);
            var c = _rig.C;
            c.Set(s => s with { TutorialDismissed = true });
            c.EnterTable(T.Bronze);
            // Four seats on 18 (they all stand), then the hero's pair, the dealer's pair and any later draws.
            c.UseShoe(T.Stacked(new[] { "10", "8", "10", "8", "10", "8", "10", "8" }.Concat(heroAndDealerAndDraws).ToArray()));
            c.PlaceBet(100);
            c.DealRound();
            Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Playing));
            _rig.Advance(0.05);
        }

        [Test]
        public void TheHandStandsByItselfAfterTwentySeconds()
        {
            DealToTheHero("10", "6", "10", "7");
            Assert.IsNotNull(_rig.Round.TurnDeadline);
            _rig.Advance(GameController.TurnSeconds - 1);
            Assert.AreEqual(RoundPhase.Playing, _rig.Round.Phase, "not before the twenty seconds are up");

            _rig.Advance(1.5);
            Assert.AreEqual(HandStatus.Stood, _rig.Round.Hands[0].Status);
            Assert.AreEqual(RoundPhase.Dealer, _rig.Round.Phase);
            Assert.IsNull(_rig.Round.TurnDeadline, "no clock outside the hero's turn");
            StringAssert.Contains("you stand", _rig.C.State.Toast);
        }

        [Test]
        public void HittingDoesNotRestartTheClock()
        {
            DealToTheHero("5", "4", "10", "7", "2");
            var deadline = _rig.Round.TurnDeadline;
            _rig.Advance(5);
            _rig.C.PlayerHit();
            _rig.Advance(0.05);
            Assert.AreEqual(deadline, _rig.Round.TurnDeadline);
        }

        [Test]
        public void TheClockPausesWhileTheChatIsOpen_andResumesWhereItWas()
        {
            DealToTheHero("10", "6", "10", "7");
            _rig.Advance(10);
            _rig.C.ToggleTableChat();
            _rig.Advance(60);
            Assert.AreEqual(RoundPhase.Playing, _rig.Round.Phase, "a paused clock never fires");
            Assert.AreEqual(10f, _rig.C.TurnSecondsPaused ?? 0f, 0.2f);

            _rig.C.ToggleTableChat();
            _rig.Advance(9);
            Assert.AreEqual(RoundPhase.Playing, _rig.Round.Phase);
            _rig.Advance(1.5);
            Assert.AreEqual(HandStatus.Stood, _rig.Round.Hands[0].Status);
        }

        [Test]
        public void TheClockPausesInTheBackground()
        {
            DealToTheHero("10", "6", "10", "7");
            _rig.C.OnAppPaused();
            _rig.Advance(60);
            Assert.AreEqual(RoundPhase.Playing, _rig.Round.Phase);
            _rig.C.OnAppResumed();
            _rig.Advance(GameController.TurnSeconds + 1);
            Assert.AreEqual(HandStatus.Stood, _rig.Round.Hands[0].Status);
        }

        [Test]
        public void TheBackgroundPauseHoldsEvenWhenNoFrameRunsWhileAway()
        {
            // A phone stops calling Update in the background: the clock moves on without a single tick.
            DealToTheHero("10", "6", "10", "7");
            _rig.Advance(5);
            _rig.C.OnAppPaused();
            _rig.Time += 60;
            _rig.C.OnAppResumed();
            _rig.Advance(0.1);
            Assert.AreEqual(RoundPhase.Playing, _rig.Round.Phase, "coming back must not find the hand stood");
            Assert.Greater(_rig.C.TurnSecondsLeft ?? 0f, 14f);
        }

        [Test]
        public void EachSplitHandGetsItsOwnClock()
        {
            DealToTheHero("8", "8", "10", "7", "3", "2");
            _rig.Advance(15);
            _rig.C.PlayerSplit();
            _rig.Advance(GameController.TurnSeconds - 1);
            Assert.AreEqual(0, _rig.Round.ActiveHandIndex, "the split restarted the clock");

            _rig.Advance(1.5);
            Assert.AreEqual(HandStatus.Stood, _rig.Round.Hands[0].Status);
            Assert.AreEqual(1, _rig.Round.ActiveHandIndex);
            Assert.AreEqual(RoundPhase.Playing, _rig.Round.Phase);
            Assert.Greater(_rig.C.TurnSecondsLeft ?? 0f, GameController.TurnSeconds - 1, "the second hand starts a full clock");
        }

        [Test]
        public void TheClockIsOffWhenSwitchedOff_andOnTutorialHands()
        {
            DealToTheHero("10", "6", "10", "7");
            _rig.C.ToggleTurnTimer();
            _rig.Advance(60);
            Assert.AreEqual(RoundPhase.Playing, _rig.Round.Phase);
            Assert.IsNull(_rig.Round.TurnDeadline);
            _rig.Dispose();

            _rig = new Rig(seed: 7);
            Assert.IsTrue(_rig.C.State.TurnTimerOn, "on by default");
            _rig.C.Set(s => s with { Screen = AppScreen.Table, TutorialRoundsSeen = 0, TutorialDismissed = false,
                Round = T.Playing(hero: new[] { "10", "6" }) });
            _rig.Advance(60);
            Assert.AreEqual(RoundPhase.Playing, _rig.Round.Phase, "a coached hand has no clock");
        }

        [Test]
        public void TheSettingIsSaved()
        {
            DealToTheHero("10", "6", "10", "7");
            _rig.C.ToggleTurnTimer();
            _rig.Advance(1);
            Assert.IsFalse(_rig.Store.Saved.TurnTimerOn);
        }
    }

    public class CardFanTests
    {
        [Test]
        public void ANewCardSizeRebuildsTheWholeFan()
        {
            // A split keeps the first card but deals both hands at a smaller size: no card may stay at the old one.
            // (The fan frees old cards with Destroy, which edit mode reports but the test does not depend on.)
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var host = new GameObject("Fan", typeof(RectTransform));
            try
            {
                var fan = new Blackjack.Game.UI.CardFan((RectTransform)host.transform);
                var pair = new[] { T.C("8"), T.C("8", "♥") };
                fan.Sync(pair, 88f, 128f, (card, i, n) => { });
                fan.Sync(new[] { pair[0], T.C("3", "♦") }, 66f, 96f, (card, i, n) => { });
                Assert.AreEqual(2, fan.Count);
                foreach (var card in fan.Cards) Assert.AreEqual(new Vector2(66f, 96f), card.sizeDelta);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(host);
            }
        }
    }
}
