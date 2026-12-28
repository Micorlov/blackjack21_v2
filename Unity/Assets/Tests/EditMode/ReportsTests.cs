using System.Linq;
using Blackjack.Core;
using Blackjack.Game;
using Blackjack.Game.Services;
using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    /// <summary>What the game tells Firebase, and that it tells it nothing while the player has reports off.</summary>
    public class ReportsTests
    {
        private static Rig Reporting()
        {
            var rig = new Rig(boot: true);
            rig.C.SetAnalytics(true);
            rig.C.Set(s => s with { TurnTimerOn = false });
            rig.Analytics.Events.Clear();
            rig.Analytics.Screens.Clear();
            return rig;
        }

        [Test]
        public void AHand_reportsTheMoveTheResultAndTheVisit()
        {
            var rig = Reporting();
            var duel = TableCatalog.Tables.First(t => t.Opponents == 0);
            rig.C.EnterTable(duel);
            rig.C.PlaceBet(duel.Min);
            rig.C.UseShoe(T.Stacked("10", "6", "10", "7", "10"));
            rig.C.DealRound();
            Assert.IsTrue(rig.AdvanceUntil(() => rig.Round.Phase == RoundPhase.Playing));
            rig.C.PlayerStand();
            CollectionAssert.Contains(rig.Analytics.Events, AnalyticsEvent.PlayerMove);
            Assert.AreEqual("stand", rig.Analytics.LastParameters["move"]);
            Assert.IsTrue(rig.Analytics.LastParameters.ContainsKey("best_move"));
            Assert.IsTrue(rig.AdvanceUntil(() => rig.Round.Phase == RoundPhase.Settlement));
            var sent = rig.Analytics.All.Last(e => e.name == AnalyticsEvent.HandPlayed).parameters;
            Assert.AreEqual(duel.Min, sent["bet"]);
            Assert.AreEqual(16, sent["total"]);
            Assert.LessOrEqual(sent.Count, 25, "GA4 drops parameters past the 25th");
            rig.C.ExitTable();
            var left = rig.Analytics.All.Last(e => e.name == AnalyticsEvent.TableLeft).parameters;
            Assert.AreEqual(duel.Key, left["stake"]);
            Assert.AreEqual(1, left["hands"]);
            Assert.AreEqual(sent["net"], left["net"]);
            rig.Dispose();
        }

        [Test]
        public void TabsPagesAndSwitches_areReported()
        {
            var rig = Reporting();
            rig.C.SetLobbyTab(LobbyTab.Events);
            rig.C.OnOverlay("page_club");
            rig.C.OnOverlay(null);
            CollectionAssert.AreEqual(new[] { "lobby_events", "page_club", "lobby_events" }, rig.Analytics.Screens);
            rig.C.ToggleFourColorDeck();
            CollectionAssert.AreEqual(new[] { AnalyticsEvent.SettingChanged }, rig.Analytics.Events);
            Assert.AreEqual("four_color", rig.Analytics.LastParameters["setting"]);
            Assert.AreEqual("1", rig.Analytics.UserProperties["player_level"]);
            rig.Dispose();
        }

        [Test]
        public void WithReportsOff_nothingIsSent()
        {
            var rig = new Rig(boot: true);
            rig.C.ToggleFourColorDeck();
            rig.C.SetLobbyTab(LobbyTab.Events);
            rig.C.EnterTable(TableCatalog.Tables[0]);
            rig.C.ExitTable();
            Assert.IsEmpty(rig.Analytics.Events);
            Assert.IsEmpty(rig.Analytics.UserProperties);
            rig.C.SetAnalytics(true);
            Assert.IsNotEmpty(rig.Analytics.UserProperties, "the player's traits arrive once reports are allowed");
            rig.Dispose();
        }
    }
}
