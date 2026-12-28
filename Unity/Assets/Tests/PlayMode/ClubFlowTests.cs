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
    public class ClubFlowTests
    {
        [Test]
        public void ClubSpeechMatchesEveryClip()
        {
            var tracks = JsonUtility.FromJson<SpeechLibrary>(Resources.Load<TextAsset>("Maya/ClubSpeech").text).tracks;
            var voices = Resources.LoadAll<AudioClip>("Maya/ClubVoice");
            CollectionAssert.AreEquivalent(voices.Select(v => v.name), tracks.Select(t => t.clip));
            foreach (var t in tracks)
            {
                var clip = voices.Single(v => v.name == t.clip);
                Assert.That(t.frames.Length, Is.EqualTo(clip.length * 50 + 1).Within(1.1f), t.clip);
                Assert.IsNotEmpty(DealerActor.Caption(t.clip));
                Assert.AreEqual(0, t.frames.Last());
            }
        }

        [UnityTest]
        public IEnumerator NarrowPhoneCanReachEveryClubMode()
        {
            var run = ScenarioRun.Start(new Scenario("club", () => new AppState { Screen = AppScreen.Lobby,
                Club = new ClubProgress { Xp = 245, Bank = 225, LastXp = 30, LastPrize = 50 },
            }), 1080, 2400, 3);
            var root = run.Stage.Root;
            void Tap(string name) => root.GetComponentsInChildren<Pressable>().Single(p => p.name == name).OnPointerClick(null);
            IEnumerator Shot(string name) => Shots.Capture(run.Stage, name, 4, .15f);
            try
            {
                yield return Shot("club-lobby");
                Tap("Rail_crown");
                yield return Shot("club-home");
                Tap("OpenDaily");
                yield return Shot("club-daily");
                run.Controller.HandleBack();
                yield return null;
                foreach (var id in new[] { "Practice", "Cup", "Style", "Season", "Awards", "Stories", "Arcade" })
                {
                    Tap(id);
                    yield return Shot("club-" + id);
                    if (id == "Stories")
                    {
                        Tap("Postcards");
                        yield return Shot("club-story");
                        var art = root.GetComponentsInChildren<UnityEngine.UI.RawImage>().Single(t => t.name == "Postcard");
                        Assert.IsNotNull(art.texture);
                        Assert.AreEqual("MayaPostcards", art.texture.name);
                        Tap("StoryNext");
                        Assert.AreEqual(1, run.Controller.Club.Story);
                        run.Controller.HandleBack();
                        yield return null;
                        Tap("MayaChat");
                        yield return Shot("club-chat");
                        run.Controller.HandleBack();
                        yield return null;
                    }
                    if (id == "Arcade")
                    {
                        for (int i = 0; i < BonusRound.Count; i++)
                        {
                            Tap("Arcade" + i);
                            yield return Shot("club-bonus" + i);
                            Tap(i == (int)BonusKind.Gold ? "StopGold" : "Pick0");
                            yield return null;
                            run.Controller.HandleBack();
                            yield return null;
                        }
                    }
                    run.Controller.HandleBack();
                    yield return null;
                }
                Tap("CollectClub");
                yield return null;
                Assert.AreEqual(0, run.Controller.Club.Bank);
                Assert.AreEqual(TableCatalog.StartingChips + 225, run.Controller.Round.Chips);
                Assert.IsFalse(root.GetComponentsInChildren<TMP_Text>().Any(t => t.text.StartsWith("club")));
            }
            finally { run.Stop(); }
        }
    }
}
