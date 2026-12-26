using System.Collections;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game;
using Blackjack.Game.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace Blackjack.PlayTests
{
    public class ReviewTests
    {
        private static RoundState Settled()
        {
            var round = new RoundState
            {
                Stake = TableCatalog.ByKey("headsup"), Phase = RoundPhase.Dealer, HoleRevealed = true,
                Duel = new DuelScore(2, 1), Chips = 800,
                DealerHand = new[] { new PlayingCard("9", "♦"), new PlayingCard("4", "♠"), new PlayingCard("5", "♥") },
                Hands = new[] { new Hand(new[] { new PlayingCard("8", "♣"), new PlayingCard("3", "♦"),
                    new PlayingCard("10", "♠") }, 200, HandStatus.Stood, true) },
            };
            return Settlement.Settle(round, new string[0]);
        }

        [UnityTest]
        public IEnumerator NetFiltersRecalculateTotals()
        {
            var sample = Settled().Reviews.Single();
            var rows = new[] { 200, -100, 150, 0, -50, 300, -200, 100, 200, -100 }
                .Select((net, i) => sample with { Net = net, Number = 42 - i,
                    Table = TableCatalog.Tables[(4 + i) % TableCatalog.Tables.Length].Key }).ToArray();
            var run = ScenarioRun.Start(new Scenario("filtered", () => new AppState { Screen = AppScreen.Stats },
                (g, overlays) => ReviewPage.Show(overlays, rows, true)), 1080, 2400, 3);
            try
            {
                yield return Shots.Capture(run.Stage, "review-trend");
                var root = run.Stage.Root;
                Assert.AreEqual(10, root.GetComponentsInChildren<Transform>().Count(t => t.name == "Net"));
                root.GetComponentsInChildren<TMP_Text>().Single(t => t.text == Loc.T("reviewLoss"))
                    .GetComponentInParent<Pressable>().OnPointerClick(null);
                yield return null;
                Assert.AreEqual(4, root.GetComponentsInChildren<Pressable>().Count(p => p.name == "ReviewEntry"));
                Assert.IsTrue(root.GetComponentsInChildren<TMP_Text>().Any(t => t.text == "−$450"));
            }
            finally { run.Stop(); }
        }

        [UnityTest]
        public IEnumerator ReplayNavigatesWithoutChangingTheBankroll()
        {
            var state = Settled();
            var run = ScenarioRun.Start(new Scenario("review", () => new AppState
            {
                Screen = AppScreen.Stats, FourColorDeck = true, Round = state,
            }), 1080, 2400, 3);
            var root = run.Stage.Root;
            void Tap(string name) => root.GetComponentsInChildren<Pressable>().Single(p => p.name == name).OnPointerClick(null);
            bool Visible(string label) => root.GetComponentsInChildren<TMP_Text>().Any(t => t.text == label);
            try
            {
                yield return run.Settle();
                Tap("ReviewHistory");
                yield return Shots.Capture(run.Stage, "review-list");
                Tap("ReviewEntry");
                yield return Shots.Capture(run.Stage, "review-deal");
                Assert.IsTrue(root.GetComponentsInChildren<Transform>().Any(t => t.name == "CardBack"));
                Assert.IsTrue(root.GetComponentsInChildren<TMP_Text>().Any(t => t.text == "8" && t.color == Theme.ClubGreen));
                foreach (var frame in state.Reviews.Single().Frames().Skip(1))
                {
                    Tap("ReviewNext");
                    yield return null;
                }
                yield return Shots.Capture(run.Stage, "review-result");
                Assert.IsTrue(Visible(Loc.T("gameRoundResult")));
                Assert.IsTrue(Visible("+$200"));
                Assert.IsFalse(root.GetComponentsInChildren<Transform>().Any(t => t.name == "CardBack"));
                Assert.AreSame(state, run.Controller.Round);
            }
            finally { run.Stop(); }
        }

        [UnityTest]
        public IEnumerator ThirdWinOffersRematch()
        {
            var run = ScenarioRun.Start(new Scenario("duel", () => new AppState
            {
                Screen = AppScreen.Table, Round = Settled(), TutorialDismissed = true, FourColorDeck = true,
            }), 1080, 2400, 3);
            try
            {
                yield return Shots.Capture(run.Stage, "duel-win");
                var labels = run.Stage.Root.GetComponentsInChildren<TMP_Text>();
                Assert.IsTrue(labels.Any(t => t.text.Contains(Loc.T("duelWon"))));
                Assert.IsTrue(labels.Any(t => t.text == Loc.T("duelRematch")));
            }
            finally { run.Stop(); }
        }
    }
}
