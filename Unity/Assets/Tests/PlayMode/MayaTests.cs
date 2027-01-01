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
                if (clip.name.StartsWith("joke"))
                {
                    Assert.That(track.PhraseBreak(), Is.InRange(.5f, clip.length - .5f), clip.name);
                    Assert.That(track.caption.IndexOfAny(new[] { '.', '?' }), Is.InRange(1, track.caption.Length - 3));
                }
            }
            Assert.IsNotNull(Resources.Load<Texture2D>("Maya/DealerQueen"));
            Assert.AreNotEqual(UnitySoundService.ResultKey(GameVoice.PlayerWin), UnitySoundService.ResultKey(GameVoice.Push));
            Assert.AreNotEqual(UnitySoundService.ResultKey(GameVoice.PlayerLose), UnitySoundService.ResultKey(GameVoice.Push));
            var spoken = clips.Concat(Resources.LoadAll<AudioClip>("Maya/ClubVoice")).ToArray();
            foreach (GameVoice cue in System.Enum.GetValues(typeof(GameVoice)))
                Assert.IsTrue(spoken.Any(c => c.name == UnitySoundService.ResultKey(cue)), cue.ToString());
            CollectionAssert.AreEquivalent(new[] { "chip", "deal", "win", "lose", "push", "blackjack", "turn", "pot_celebration" },
                Resources.LoadAll<AudioClip>("Sfx").Select(c => c.name));
        }

        [Test]
        public void ResultsSeparateCloseLossesPushesAndStreaks()
        {
            var hand = new RoundState
            {
                Phase = RoundPhase.Settlement,
                DealerHand = new[] { new PlayingCard("10", "♠"), new PlayingCard("9", "♦") },
                Hands = new[] { new Hand(new[] { new PlayingCard("10", "♦"), new PlayingCard("8", "♠") }, 100, HandStatus.Stood) },
                Stats = new StatsSummary(Wins: 1, Losses: 1, Pushes: 1)
            };
            Assert.AreEqual("lose3", MayaBanter.Result(hand, GameVoice.PlayerLose, 0));
            var surrendered = hand with { Hands = new[] { hand.ActiveHand with { Status = HandStatus.Surrendered } } };
            Assert.AreNotEqual("lose3", MayaBanter.Result(surrendered, GameVoice.PlayerLose, 0));
            Assert.AreEqual("split", MayaBanter.Result(hand, GameVoice.Push, 0));
            Assert.AreEqual("mayaFirst", MayaBanter.Result(hand, GameVoice.PlayerWin, 0));
            var streak = hand with { Stats = new StatsSummary(Wins: 4, CurrentStreak: 3), MessageType = MessageType.Win };
            Assert.AreEqual("mayaStreak", MayaBanter.Result(streak, GameVoice.PlayerWin, 0));
            Assert.IsNull(MayaBanter.Result(streak, GameVoice.PlayerPot, 0));
            Assert.AreEqual("mayaStreak", MayaBanter.AfterResult(streak, 0, "sweepWin01"));
            Assert.IsNull(MayaBanter.Result(streak, GameVoice.PlayerWin, 2));
            Assert.IsNull(MayaBanter.AfterResult(streak, 2, "you"));
            Assert.IsNull(MayaBanter.AfterResult(streak with { Phase = RoundPhase.Playing }, 0, "you"));
        }

        [TestCase(2, 0, "yourPoint")]
        [TestCase(1, 2, "myPoint")]
        [TestCase(2, 2, "deciding")]
        [TestCase(3, 0, "mayaSweep")]
        [TestCase(3, 2, "duelWon")]
        [TestCase(2, 3, "duelLost")]
        public void DuelRemarksFollowTheScoreOnlyInHeadsUp(int you, int maya, string line)
        {
            var hand = new RoundState { Phase = RoundPhase.Settlement, Stake = TableCatalog.ByKey("headsup"),
                Duel = new DuelScore(you, maya), MessageType = you > maya ? MessageType.Win : MessageType.Lose };
            Assert.AreEqual(line, MayaBanter.AfterResult(hand, 0, "dealer"));
            Assert.IsNull(MayaBanter.AfterResult(hand with { MessageType = MessageType.Push }, 0, "even"));
            Assert.IsNull(MayaBanter.AfterResult(hand with { Stake = TableCatalog.ByKey("trio") }, 0, "dealer"));
            Assert.IsNotNull(Resources.Load<AudioClip>("Maya/Voice/" + line));
        }

        [UnityTest]
        public IEnumerator MayaVolunteersACommentAfterTheTotalAndYieldsToPlay()
        {
            var stage = Shots.Create(1080, 2400, 3);
            var host = new GameObject("Table conversation");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, TutorialDismissed = true, Club = new ClubProgress { Talk = 1 } });
            AppRoot.Attach(stage.Root, game);
            IEnumerator WaitForLine(string key)
            {
                float timeout = Time.realtimeSinceStartup + 8;
                while (sound.DealerVoice.clip?.name != key && Time.realtimeSinceStartup < timeout) yield return null;
                Assert.AreEqual(key, sound.DealerVoice.clip?.name);
            }
            try
            {
                yield return WaitForLine("hostTour");
                game.EnterTable(TableCatalog.ByKey("headsup"));
                yield return WaitForLine("challenge");
                var ranks = new[] { "10", "8", "10", "7" };
                var cards = ranks.Concat(Enumerable.Repeat("2", 20)).Reverse().Select(r => new PlayingCard(r, "♠"));
                game.UseShoe(new Shoe(new System.Random(1), cards));
                game.PlaceBet(100);
                game.DealRound();
                yield return WaitForLine("you_have|eighteen");
                yield return WaitForLine("mayaCharm");
                yield return Shots.Capture(stage, "maya_turn_comment", 3, .25f);
                var caption = stage.Root.GetComponentsInChildren<TMPro.TextMeshProUGUI>()
                    .Single(t => t.transform.parent.name == "Subtitles");
                Assert.AreEqual(DealerActor.Caption("mayaCharm"), caption.text);
                Assert.IsFalse(caption.isTextOverflowing);
                game.PlayerStand();
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                yield return WaitForLine("dealer_has|seventeen");
                yield return WaitForLine("mayaFirst");
                game.ToggleVoice();
                var tap = stage.Root.GetComponentsInChildren<Pressable>().Single(p => p.name == "TalkToMaya");
                tap.OnClick();
                yield return Shots.Settle(3, .1f);
                Assert.AreEqual(DealerActor.Caption("mayaFirst"), caption.text);
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                game.NextHand();
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                game.Force(game.State with { VoiceOn = true, Club = game.Club with { Talk = 2 } });
                yield return new WaitForSecondsRealtime(1.9f);
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                Assert.IsFalse(stage.Root.GetComponentInChildren<MayaStage>().ShowingCaption);
            }
            finally { Shots.Destroy(stage); Object.Destroy(host); }
        }

        [UnityTest]
        public IEnumerator TableMuteStopsVoiceAndEffectsWithoutChangingTheHand()
        {
            var stage = Shots.Create(1080, 2400, 3);
            var host = new GameObject("TableAudio");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, TutorialDismissed = true });
            AppRoot.Attach(stage.Root, game);
            try
            {
                game.EnterTable(TableCatalog.Tables[0]);
                yield return Shots.Settle(5, .2f);
                var button = stage.Root.GetComponentsInChildren<Pressable>().Single(p => p.name == "TableSound");
                var icon = button.GetComponentsInChildren<UnityEngine.UI.Image>().Single(i => i.sprite == Icons.Get("volume_up"));
                var hand = game.Round;
                sound.Play(GameSfx.Win);
                sound.PlayWords(new[] { "you_have" });
                sound.PlayWords(new[] { "seventeen" });
                Assert.IsNotNull(sound.DealerVoice.clip);
                button.OnPointerClick(null);
                Assert.IsFalse(game.State.SoundOn);
                Assert.IsTrue(game.State.VoiceOn);
                Assert.IsNull(sound.DealerVoice.clip);
                Assert.IsFalse(host.GetComponents<AudioSource>().Any(source => source.isPlaying));
                yield return Shots.Capture(stage, "table-muted", 2, .1f);
                Assert.AreSame(Icons.Get("volume_off"), icon.sprite);
                button.OnPointerClick(null);
                yield return null;
                Assert.IsTrue(game.State.SoundOn);
                Assert.AreSame(Icons.Get("volume_up"), icon.sprite);
                Assert.IsNull(sound.DealerVoice.clip);
                Assert.AreSame(hand, game.Round);
            }
            finally { Shots.Destroy(stage); Object.Destroy(host); }
        }

        [UnityTest]
        public IEnumerator JokesRotateAcrossScreensAndWaitForThePunchline()
        {
            var stage = Shots.Create(1080, 2400, 3);
            var host = new GameObject("Jokes");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, TutorialDismissed = true });
            AppRoot.Attach(stage.Root, game);
            void Tap() => stage.Root.GetComponentsInChildren<Pressable>().Single(p => p.name == "TalkToMaya").OnClick();
            string Caption() => stage.Root.GetComponentsInChildren<TMPro.TextMeshProUGUI>()
                .Single(t => t.transform.parent.name == "Subtitles").text;
            try
            {
                yield return Shots.Settle(5, .2f);
                Tap();
                Assert.AreEqual("mayaHello", sound.DealerVoice.clip.name);
                Tap();
                var jokes = new System.Collections.Generic.HashSet<string> { sound.DealerVoice.clip.name };
                Tap();
                Assert.AreEqual("mayaVegas", sound.DealerVoice.clip.name);
                game.EnterTable(TableCatalog.ByKey("headsup"));
                yield return Shots.Settle(5, .2f);
                var recorded = Resources.LoadAll<AudioClip>("Maya/Voice").Select(c => c.name)
                    .Where(key => key.StartsWith("joke")).ToArray();
                for (int i = 1; i < recorded.Length; i++)
                {
                    Tap();
                    Assert.IsTrue(jokes.Add(sound.DealerVoice.clip.name));
                }
                CollectionAssert.AreEquivalent(recorded, jokes);
                var last = sound.DealerVoice.clip;
                Tap();
                var clip = sound.DealerVoice.clip;
                Assert.AreNotEqual(last, clip);
                yield return Shots.Capture(stage, "maya_setup", 2, .15f);
                var full = DealerActor.Caption(clip.name);
                Assert.AreEqual(full.Substring(0, full.IndexOfAny(new[] { '.', '?' }) + 1), Caption());
                sound.DealerVoice.time = clip.length - .9f;
                yield return Shots.Capture(stage, "maya_punchline", 2, .15f);
                Assert.AreEqual(full, Caption());
                game.ToggleVoice();
                Tap();
                yield return Shots.Settle(3, .1f);
                var setup = Caption();
                yield return new WaitForSecondsRealtime(2.3f);
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                StringAssert.StartsWith(setup + " ", Caption());
                game.PlaceBet(game.Round.Stake.Min);
                game.DealRound();
                yield return null;
                Assert.IsFalse(stage.Root.GetComponentInChildren<MayaStage>().ShowingCaption);
            }
            finally
            {
                Object.Destroy(host);
                Shots.Destroy(stage);
            }
        }

        [UnityTest]
        public IEnumerator IdleJokesAlternateWithCommentsAndYieldToDeal()
        {
            var stage = Shots.Create();
            var host = new GameObject("Idle joke");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, TutorialDismissed = true });
            AppRoot.Attach(stage.Root, game);
            void FinishHand()
            {
                game.Force(game.State with { Round = game.Round with { Phase = RoundPhase.Settlement, Message = "Push" } });
                game.NextHand();
            }
            try
            {
                game.EnterTable(TableCatalog.ByKey("headsup"));
                yield return Shots.Settle(4, .2f);
                FinishHand();
                game.PlaceBet(game.Round.Stake.Min);
                yield return new WaitForSecondsRealtime(1.8f);
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                FinishHand();
                yield return new WaitForSecondsRealtime(1.8f);
                StringAssert.StartsWith("joke", sound.DealerVoice.clip.name);
                game.PlaceBet(game.Round.Stake.Min);
                game.DealRound();
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                FinishHand();
                yield return new WaitForSecondsRealtime(1.8f);
                Assert.AreEqual("mayaBold", sound.DealerVoice.clip?.name);
                FinishHand();
                yield return new WaitForSecondsRealtime(1.8f);
                StringAssert.StartsWith("joke", sound.DealerVoice.clip.name);
            }
            finally
            {
                Object.Destroy(host);
                Shots.Destroy(stage);
            }
        }

        [UnityTest]
        public IEnumerator NamedBustJoinsAudioAndPreservesCaptionPunctuation()
        {
            var stage = Shots.Create(1080, 2400, 3);
            var host = new GameObject("Bust calls");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, TutorialDismissed = true });
            AppRoot.Attach(stage.Root, game);
            try
            {
                game.EnterTable(TableCatalog.ByKey("bronze"));
                yield return Shots.Settle(5, .25f);
                foreach (var name in BustCalls.RecordedNames)
                    Assert.IsNotNull(Resources.Load<AudioClip>("Maya/Voice/name" + name), name);
                var recorded = Resources.LoadAll<AudioClip>("Maya/Voice").Select(c => c.name)
                    .Where(key => key.StartsWith("tease")).ToArray();
                var calls = new BustCalls();
                CollectionAssert.AreEquivalent(recorded, recorded.Select(_ => calls.Next("nameMia")[1]).ToArray());
                Assert.IsNotNull(sound.PlayWords(new[] { "nameMia", "tease02" }));
                var clip = sound.DealerVoice.clip;
                Assert.AreEqual("Mia! Want a receipt for that card?", DealerActor.Caption(clip.name));
                Assert.AreEqual(Resources.Load<AudioClip>("Maya/Voice/nameMia").samples +
                    Resources.Load<AudioClip>("Maya/Voice/tease02").samples, clip.samples);
                sound.SilenceVoice();
                Assert.IsNotNull(sound.PlayWords(new[] { "@Noa", "tease01" }));
                yield return Shots.Settle(4, .15f);
                Assert.AreEqual("Noa! Twenty-one was the exit!", DealerActor.Caption(sound.DealerVoice.clip.name));

                // Two consecutive busts in a real deal. Maya must name both seats in order.
                var ranks = new[] { "10","6", "10","5", "10","8", "10","8", "10","6", "10","7", "K","9" };
                var cards = ranks.Concat(Enumerable.Repeat("2", 20)).Reverse().Select(r => new PlayingCard(r, "♠"));
                game.UseShoe(new Shoe(new System.Random(1), cards));
                game.PlaceBet(100);
                game.DealRound();
                yield return new WaitForSecondsRealtime(.85f);
                StringAssert.StartsWith("nameMia|tease", sound.DealerVoice.clip.name);
                Assert.IsTrue(stage.Root.GetComponentInChildren<MayaStage>().ShowingCaption);
                yield return Shots.Capture(stage, "maya_bust", 2, .2f);
                float timeout = Time.realtimeSinceStartup + 4;
                while (Time.realtimeSinceStartup < timeout && sound.DealerVoice.clip?.name.StartsWith("nameJordan|") != true)
                    yield return null;
                StringAssert.StartsWith("nameJordan|tease", sound.DealerVoice.clip.name);
                game.ExitTable();
                Assert.IsFalse(sound.DealerVoice.isPlaying);
            }
            finally
            {
                Object.Destroy(host);
                Shots.Destroy(stage);
            }
        }

        [UnityTest]
        public IEnumerator NamedTotalsJoinTheRightClipsAndStayInSeatOrder()
        {
            var stage = Shots.Create(1080, 2400, 3);
            var host = new GameObject("Table totals");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, TutorialDismissed = true });
            AppRoot.Attach(stage.Root, game);
            try
            {
                game.EnterTable(TableCatalog.ByKey("trio"));
                yield return Shots.Settle(5, .25f);
                var ranks = new[] { "10","8", "10","9", "10","6", "10","7" };
                var cards = ranks.Concat(Enumerable.Repeat("2", 20)).Reverse().Select(r => new PlayingCard(r, "♠"));
                game.UseShoe(new Shoe(new System.Random(1), cards));
                game.PlaceBet(100);
                game.DealRound();
                yield return new WaitForSecondsRealtime(.85f);
                var clip = sound.DealerVoice.clip;
                Assert.AreEqual("Mia, eighteen.", DealerActor.Caption(clip.name));
                Assert.AreEqual(Resources.Load<AudioClip>("Maya/Voice/nameMia").samples +
                    Resources.Load<AudioClip>("Maya/Voice/eighteen").samples, clip.samples);
                yield return Shots.Capture(stage, "maya_total", 2, .2f);
                float timeout = Time.realtimeSinceStartup + 4;
                while (Time.realtimeSinceStartup < timeout && sound.DealerVoice.clip?.name != "nameJordan|nineteen")
                    yield return null;
                Assert.AreEqual("Jordan, nineteen.", DealerActor.Caption(sound.DealerVoice.clip.name));
                game.ExitTable();

                // No prepared device voice. The caption still includes the name and only the number plays.
                Assert.IsNotNull(sound.PlayWords(new[] { "@Noa", "twenty", "one" }));
                clip = sound.DealerVoice.clip;
                Assert.AreEqual("Noa, twenty one.", DealerActor.Caption(clip.name));
                Assert.AreEqual(Resources.Load<AudioClip>("Maya/Voice/twenty").samples +
                    Resources.Load<AudioClip>("Maya/Voice/one").samples, clip.samples);
                yield return Shots.Settle(4, .15f);
            }
            finally
            {
                Object.Destroy(host);
                Shots.Destroy(stage);
            }
        }

        [UnityTest]
        public IEnumerator SweepCheerMatchesTheCaptionAndReplaysOnTap()
        {
            var stage = Shots.Create(1080, 2400, 3);
            var host = new GameObject("Sweep win");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, TutorialDismissed = true });
            AppRoot.Attach(stage.Root, game);
            try
            {
                game.EnterTable(TableCatalog.ByKey("trio"));
                yield return Shots.Settle(4, .15f);
                var ranks = new[] { "10", "6", "10", "8", "10", "A", "10", "7", "K" };
                var cards = ranks.Concat(Enumerable.Repeat("2", 20)).Reverse().Select(r => new PlayingCard(r, "♠"));
                game.UseShoe(new Shoe(new System.Random(1), cards));
                game.PlaceBet(100);
                game.DealRound();
                float timeout = Time.realtimeSinceStartup + 15;
                while (sound.DealerVoice.clip?.name.StartsWith("sweepWin") != true && Time.realtimeSinceStartup < timeout)
                    yield return null;
                Assert.IsTrue(game.Round.SweepInfo.HeroTook);
                var key = sound.DealerVoice.clip?.name;
                StringAssert.StartsWith("sweepWin", key);
                yield return Shots.Capture(stage, "maya_sweep_win", 3, .35f);
                var head = stage.Root.GetComponentsInChildren<RectTransform>().Single(t => t.name == "Head" && t.parent.name == "Sheet");
                var net = head.GetComponentsInChildren<TMPro.TextMeshProUGUI>().Last();
                Assert.LessOrEqual(net.preferredWidth, net.rectTransform.rect.width + .5f, "the headline runs into the amount");
                var subtitle = stage.Root.GetComponentsInChildren<TMPro.TextMeshProUGUI>()
                    .Single(t => t.transform.parent.name == "Subtitles");
                Assert.AreEqual(DealerActor.Caption(key), subtitle.text);
                Assert.IsFalse(subtitle.isTextOverflowing);
                var tap = stage.Root.GetComponentsInChildren<Pressable>().Single(p => p.name == "TalkToMaya");
                sound.SilenceVoice();
                tap.OnClick();
                Assert.AreEqual(key, sound.DealerVoice.clip.name);
                game.ToggleVoice();
                tap.OnClick();
                yield return Shots.Settle(3, .1f);
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                Assert.IsTrue(subtitle.gameObject.activeInHierarchy);
                Assert.AreEqual(DealerActor.Caption(key), subtitle.text);
            }
            finally
            {
                Object.Destroy(host);
                Shots.Destroy(stage);
            }
        }

        [UnityTest]
        public IEnumerator MayaExplainsTheHigherSweepWithAndWithoutVoice()
        {
            var stage = Shots.Create(1080, 2400, 3);
            var host = new GameObject("Higher sweep");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, TutorialDismissed = true });
            AppRoot.Attach(stage.Root, game);
            try
            {
                game.EnterTable(TableCatalog.ByKey("trio"));
                yield return Shots.Settle(4, .15f);
                foreach (var name in new[] { "Mia", "Jordan", "Sam", "Priya", "Noa" })
                {
                    var key = UnitySoundService.ResultKey(GameVoice.PlayerWinRivalPot, name);
                    var who = name == "Noa" ? "Another player" : name;
                    Assert.AreEqual($"You beat me! {who} took the sweep pot with a higher hand.", DealerActor.Caption(key));
                }

                var ranks = new[] { "10","6", "10","9", "10","8", "10","7", "K" };
                var cards = ranks.Concat(Enumerable.Repeat("2", 20)).Reverse().Select(r => new PlayingCard(r, "♠"));
                game.UseShoe(new Shoe(new System.Random(1), cards));
                game.PlaceBet(100);
                game.DealRound();
                float timeout = Time.realtimeSinceStartup + 12;
                while (game.Round.Phase != RoundPhase.Playing && Time.realtimeSinceStartup < timeout) yield return null;
                Assert.AreEqual(RoundPhase.Playing, game.Round.Phase);
                game.PlayerStand();
                timeout = Time.realtimeSinceStartup + 12;
                while (sound.DealerVoice.clip?.name != "sweepHigherJordan" && Time.realtimeSinceStartup < timeout) yield return null;
                Assert.AreEqual("sweepHigherJordan", sound.DealerVoice.clip?.name);
                yield return Shots.Capture(stage, "maya_higher_sweep", 3, .4f);
                var subtitle = stage.Root.GetComponentsInChildren<TMPro.TextMeshProUGUI>()
                    .Single(t => t.transform.parent.name == "Subtitles");
                Assert.AreEqual(DealerActor.Caption("sweepHigherJordan"), subtitle.text);
                Assert.IsFalse(subtitle.isTextOverflowing);
                var settled = game.State;
                game.NextHand();
                yield return null;
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                game.Force(settled with { VoiceOn = false });
                yield return Shots.Settle(4, .7f);
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                Assert.IsTrue(subtitle.gameObject.activeInHierarchy);
                Assert.AreEqual(DealerActor.Caption("sweepHigherJordan"), subtitle.text);
            }
            finally
            {
                Object.Destroy(host);
                Shots.Destroy(stage);
            }
        }

        [UnityTest]
        public IEnumerator MayaExplainsAndCallsThePot()
        {
            var stage = Shots.Create(1080, 2400, 3);
            var host = new GameObject("Sweep lesson");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, rng: new System.Random(2), boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, TutorialRoundsSeen = 2 });
            AppRoot.Attach(stage.Root, game);
            try
            {
                game.EnterTable(TableCatalog.ByKey("headsup"));
                yield return Shots.Settle(4, .15f);
                Assert.AreNotEqual("sweepIntro", sound.DealerVoice.clip.name);
                game.ExitTable();
                yield return null;
                game.EnterTable(TableCatalog.ByKey("bronze"));
                yield return Shots.Capture(stage, "maya_sweep", 5, .45f);
                Assert.AreEqual("sweepIntro", sound.DealerVoice.clip.name);
                Assert.IsTrue(stage.Root.GetComponentInChildren<MayaStage>().ShowingCaption);
                foreach (var next in new[] { "sweepRule", "sweepTie" })
                {
                    sound.DealerVoice.time = sound.DealerVoice.clip.length - .1f;
                    yield return new WaitForSecondsRealtime(.4f);
                    Assert.AreEqual(next, sound.DealerVoice.clip.name);
                }
                game.SkipTutorial();
                yield return null;
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                sound.PlayVoice(GameVoice.NpcStand);
                Assert.IsNotNull(sound.PlayWords(new[] { "sweep_pot", "two", "hundred", "dollars" }));
                Assert.AreEqual("npc_stand", sound.DealerVoice.clip.name);
                yield return new WaitForSecondsRealtime(1f);
                Assert.AreEqual("Sweep pot two hundred dollars.", DealerActor.Caption(sound.DealerVoice.clip.name));
                Assert.IsTrue(sound.DealerVoice.isPlaying);
                game.ToggleVoice();
                Assert.IsFalse(sound.DealerVoice.isPlaying);
                game.ToggleVoice();
                Assert.AreEqual("You have twenty one.", DealerActor.Caption(sound.DealerVoice.clip.name));
                game.ExitTable();
                Assert.IsFalse(sound.DealerVoice.isPlaying);
            }
            finally
            {
                Object.Destroy(host);
                Shots.Destroy(stage);
            }
        }

        [UnityTest]
        public IEnumerator TheLobbyHostWelcomesThenExplainsEachTableOnce()
        {
            var stage = Shots.Create(1080, 2400, 3);
            var host = new GameObject("Tour");
            if (!Object.FindFirstObjectByType<AudioListener>()) host.AddComponent<AudioListener>();
            var sound = host.AddComponent<UnitySoundService>();
            var game = host.AddComponent<GameController>();
            game.Init(new GameServices { Sound = sound }, boot: false);
            game.Force(new AppState { Screen = AppScreen.Lobby, TutorialDismissed = true });
            AppRoot.Attach(stage.Root, game);
            IEnumerator Hear(string line)
            {
                for (var end = Time.realtimeSinceStartup + 9; Time.realtimeSinceStartup < end && sound.DealerVoice.clip?.name != line;) yield return null;
                Assert.AreEqual(line, sound.DealerVoice.clip?.name);
            }
            try
            {
                yield return Hear("hostTour");
                yield return Hear("tableBronze");
                yield return Shots.Capture(stage, "maya_tour");
                sound.SilenceVoice();
                stage.Root.GetComponentInChildren<RoomCarousel>().Changed(3);
                yield return Hear("tableHighhand");
                sound.SilenceVoice();
                stage.Root.GetComponentInChildren<RoomCarousel>().Changed(1);
                yield return new WaitForSecondsRealtime(1.5f);
                Assert.IsFalse(sound.DealerVoice.isPlaying, "the Bronze Table was explained already");
            }
            finally
            {
                Shots.Destroy(stage);
                Object.Destroy(host);
            }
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
            game.Force(new AppState { Screen = AppScreen.Lobby, DisplayName = "Alex", TutorialDismissed = true,
                Meta = new MetaProgress { Xp = 1000000 } }); // every table open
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
                    var seats = stage.Root.GetComponentsInChildren<RectTransform>()
                        .Where(t => t.parent && t.parent.name == "Seats").ToArray();
                    Assert.AreEqual(stake.Opponents, seats.Length, stake.Key);
                    foreach (var seat in seats)
                    {
                        var fan = (RectTransform)seat.Find("Fan");
                        var ring = (RectTransform)seat.Find("RingHost");
                        if (!fan.gameObject.activeSelf) continue;
                        var centre = fan.InverseTransformPoint(ring.TransformPoint(ring.rect.center));
                        Assert.Less(centre.y, fan.rect.yMin, stake.Key + " " + seat.name);
                        Assert.AreEqual(fan.position.x, ring.position.x, .001f, stake.Key + " " + seat.name);
                    }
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
