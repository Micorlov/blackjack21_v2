using System.Linq;
using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    public class SpokenAmountTests
    {
        [TestCase(7, "seven")]
        [TestCase(16, "sixteen")]
        [TestCase(20, "twenty")]
        [TestCase(21, "twenty one")]
        [TestCase(100, "one hundred")]
        [TestCase(125, "one hundred twenty five")]
        [TestCase(1000, "one thousand")]
        [TestCase(5250, "five thousand two hundred fifty")]
        [TestCase(999999, "nine hundred ninety nine thousand nine hundred ninety nine")]
        public void Words_saysTheNumber(int amount, string expected) =>
            Assert.AreEqual(expected, string.Join(" ", SpokenAmount.Words(amount)));

        [TestCase(0)]
        [TestCase(-5)]
        [TestCase(1000000)]
        public void Words_isEmptyOutOfRange(int amount) => Assert.IsEmpty(SpokenAmount.Words(amount));
    }

    public class TutorialTests
    {
        [Test]
        public void TipFor_insuranceIsTheSameInEveryLesson()
        {
            for (var lesson = 0; lesson < Tutorial.Rounds; lesson++)
                Assert.AreEqual("coachInsuranceBody", Tutorial.TipFor(lesson, RoundPhase.Insurance).BodyKey);
        }

        [Test]
        public void Active_isQuietWhenDismissedOffTheTableOrFinished()
        {
            Assert.IsNull(Tutorial.Active(true, true, 0, RoundPhase.Betting));
            Assert.IsNull(Tutorial.Active(false, false, 0, RoundPhase.Betting));
            Assert.IsNull(Tutorial.Active(false, true, Tutorial.Rounds, RoundPhase.Betting));
            Assert.IsNotNull(Tutorial.Active(false, true, 0, RoundPhase.Betting));
        }

        [Test]
        public void TipFor_hasNoCardForAPhaseTheLessonSkips()
        {
            Assert.IsNull(Tutorial.TipFor(1, RoundPhase.Npcs));
            Assert.IsNull(Tutorial.TipFor(2, RoundPhase.Dealer));
        }

        [Test]
        public void TipFor_theSecondLessonResultTeachesPushOnlyWhenTheHandPushed()
        {
            Assert.AreEqual("coachPushBody", Tutorial.TipFor(1, RoundPhase.Settlement, pushed: true).BodyKey);
            Assert.AreEqual("coachDealerBody", Tutorial.TipFor(1, RoundPhase.Settlement, pushed: false).BodyKey);
        }

        [Test]
        public void TipFor_pushingDoesNotChangeTheOtherLessons()
        {
            foreach (var lesson in new[] { 0, 2 })
                Assert.AreEqual(Tutorial.TipFor(lesson, RoundPhase.Settlement).BodyKey,
                    Tutorial.TipFor(lesson, RoundPhase.Settlement, pushed: true).BodyKey);
        }

        [Test]
        public void Active_passesThePushThroughToTheCard() =>
            Assert.AreEqual("coachPushBody", Tutorial.Active(false, true, 1, RoundPhase.Settlement, pushed: true).BodyKey);

        [Test]
        public void TipFor_theBettingCardQuotesTheTableMinimum() =>
            Assert.IsTrue(Tutorial.TipFor(0, RoundPhase.Betting).UsesMinimum);

        [Test]
        public void ResultKey_mapsEveryHeadlineTheEngineProduces()
        {
            foreach (var headline in new[]
            {
                "Dealer has blackjack", "Blackjack! You win", "You win!", "Dealer wins", "Push",
                "Blackjack — you sweep", "You sweep the table", "Higher hand takes it all",
            })
                Assert.IsNotNull(Guide.ResultKey(headline), headline);
        }

        [Test]
        public void TheThirdBettingLesson_skipsThePot_whereTheRuleDiffers()
        {
            Assert.AreEqual("coachPotBody", Tutorial.TipFor(2, RoundPhase.Betting, stake: TableCatalog.ByKey("bronze")).BodyKey);
            Assert.AreEqual("coachBetBody", Tutorial.TipFor(2, RoundPhase.Betting, stake: TableCatalog.ByKey("headsup")).BodyKey);
            Assert.AreEqual("coachBetBody", Tutorial.TipFor(2, RoundPhase.Betting, stake: TableCatalog.ByKey("highhand")).BodyKey);
        }
    }

    public class SavedGameTests
    {
        [Test]
        public void TrimmedHistory_keepsTheNewestFifty()
        {
            var history = Enumerable.Range(0, 60).Select(i => i < 10 ? RoundResult.Loss : RoundResult.Win).ToArray();
            var trimmed = new SavedGame { History = history }.TrimmedHistory;
            Assert.AreEqual(50, trimmed.Count);
            Assert.IsTrue(trimmed.All(r => r == RoundResult.Win));
        }
    }
}

