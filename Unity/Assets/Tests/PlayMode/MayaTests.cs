using System.Collections;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game;
using Blackjack.Game.Services;
using Blackjack.Game.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Blackjack.PlayTests
{
    public class MayaTests
    {
        [Test]
        public void AllLinesHaveCaptionsMotionAndMatchingLengths()
        {
            var tracks = JsonUtility.FromJson<SpeechLibrary>(Resources.Load<TextAsset>("Maya/SpeechTiming").text).tracks;
            var clips = Resources.LoadAll<AudioClip>("Maya/Voice");
            CollectionAssert.AreEquivalent(clips.Select(c => c.name), tracks.Select(t => t.clip));
            foreach (var track in tracks)
            {
                var clip = clips.Single(c => c.name == track.clip);
                Assert.IsNotEmpty(track.caption);
                Assert.That(track.frames.Length, Is.EqualTo(clip.length * 50 + 1).Within(1.1f), clip.name);
                Assert.IsTrue(track.frames.Any(f => (f & 63) > 0), clip.name);
                Assert.AreEqual(0, track.frames.Last());
            }
            Assert.IsNotNull(Resources.Load<Texture2D>("Maya/DealerQueen"));
            Assert.AreNotEqual(UnitySoundService.ResultKey(GameVoice.PlayerWin), UnitySoundService.ResultKey(GameVoice.Push));
            Assert.AreNotEqual(UnitySoundService.ResultKey(GameVoice.PlayerLose), UnitySoundService.ResultKey(GameVoice.Push));
        }

        [UnityTest]
        public IEnumerator ReenterAllTablesAndInterruptSpeech()
        {
            var stage = Shots.Create(1080, 2400, 3);
            var host = new GameObject("Dealer test");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, rng: new System.Random(2), boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, DisplayName = "Alex", TutorialDismissed = true });
            AppRoot.Attach(stage.Root, game);
            try
            {
                yield return Shots.Capture(stage, "maya_lobby");
                var tap = stage.Root.GetComponentsInChildren<Pressable>().Single(p => p.name == "TalkToMaya");
                tap.OnClick();
                yield return new WaitForSecondsRealtime(.4f);
                Assert.AreEqual("mayaHello", sound.DealerVoice.clip.name);
                Assert.IsTrue(stage.Root.GetComponentInChildren<MayaStage>().ShowingCaption);
                game.ToggleVoice();
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                tap.OnClick();
                yield return null;
                Assert.IsTrue(stage.Root.GetComponentInChildren<MayaStage>().ShowingCaption);
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                game.Force(game.State with { VoiceOn = true });
                foreach (var stake in TableCatalog.Tables)
                {
                    game.EnterTable(stake);
                    yield return Shots.Settle(6, .3f);
                    Assert.AreEqual(1, Object.FindObjectsByType<DealerActor>(FindObjectsSortMode.None).Length);
                    Assert.IsTrue(stage.Root.GetComponentInChildren<MayaStage>().ShowingCaption);
                    Assert.That(sound.DealerVoice.timeSamples, Is.GreaterThan(0));
                    game.PlaceBet(stake.Min);
                    game.DealRound();
                    Assert.IsFalse(sound.DealerVoice.isPlaying);
                    yield return Shots.Capture(stage, "maya_" + stake.Key, 4, .55f);
                    game.ExitTable();
                    Assert.IsFalse(sound.DealerVoice.isPlaying);
                    yield return null;
                }
            }
            finally
            {
                Object.Destroy(host);
                Shots.Destroy(stage);
            }
        }
    }
}
