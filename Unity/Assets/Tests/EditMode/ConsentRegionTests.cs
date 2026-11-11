using Blackjack.Game;
using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    public class ConsentRegionTests
    {
        [TestCase("DE"), TestCase("fr"), TestCase("IE"), TestCase("SE"), TestCase("NO"), TestCase("IS"), TestCase("LI"),
         TestCase("GB"), TestCase("CH"), TestCase("GI"), TestCase("JE"), TestCase("GG"), TestCase("IM"), TestCase(" de "),
         TestCase(""), TestCase(null), TestCase("  ")]
        public void EeaUkSwitzerlandAndUnknown_areConsentRestricted(string region) =>
            Assert.IsTrue(ConsentRegions.IsConsentRestricted(region), region ?? "(null)");

        [TestCase("US"), TestCase("IL"), TestCase("CA"), TestCase("BR"), TestCase("JP"), TestCase("AU"), TestCase("IN"), TestCase("MX")]
        public void OtherRegions_areNot(string region) => Assert.IsFalse(ConsentRegions.IsConsentRestricted(region), region);

        [Test]
        public void AllTwentySevenEuMembersAreCovered()
        {
            foreach (var c in new[] { "AT", "BE", "BG", "HR", "CY", "CZ", "DK", "EE", "FI", "FR", "DE", "GR", "HU", "IE", "IT", "LV", "LT",
                                      "LU", "MT", "NL", "PL", "PT", "RO", "SK", "SI", "ES", "SE" })
                Assert.IsTrue(ConsentRegions.IsConsentRestricted(c), c);
        }

        [Test]
        public void Analytics_needsAnExplicitOptIn_andIsNeverOnWhereAgeCannotBeConfirmed()
        {
            Assert.IsFalse(AnalyticsPolicy.Allowed(false, "US"), "off until the player opts in");
            Assert.IsTrue(AnalyticsPolicy.Allowed(true, "US"));
            Assert.IsFalse(AnalyticsPolicy.Allowed(true, "DE"), "opting in does not override the region rule");
            Assert.IsFalse(AnalyticsPolicy.Allowed(true, "GB"));
            Assert.IsFalse(AnalyticsPolicy.Allowed(true, ""), "an unknown region counts as restricted");
        }

        [Test]
        public void AnalyticsIsOffByDefault_andAnOldDefaultOnSaveIsNotAChoice()
        {
            var rig = new Rig();
            Assert.IsFalse(rig.C.State.AnalyticsOn);
            Assert.IsFalse(rig.C.State.AnalyticsChoiceMade);
            rig.Dispose();

            var fresh = new SavedGame();
            Assert.IsFalse(fresh.AnalyticsOn);
            Assert.IsFalse(fresh.AnalyticsChoiceMade);
        }
    }
}