namespace Blackjack.Core.Tests
{
    public class FeltMetricsTests
    {
        private const float PhoneWidth = 384f;

        [Test]
        public void TheDesignRoomDrawsAtFullScale()
        {
            var m = FeltMetrics.For(PhoneWidth, FeltMetrics.DesignHeight);
            Assert.AreEqual(1f, m.Scale, 1e-4);
            Assert.AreEqual(1f, m.VerticalFit, 1e-4);
        }

        [Test]
        public void AShortRoomSqueezesTheGapsAboveTheHand_andKeepsTheBetClearOfTheCards()
        {
            var m = FeltMetrics.For(PhoneWidth, 490f);
            Assert.AreEqual(1f, m.Scale, 1e-4, "cards keep their size");
            Assert.Less(m.VerticalFit, 1f);
            Assert.AreEqual(FeltMetrics.HeroCardsTop * m.VerticalFit, m.Y(FeltMetrics.HeroCardsTop), 1e-3);
            Assert.AreEqual(FeltMetrics.BetTop - FeltMetrics.HeroCardsTop, m.Y(FeltMetrics.BetTop) - m.Y(FeltMetrics.HeroCardsTop), 1e-3,
                "the rows under the hand keep their spacing");
            Assert.AreEqual(490f, m.Y(FeltMetrics.DesignHeight), 0.01f, "the design fills the room exactly");
        }

        [Test]
        public void PastTheSqueezeTheWholeFeltScales()
        {
            var m = FeltMetrics.For(PhoneWidth, 400f);
            Assert.AreEqual(400f / FeltMetrics.SqueezedHeight, m.Scale, 1e-4);
            Assert.AreEqual(FeltMetrics.MinVerticalFit, m.VerticalFit, 1e-4);
        }

        [Test]
        public void ATallRoomSpreadsALittle_andNeverScalesPastTheCap()
        {
            var tall = FeltMetrics.For(PhoneWidth, 900f);
            Assert.AreEqual(FeltMetrics.MaxVerticalFit, tall.VerticalFit, 1e-4);
            Assert.AreEqual(1f, tall.Scale, 1e-4);
            Assert.AreEqual(FeltMetrics.MaxScale, FeltMetrics.For(1600f, 2000f).Scale, 1e-4);
        }

        [Test]
        public void AWideTableCentresItsContent()
        {
            var m = FeltMetrics.For(1000f, 720f);
            Assert.AreEqual(FeltMetrics.MaxContentWidth, m.ContentWidth, 1e-3);
            Assert.AreEqual(m.CanvasWidth / 2f, m.CentreX, 1e-3);
            Assert.Greater(m.Inset, 0f);
        }

        [Test]
        public void SeatSlot_placesFirstBaseOnTheRightAndCurvesTowardTheHero()
        {
            var m = FeltMetrics.For(PhoneWidth, FeltMetrics.DesignHeight);
            var maya = m.SeatSlot(0);
            var jordan = m.SeatSlot(1);
            var sam = m.SeatSlot(2);
            var priya = m.SeatSlot(3);

            Assert.AreEqual(1, maya.Side, "first base sits on the dealer's left: the right of the screen");
            Assert.AreEqual(-1, priya.Side);
            Assert.Greater(maya.X, jordan.X, "the curve narrows toward the hero");
            Assert.Less(priya.X, sam.X);
            Assert.Greater(jordan.Y, maya.Y, "seats nearer the hero sit lower on the felt");
            Assert.AreEqual(maya.X - m.CentreX, m.CentreX - priya.X, 0.01f, "the table is symmetric");
            Assert.Less(maya.Tilt, 0f);
            Assert.Greater(priya.Tilt, 0f);
            for (var i = 0; i < TableCatalog.OpponentSeats; i++)
            {
                var seat = m.SeatSlot(i);
                Assert.GreaterOrEqual(seat.X - FeltMetrics.SeatCardWidth, m.Inset, $"seat {i} stays on the felt");
                Assert.LessOrEqual(seat.X + FeltMetrics.SeatCardWidth, m.Inset + m.ContentWidth, $"seat {i} stays on the felt");
            }
        }

        [Test]
        public void SeatSlot_widensWithTheTable()
        {
            var narrow = FeltMetrics.For(PhoneWidth, FeltMetrics.DesignHeight);
            var wide = FeltMetrics.For(900f, 900f);
            Assert.Greater(wide.SeatSlot(0).X - wide.SeatSlot(3).X, narrow.SeatSlot(0).X - narrow.SeatSlot(3).X);
        }

