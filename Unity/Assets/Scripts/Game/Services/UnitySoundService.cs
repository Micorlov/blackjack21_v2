using System.Collections.Generic;
using UnityEngine;

namespace Blackjack.Game.Services
{
    /// <summary>Maya speaks on one source so her portrait always follows the audible clip.</summary>
    public sealed class UnitySoundService : MonoBehaviour, ISoundService
    {
        private const float MaxVoiceWait = 3f;

        private static readonly Dictionary<GameSfx, string> Tones = new Dictionary<GameSfx, string>
        {
            { GameSfx.Chip, "chip" }, { GameSfx.Deal, "deal" }, { GameSfx.Win, "win" }, { GameSfx.Lose, "lose" },
            { GameSfx.Push, "push" }, { GameSfx.Blackjack, "blackjack" }, { GameSfx.Turn, "turn" },
            { GameSfx.PotCelebration, "pot_celebration" },
        };

        public AudioSource DealerVoice { get; private set; }
        private readonly Queue<AudioClip> _pending = new Queue<AudioClip>();
        private bool _comment;
        private AudioSource _tone;
        private double _voiceFreeAt;
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        private readonly Dictionary<string, float[]> _samples = new Dictionary<string, float[]>();

#if UNITY_ANDROID && !UNITY_EDITOR
        private AndroidJavaObject _names;

        private void OnDestroy()
        {
            if (_names == null) return;
            _names.Call("close");
            _names.Dispose();
        }
#endif

        public void PrepareName(string name)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                if (_names == null)
                {
                    using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                    using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                    _names = new AndroidJavaObject("com.micorlov.blackjack21_v2.extras.TableNames", activity);
                }
                _names.Call("prepare", name);
            }
            catch (AndroidJavaException) { } // Offline speech is optional.
#endif
        }

        private float[] NameSamples(string name)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try { return _names?.Call<float[]>("get", name); }
            catch (AndroidJavaException) { }
