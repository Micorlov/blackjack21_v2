using System;
using System.Linq;
using Blackjack.Game.Services;
using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    public class DuelReviewTests
    {
        private static RoundState HeadsUp() => T.Playing(900, 100, "10", "9") with
        {
            Stake = TableCatalog.ByKey("headsup"),
        };

        [Test]
        public void DuelCountsOnePointPerRoundAndNoPointsForTies()
        {
            var score = new DuelScore(2, 1, 3, 5);
            Assert.AreEqual(score, score.Score(1, 1));
            Assert.AreEqual(score, score.Score(0, 0));
            Assert.AreEqual(new DuelScore(3, 1, 4, 6), score.Score(2, 0));
            Assert.AreEqual(new DuelScore(2, 3, 3, 6), score.Score(0, 2).Score(0, 1));
            var classic = Settlement.Settle(T.Playing(900, 100, "10", "9") with { Duel = score }, T.Names);
            Assert.AreEqual(score, classic.Duel);
            var winner = Settlement.Settle(HeadsUp() with { Duel = score }, T.Names);
            Assert.AreEqual(1100, winner.Chips);
            Assert.AreEqual(new DuelScore(3, 1, 4, 6), winner.Duel);
            var waiting = RoundEngine.NextHand(winner, new Random(1));
            Assert.AreEqual(winner.Duel, waiting.Duel);
            var next = RoundEngine.Deal(waiting with { Bet = 100 }, T.Stacked("9", "7", "10", "8"), T.Names);
            Assert.AreEqual(new DuelScore(0, 0, 4, 6), next.Duel);
        }

        [Test]
        public void InsuranceCanOffsetChipsButDealerStillWinsTheRound()
        {
            var state = RoundEngine.NextHand(HeadsUp(), new Random(1)) with { Bet = 100 };
            var dealt = RoundEngine.Deal(state, T.Stacked("9", "7", "A", "10"), T.Names);
            var final = RoundEngine.TakeInsurance(dealt, T.Names);
            Assert.AreEqual(0, final.RoundNet);
            Assert.AreEqual(1, final.Duel.Maya);
            Assert.AreEqual(150, final.Reviews.Single().Stake);
            Assert.AreEqual(ReviewStep.Insurance, final.Reviews.Single().Frames()[1].Step);
        }

        [Test]
        public void SplitReplayHidesDealerAndFutureDrawsAndSurvivesSave()
        {
            var state = HeadsUp() with
            {
                Hands = new[]
                {
                    new Hand(T.Cards("8", "3", "10"), 200, HandStatus.Stood, true),
                    new Hand(T.Cards("8", "5", "9"), 100, HandStatus.Busted),
                },
                DealerHand = T.Cards("6", "5", "8"),
            };
            var result = Settlement.Settle(state, T.Names);
            Assert.AreEqual(new DuelScore(), result.Duel);
            var game = new SavedGame { Reviews = result.Reviews, Duel = new DuelScore(2, 1, 1, 2), FourColorDeck = true };
            var restored = SavedGameJson.FromJson(SavedGameJson.ToJson(game));
            Assert.IsTrue(restored.FourColorDeck);
            Assert.AreEqual(game.Duel, restored.Duel);
            var review = restored.Reviews.Single();
            Assert.AreEqual(100, review.Net);
            Assert.AreEqual(300, review.Stake);
            CollectionAssert.AreEqual(new[] { RoundResult.Win, RoundResult.Loss }, review.Results);
            var frames = review.Frames();
            CollectionAssert.AreEqual(T.Cards("8", "8"), frames[0].Hands.Single());
            CollectionAssert.AreEqual(T.Cards("8", "5"), frames[2].Hands[1]);
            CollectionAssert.AreEqual(T.Cards("6"), frames[3].Dealer);
            CollectionAssert.AreEqual(T.Cards("6", "5"), frames[4].Dealer);
            CollectionAssert.AreEqual(state.DealerHand, frames.Last().Dealer);
            CollectionAssert.AreEqual(new[] { ReviewStep.Deal, ReviewStep.Split, ReviewStep.Double, ReviewStep.Hit,
                ReviewStep.Dealer, ReviewStep.Dealer, ReviewStep.Result }, frames.Select(f => f.Step));
        }

        [Test]
        public void RecentRoundsAreBoundedAndInvalidRowsDoNotLoseSavedChips()
        {
            var state = HeadsUp();
            for (int i = 0; i < 27; i++)
                state = Settlement.Settle(state with { Phase = RoundPhase.Dealer }, T.Names);
            Assert.AreEqual(20, state.Reviews.Count);
            Assert.AreEqual(27, state.Reviews.First().Number);
            Assert.AreEqual(8, state.Reviews.Last().Number);
            var save = SavedGameJson.FromJson(@"{""v"":1,""chips"":777,""reviews"":[{},true],""duel"":{""you"":9}}");
            Assert.AreEqual(777, save.Chips);
            Assert.IsEmpty(save.Reviews);
            Assert.AreEqual(new DuelScore(), save.Duel);
            Assert.IsFalse(save.FourColorDeck);
        }

        [Test]
        public void ImmediateDealerNaturalRecordsExactlyOnceInControllerSave()
        {
            var rig = new Rig();
            try
            {
                rig.C.ToggleFourColorDeck();
                rig.C.EnterTable(TableCatalog.ByKey("headsup"));
                rig.C.UseShoe(T.Stacked("9", "8", "K", "A"));
                rig.C.PlaceBet(100);
                rig.C.DealRound();
                rig.C.ExitTable();
                rig.C.FlushSave();
                Assert.AreEqual(1, rig.Store.Saved.Duel.Maya);
                Assert.IsTrue(rig.Store.Saved.FourColorDeck);
                Assert.AreEqual(-100, rig.Store.Saved.Reviews.Single().Net);
            }
            finally { rig.Dispose(); }
        }
    }
}