        [Test]
        public void CardSizesFollowTheDesignRules()
        {
            Assert.AreEqual(88f * 1.10f, FeltMetrics.HeroCardWidth, .001f);
            Assert.AreEqual(66f, FeltMetrics.CardWidth);
            Assert.AreEqual(FeltMetrics.CardHeight / FeltMetrics.CardWidth, FeltMetrics.HeroCardHeight / FeltMetrics.HeroCardWidth, 0.001f);
            Assert.AreEqual(42f * 1.15f, FeltMetrics.SeatCardWidth, .001f);
            Assert.AreEqual(46f * 1.15f, FeltMetrics.LowerSeatCardWidth, .001f);
            Assert.AreEqual(60f * 1.15f, FeltMetrics.SeatCardHeight, .001f);
        }

        [Test]
        public void TheDealersCardsOverlapByThirtyPercent_andTightenOnlyWhenTheyMust()
        {
            Assert.AreEqual(FeltMetrics.CardWidth * 0.7f, FeltMetrics.DealerCardStep(3, 384f), 1e-3);
            var tight = FeltMetrics.DealerCardStep(9, 300f);
            Assert.Less(tight, FeltMetrics.CardWidth * 0.7f);
            Assert.GreaterOrEqual(tight, 20f);
        }

        [Test]
        public void TheHeroHandSitsAboveItsBet_andTheBetStaysOnTheFelt()
        {
            Assert.LessOrEqual(FeltMetrics.HeroCardsTop + FeltMetrics.HeroCardHeight, FeltMetrics.BetTop + 2f);
            Assert.Less(FeltMetrics.HeroBadgeTop, FeltMetrics.HeroCardsTop);
            Assert.Less(FeltMetrics.BalanceTop, FeltMetrics.DesignHeight);
        }
    }
    public class ContrastTests
    {
        private static readonly Rgba White = new Rgba(1, 1, 1);
        private static readonly Rgba Black = new Rgba(0, 0, 0);

        [Test]
        public void Ratio_blackOnWhiteIs21AndEitherOrder() =>
            Assert.AreEqual(21.0, Contrast.Ratio(Black, White), 0.01, "black on white");

        [Test]
        public void Ratio_ofAColourWithItselfIsOne() =>
            Assert.AreEqual(1.0, Contrast.Ratio(Rgba.FromArgb(0xFF175943), Rgba.FromArgb(0xFF175943)), 1e-9);

        [Test]
        public void Ratio_matchesTheWcagReferenceGrey()
        {
            // #767676 is the lightest grey that passes 4.5:1 on white.
            var grey = Rgba.FromArgb(0xFF767676);
            Assert.AreEqual(4.54, Contrast.Ratio(grey, White), 0.01);
            Assert.AreEqual(Contrast.Ratio(grey, White), Contrast.Ratio(White, grey), 1e-12);
        }

        [Test]
        public void Ratio_flagsTheFeltTokensTheRulesReplace()
        {
            var felt = Rgba.FromArgb(0xFF175943);
            Assert.Less(Contrast.Ratio(Rgba.FromArgb(0xFF9AA79E), felt), Contrast.TextMinimum, "TextFaint on Felt");
            Assert.GreaterOrEqual(Contrast.Ratio(Rgba.FromArgb(0xFFCBD4CD), felt), Contrast.TextMinimum, "TextFaintOnFelt");
            Assert.GreaterOrEqual(Contrast.Ratio(Rgba.FromArgb(0xFFFFB4A6), felt), Contrast.TextMinimum, "LoseOnFelt");
        }

        [Test]
        public void Over_blendsByAlphaAndKeepsOpaqueColours()
        {
            var half = Contrast.Over(new Rgba(1, 1, 1, 0.5), Black);
            Assert.AreEqual(0.5, half.R, 1e-9);
            Assert.AreEqual(1.0, half.A, 1e-9);
            Assert.AreEqual(0.2, Contrast.Over(new Rgba(0.2, 0.4, 0.6), White).R, 1e-9);
        }

        [Test]
        public void RatioOver_fadedTextLosesContrast()
        {
            var solid = Contrast.RatioOver(new Rgba(1, 1, 1, 1), Black);
            var faded = Contrast.RatioOver(new Rgba(1, 1, 1, 0.3), Black);
            Assert.AreEqual(21.0, solid, 0.01);
            Assert.Less(faded, solid);
            Assert.AreEqual(1.0, Contrast.RatioOver(new Rgba(1, 1, 1, 0), Black), 1e-9);
        }
    }
}
