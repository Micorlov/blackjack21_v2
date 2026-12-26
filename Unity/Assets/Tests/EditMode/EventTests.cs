using System;
using System.Linq;
using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    /// <summary>The events beside the rooms: what each pays, when it ends, and that the player's own chips come back untouched.</summary>
    public class EventTests
    {
        private Rig _rig;

        [TearDown]
        public void TearDown()
        {
            _rig?.Dispose();
            _rig = null;
        }

        private static GameEvent E(string key) => GameEvents.ByKey(key);

        [Test]
        public void EveryEventHasItsOwnKey_andAStackItsTableTakes()
        {
            var keys = GameEvents.All.Select(e => e.Key).Concat(TableCatalog.Tables.Select(t => t.Key)).ToArray();
            CollectionAssert.AllItemsAreUnique(keys);
            foreach (var e in GameEvents.All)
            {
                Assert.AreEqual(e.Key, e.Table.Key);
                Assert.GreaterOrEqual(e.Stack, e.Table.Min * 10, e.Key);
                Assert.Greater(e.PerDay, 0, e.Key);
            }
            Assert.IsTrue(E("grand").IsTournament);
            Assert.IsFalse(E("duel").IsTournament, "a duel does not count toward the tournament awards");
        }

        [Test]
        public void ATarget_endsWhenReached_andPaysOnlyThen()
        {
            var e = E("double");
            var run = GameEvents.Start(e, 700);
            Assert.IsFalse(GameEvents.IsOver(e, run, 1999));
            Assert.IsTrue(GameEvents.IsOver(e, run, 2000));
            Assert.AreEqual((1, 1000), Paid(GameEvents.ResultOf(e, run, 2000)));
            Assert.AreEqual((2, 0), Paid(GameEvents.ResultOf(e, run with { HandsLeft = 0 }, 1999)));
        }

        [Test]
        public void AStreak_growsOnWins_ignoresAPush_andEndsOnALoss()
        {
            var e = E("streak");
            var run = GameEvents.Start(e, 700);
            Assert.AreEqual(0, GameEvents.ResultOf(e, run, 1000).Prize);
            run = GameEvents.AfterHand(e, run, Settled(100));
            run = GameEvents.AfterHand(e, run, Settled(0));
            Assert.AreEqual(1, run.Wins);
            Assert.IsFalse(GameEvents.IsOver(e, run, 1000), "a push is safe");
            run = GameEvents.AfterHand(e, run, Settled(50));
            var lost = GameEvents.AfterHand(e, run, Settled(-50));
            Assert.IsTrue(GameEvents.IsOver(e, lost, 1000));
            Assert.AreEqual((2, 200), Paid(GameEvents.ResultOf(e, lost, 1000)));
            var full = run with { Wins = e.Target };
            Assert.IsTrue(GameEvents.IsOver(e, full, 1000));
            Assert.AreEqual((1, 2000), Paid(GameEvents.ResultOf(e, full, 1000)));
        }

        [Test]
        public void ALossElsewhereDoesNotEndTheRun()
        {
            var run = GameEvents.AfterHand(E("double"), GameEvents.Start(E("double"), 700), Settled(-50));
            Assert.AreEqual(E("double").Hands - 1, run.HandsLeft);
        }

        [Test]
        public void EveryEvent_playsToItsEnd_andReturnsTheBankrollPlusThePrize()
        {
            foreach (var e in GameEvents.All)
                for (var seed = 0; seed < 6; seed++)
                {
                    _rig = new Rig(seed);
                    var c = _rig.C;
                    // Every award, level and season tier already paid, so only the prize can move the balance.
                    c.Set(s => s with { Meta = s.Meta.ForSeason(Season.IndexOf(_rig.Now)) with { LevelPaid = 999, SeasonTierPaid = 999, Achievements = Achievements.All.Select(a => a.Id).ToArray() } });
                    var bankroll = _rig.Round.Chips;
                    EventResult result = null;
                    c.EventFinished += r => result = r;
                    c.StartEvent(e);
                    Assert.AreEqual(e.Key, _rig.Round.Stake.Key);
                    Assert.AreEqual(e.Stack, _rig.Round.Chips, e.Key);
                    Assert.AreEqual(e.Table.Opponents, _rig.Round.NpcSeats.Count, e.Key);
                    for (var hand = 0; hand < e.Hands && result == null; hand++)
                    {
                        c.PlaceBet(Math.Min(_rig.Round.Chips, 100));
                        c.DealRound();
                        if (_rig.Round.Phase == RoundPhase.Insurance) c.DeclineInsurance();
                        Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase is RoundPhase.Playing or RoundPhase.Settlement), e.Key + seed);
                        while (_rig.Round.Phase == RoundPhase.Playing)
                            if (BlackjackRules.HandValue(_rig.Round.ActiveHand.Cards) >= 17) c.PlayerStand(); else c.PlayerHit();
                        Assert.IsTrue(_rig.AdvanceUntil(() => _rig.Round.Phase == RoundPhase.Settlement), e.Key + seed);
                        c.NextHand();
                    }
                    Assert.IsNotNull(result, $"{e.Key} seed {seed} ended");
                    Assert.IsNull(_rig.C.State.Meta.Tournament, e.Key);
                    Assert.AreEqual(bankroll + result.Prize, _rig.Round.Chips, $"{e.Key} seed {seed}: own chips and the prize");
                    TearDown();
                }
        }

        [Test]
        public void LeavingEarly_givesTheChipsBack_andStillUsesThePlay()
        {
            _rig = new Rig(seed: 4);
            var c = _rig.C;
            var bankroll = _rig.Round.Chips;
            c.StartEvent(E("grand"));
            c.ExitTable();
            Assert.AreEqual(bankroll, _rig.Round.Chips);
            Assert.IsNull(c.State.Meta.Tournament);
            c.StartEvent(E("grand"));
            Assert.IsNull(c.State.Meta.Tournament, "one grand tournament a day");
            c.StartEvent(E("duel"));
            Assert.AreEqual("duel", c.State.Meta.Tournament.EventKey, "each event counts its own plays");
        }

        private static (int, int) Paid(EventResult r) => (r.Place, r.Prize);

        private static RoundState Settled(int net) => new RoundState { Phase = RoundPhase.Settlement, RoundNet = net, DealerHand = T.Cards("10", "8") };
    }
}
