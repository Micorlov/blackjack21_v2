using System.Collections;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game;
using Blackjack.Game.UI;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Blackjack.PlayTests
{
    public class ExpansionFlowTests
    {
        [UnityTest]
        public IEnumerator ClubPagesAndCustomTableOnSmallPhone()
        {
            var round = ClubGames.Play(42,"SS");
            var run = ScenarioRun.Start(new Scenario("expansion", () => new AppState { Screen = AppScreen.Lobby,
                Club = new ClubProgress { Xp = 1300, Album = 31, Stamps = new[]{10,1,2,3} },
                Round = new RoundState {Reviews = round.Reviews}
            }),1080,2400,3);
            void Tap(string id) => run.Stage.Root.GetComponentsInChildren<Pressable>().Single(p=>p.name == id).OnPointerClick(null);
            try
            {
                yield return null;
                Tap("OpenClub");
                yield return Shots.Capture(run.Stage,"exp-home");
                foreach (string id in new[]{"SocialClub","Album","Academy","Passport","Cloud","Elimination","Multi"})
                {
                    Tap(id);
                    yield return Shots.Capture(run.Stage,"exp-"+id);
                    if (id == "SocialClub")
                    {
                        foreach (var feature in new[]{"StartDuel","BeatHand","PrivateTable"})
                        {
                            Tap(feature);
                            yield return Shots.Capture(run.Stage,"exp-"+feature);
                            run.Controller.HandleBack();
                            yield return null;
                        }
                    }
                    if (id == "Multi")
                    {
                        Tap("CustomDeal");
                        yield return Shots.Capture(run.Stage,"exp-deal");
                    }
                    run.Controller.HandleBack();
                    yield return null;
                }
                run.Controller.HandleBack();
                yield return null;
                Tap("OpenDaily");
                yield return null;
                Tap("MayaChallenge");
                yield return Shots.Capture(run.Stage,"exp-maya-play");
                Assert.AreEqual(1000,run.Controller.Round.Chips);
            }
            finally { run.Stop(); }
        }

        [UnityTest]
        public IEnumerator SideMenuOnSmallPhone()
        {
            var run = ScenarioRun.Start(Scenarios.All.First(s=>s.Name=="table_betting"),1080,2400,3);
            try
            {
                yield return Shots.Capture(run.Stage,"exp-table");
                run.Stage.Root.GetComponentsInChildren<Pressable>().Single(p=>p.name == "SideBet").OnPointerClick(null);
                yield return Shots.Capture(run.Stage,"exp-side");
            }
            finally { run.Stop(); }
        }
    }
}
