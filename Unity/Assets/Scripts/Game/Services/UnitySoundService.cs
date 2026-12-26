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

        public double? PlayVoice(GameVoice voice)
        {
            var key = ResultKey(voice);
            return key == null ? null : PlayWords(new[] { key });
        }

        public double? PlayWords(IReadOnlyList<string> words)
        {
            if (words.Count == 0) return null;
            var now = Time.realtimeSinceStartupAsDouble;
            if (_comment) SilenceVoice();
            // A stale call would describe a previous play.
            if (_voiceFreeAt - now > MaxVoiceWait) return null;
            var clip = words.Count == 1 ? Clip("Maya/Voice/" + words[0]) : Join(words);
            if (!clip) return null;
            _pending.Enqueue(clip);
            if (!DealerVoice.isPlaying) StartNext();
            _voiceFreeAt = System.Math.Max(now, _voiceFreeAt) + clip.length;
            return _voiceFreeAt;
        }

        public static string ResultKey(GameVoice voice) => voice switch
        {
            GameVoice.PlayerWin => "you",
            GameVoice.PlayerPot => "win3",
            GameVoice.PlayerBlackjack or GameVoice.PlayerBlackjackPot => "rareHand",
            GameVoice.PlayerLose => "mayaKind",
            GameVoice.Push => "even",
            GameVoice.NpcStand => "npc_stand",
            GameVoice.NpcBust => "npc_bust",
            _ => null
        };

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
                var clip = Clip("Maya/Voice/" + word);
                if (clip == null) return null;
                first ??= clip;
                if (!_samples.TryGetValue(word, out var data))
                {
                    data = new float[clip.samples * clip.channels];
                    if (!clip.GetData(data, 0)) { Debug.LogWarning("Cannot read audio " + word); return null; }
                    _samples[word] = data;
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