#endif
            return null;
        }

        private void Awake()
        {
            DealerVoice = gameObject.AddComponent<AudioSource>();
            DealerVoice.playOnAwake = false;
            _tone = gameObject.AddComponent<AudioSource>();
            _tone.playOnAwake = false;
        }

        private void Update()
        {
            if (DealerVoice.isPlaying) return;
            if (_pending.Count > 0) StartNext();
            else if (DealerVoice.clip) SilenceVoice();
        }

        private void OnDisable()
        {
            if (DealerVoice) SilenceVoice();
        }

        private void StartNext()
        {
            ReleaseJoined(DealerVoice.clip);
            DealerVoice.clip = _pending.Dequeue();
            DealerVoice.Play();
        }

        // Pot amounts vary widely. Only keep assembled PCM while playing or queued.
        private void ReleaseJoined(AudioClip clip)
        {
            if (clip && clip.name.Contains("|")) Destroy(clip);
        }

        private AudioClip Clip(string path)
        {
            if (_clips.TryGetValue(path, out var cached)) return cached;
            var clip = Resources.Load<AudioClip>(path);
            if (!clip && path.StartsWith("Maya/Voice/"))
                clip = Resources.Load<AudioClip>("Maya/ClubVoice/" + path.Substring("Maya/Voice/".Length));
            if (clip == null) Debug.LogWarning("Missing audio clip " + path);
            _clips[path] = clip;
            return clip;
        }

        public void Play(GameSfx sfx)
        {
            var clip = Clip("Sfx/" + Tones[sfx]);
            if (clip == null) return;
            _tone.Stop();
            _tone.clip = clip;
            _tone.Play();
        }

        public double? PlayVoice(GameVoice voice, string potWinner = null, string line = null)
        {
            var key = ResultKey(voice, potWinner, line);
            return key == null ? null : PlayWords(new[] { key });
        }

        public double? PlayWords(IReadOnlyList<string> words)
        {
            if (words.Count == 0) return null;
            var now = Time.realtimeSinceStartupAsDouble;
            bool bust = words.Count == 2 && words[1].StartsWith("tease");
            // A fast hit can overtake the pot or a previous total. Preserve another split bust.
            if (_comment || (bust && DealerVoice.clip && !DealerVoice.clip.name.Contains("|tease")))
                SilenceVoice();
            if (bust)
            {
                // Drop a queued split total that has already been superseded by another bust.
                while (_pending.Count > 0 && IsPlayerTotal(_pending.Peek().name))
                {
                    var stale = _pending.Dequeue();
                    _voiceFreeAt -= stale.length;
                    ReleaseJoined(stale);
                }
            }
            // Two split busts can run longer than the normal queue limit. The dealer
            // reveal waits for its call, so that total will still be current.
            if (_voiceFreeAt - now > MaxVoiceWait && !bust && words[0] != "dealer_has") return null;
            var clip = words.Count == 1 ? Clip("Maya/Voice/" + words[0]) : Join(words);
            if (!clip) return null;
            _pending.Enqueue(clip);
            if (!DealerVoice.isPlaying) StartNext();
            _voiceFreeAt = System.Math.Max(now, _voiceFreeAt) + clip.length;
            return _voiceFreeAt;
        }

        private static bool IsPlayerTotal(string key) =>
            key.StartsWith("you_have|") || ((key.StartsWith("name") || key.StartsWith("@")) && !key.Contains("|tease"));

        public static string ResultKey(GameVoice voice, string potWinner = null, string line = null) => line ?? (voice switch
        {
            GameVoice.PlayerWin => "you",
            GameVoice.PlayerWinRivalPot => BustCalls.FirstNameKey(potWinner) switch
            {
                "nameMia" => "sweepHigherMia",
                "nameJordan" => "sweepHigherJordan",
                "nameSam" => "sweepHigherSam",
                "namePriya" => "sweepHigherPriya",
                _ => "sweepHigher"
            },
            GameVoice.PlayerPot or GameVoice.PlayerBlackjackPot => "sweepWin01",
            GameVoice.PlayerBlackjack => "rareHand",
            GameVoice.PlayerLose => "mayaKind",
            GameVoice.HigherHand => "higherHand",
            GameVoice.Push => "even",
            GameVoice.NpcStand => "npc_stand",
            GameVoice.NpcBust => "npc_bust",
            _ => null
        });

        internal void StopComment()
        {
            if (_comment) SilenceVoice();
        }

        // A comment can be interrupted by the next play. Each sentence has its own caption.
        public bool Comment(params string[] keys)
        {
            if (keys.Length == 0 || (!_comment && (DealerVoice.isPlaying || _pending.Count > 0))) return false;
            SilenceVoice();
            foreach (var key in keys)
            {
                var clip = Clip("Maya/Voice/" + key);
                if (!clip) { SilenceVoice(); return false; }
                _pending.Enqueue(clip);
            }
            _comment = true;
            StartNext();
            return true;
        }

        public void SilenceAll()
        {
            _tone.Stop();
            SilenceVoice();
        }

        public void SilenceVoice()
        {
            DealerVoice.Stop();
            ReleaseJoined(DealerVoice.clip);
            DealerVoice.clip = null;
            while (_pending.Count > 0) ReleaseJoined(_pending.Dequeue());
            _comment = false;
            _voiceFreeAt = 0;
        }

        // Word assets include their own breath space and end on 20 ms animation frames.
        private AudioClip Join(IReadOnlyList<string> words)
        {
            var parts = new List<float[]>();
            AudioClip first = null;
            foreach (var word in words)
            {
                var key = word;
                if (word.StartsWith("@"))
                {
                    var name = NameSamples(word.Substring(1));
                    if (name != null) { parts.Add(name); continue; }
                    // Keep the name in the caption, but never announce a bust for a valid hand.
                    if (!words[1].StartsWith("tease")) continue;
                    key = "npc_bust";
                }
                var clip = Clip("Maya/Voice/" + key);
                if (clip == null) return null;
                first ??= clip;
                if (!_samples.TryGetValue(key, out var data))
                {
                    data = new float[clip.samples * clip.channels];
                    if (!clip.GetData(data, 0)) { Debug.LogWarning("Cannot read audio " + word); return null; }
                    _samples[key] = data;
                }
                parts.Add(data);
            }

            var channels = first.channels;
            var total = 0;
            foreach (var p in parts) total += p.Length;

            var buffer = new float[total];
            var at = 0;
            for (var i = 0; i < parts.Count; i++)
            {
                System.Array.Copy(parts[i], 0, buffer, at, parts[i].Length);
                at += parts[i].Length;
            }

            var joined = AudioClip.Create(string.Join("|", words), total / channels, channels, first.frequency, false);
            joined.SetData(buffer, 0);
            return joined;
        }
    }
}
