using System.Collections.Generic;
using Blackjack.Core;
using Blackjack.Game.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>One front-facing portrait per cached screen. Only the visible screen renders.</summary>
    public sealed class MayaStage : MonoBehaviour
    {
        private static readonly string[] Cities = { "Miami", "Vegas", "Monaco", "Dubai" };
        // A joke after the introduction keeps the three-part Vegas story together.
        private static readonly string[] Conversation = { "mayaHello", "joke", "mayaVegas", "mayaQueen", "mayaHearts", "mayaCompany", "mayaBold" };
        private const float SilentJokeDuration = 5f;
        // The host stands under the top bar, and speaks between the two columns of buttons.
        private const float HostHeadroom = W.PhotoOverhang + TopBar.Height - Theme.Sm, HostSide = 104f, HostCaption = 88f;
        public static int Venue(string stake) => stake switch
        {
            "silver" or "club" or "highhand" or "streak" or "double" => 1,
            "trio" or "gold" or "showdown" or "sprint" => 2,
            "vip" or "diamond" or "penthouse" or "grand" => 3,
            _ => 0
        };

        private GameController _game;
        private UnitySoundService _sound;
        private RawImage _room, _cloth;
        private readonly RawImage[] _guests = new RawImage[2];
        private Neon _neon;
        private Material _light;
        private Material _previews;
        private DealerActor _actor;
        private TextMeshProUGUI _subtitle;
        private RectTransform _caption, _body, _tap;
        private int _venue = -1, _story;
        private float _silentUntil, _reactAt = -1;
        private float _commentAt = -1, _punchlineAt = -1;
        private int _handsUntilJoke, _turnLine, _betweenLine, _lobbyHands = -1;
        private string _lastComment;
        private static readonly string[] Friendly = { "mayaFocus", "mayaBold", "mayaCompany" };
        private static readonly string[] Playful = { "mayaCharm", "mayaCompany", "mayaGrin", "mayaFocus", "mayaBold" };
        private static readonly string[] BetweenHands = { "mayaBold", "quickCall", "mayaCompany", "mayaVegas", "mayaSand", "mayaPostcards" };
        private RoundState _prior;
        private bool _table, _host, _greeted, _potLesson;
        private Image _meet;
        private readonly Queue<string> _silentNext = new Queue<string>();
        private string _silentKey, _displayed;
        private Vector2 _size;

        public static MayaStage Build(RectTransform parent, GameController game, bool table, float header = 0)
        {
            var stage = parent.gameObject.AddComponent<MayaStage>();
            stage.Init(table ? Ui.Node("Room", parent).Fill(0, header) : parent, game, table);
            return stage;
        }

        /// <summary>Maya as the lobby's host: her room fills <paramref name="parent"/>, and she stands clear of the buttons at both sides.</summary>
        public static MayaStage BuildHost(RectTransform parent, GameController game)
        {
            var stage = parent.gameObject.AddComponent<MayaStage>();
            stage._host = true;
            stage.Init(parent, game, false);
            return stage;
        }

        private void Init(RectTransform root, GameController game, bool table)
        {
            _game = game;
            _sound = game.Services.Sound as UnitySoundService;
            _table = table;
            if (table) game.SilentBust += ShowBust;
            _room = W.Raw(root, null, "Panorama");
            _light = new Material(Resources.Load<Shader>("Maya/LivingRoom"));
            _room.material = _light;
            if (table)
            {
                _room.uvRect = new Rect(0, .74f, 1, .26f);
                _cloth = W.Raw(root, null, "Cloth");
                _cloth.material = _light;
                _cloth.uvRect = new Rect(0, 0, 1, .74f);
                var fade = Ui.Node("Fade", root).Fill().gameObject.AddComponent<VenueImage>();
                fade.rectTransform.anchorMax = new Vector2(1, .49f);
                fade.color = Theme.ShellBlack;
                fade.vertical = true;
                fade.raycastTarget = false;
                for (int i = 0; i < 2; i++)
                    _guests[i] = W.Raw(root, Resources.Load<Texture2D>("Maya/Guests"), "Guests");
                _neon = Ui.Node("Skyline", root).gameObject.AddComponent<Neon>();
            }
            else if (_host)
            {
                _room.rectTransform.Fill();
                var shade = Ui.Box(root, Color.white, 0, "Shade");
                shade.sprite = Gfx.PhotoShade();
                shade.type = Image.Type.Simple;
                shade.rectTransform.Fill();
            }
            else
            {
                _room.rectTransform.Fill();
                _room.uvRect = new Rect(.06f, .78f, .88f, .215f);
                var shade = Ui.Node("Shade", root).Fill().gameObject.AddComponent<VenueImage>();
                shade.color = Theme.ShellBlack;
                shade.raycastTarget = false;
                var logo = Ui.Node("Blackjack21", root).Fill();
                logo.anchorMax = new Vector2(.53f, 1);
                Ui.Text(logo, "BLACKJACK", Type.H2.WithTracking(1), Theme.TextPrimary, TextAlignmentOptions.Center, false)
                    .Shrink().rectTransform.PinTop(42, Theme.Xl, Theme.Sm, Theme.Sm);
                Ui.Text(logo, "21", Type.Display, Theme.Gold, TextAlignmentOptions.Center, false)
                    .rectTransform.PinTop(56, 62);
                Ui.Text(logo, "BIG CARDS", Type.Title.WithTracking(1), Theme.TextPrimary, TextAlignmentOptions.Center, false)
                    .Shrink().rectTransform.PinTop(24, 114, Theme.Sm, Theme.Sm);
                var meet = _meet = Ui.Box(logo, Theme.ShellBlack, Theme.RadiusPill, "MeetMaya");
                meet.rectTransform.PinBottom(38, Theme.Lg, Theme.Xl, Theme.Xl);
                Ui.Text(meet.transform, Loc.T("meetMaya"), Type.Body.WithFont(FontKind.Bold), Theme.Gold, TextAlignmentOptions.Center, false)
                    .Shrink().rectTransform.Fill(Theme.Sm, 0, Theme.Sm);
            }
            _body = Ui.Node("Maya", root);
            _tap = Ui.Box(root, Color.clear, 0, "TalkToMaya").rectTransform;
            _tap.GetComponent<Image>().raycastTarget = true;
            _tap.MakePressable(Talk);
            if (table)
            {
                var dots = Ui.Box(_tap, Theme.Panel.WithAlpha(.92f), Theme.RadiusPill, "Talk");
                dots.rectTransform.Pin(Vector2.one, Vector2.one, new Vector2(0, -Theme.Sm), new Vector2(40, 28));
                for (int i = -1; i <= 1; i++)
                    W.Dot(dots.transform, 5, Theme.Gold).rectTransform.PinCentre(new Vector2(i * 9, 0), Vector2.one * 5);
            }
            _caption = Ui.Box(root, Theme.ShellBlack.WithAlpha(.96f), Theme.RadiusMd, "Subtitles").rectTransform;
            _subtitle = Ui.Text(_caption, "", Type.BodySm.WithFont(FontKind.Bold), Theme.TextPrimary,
                TextAlignmentOptions.Center, true);
            _subtitle.rectTransform.Fill(Theme.Sm, 0, Theme.Sm);
            _caption.gameObject.SetActive(false);
            Dress(0);
        }

        // All lobby cards sample the same four-row atlas, including after a list refresh.
        public Material PreviewMaterial
        {
            get
            {
                if (!_previews)
                {
                    _previews = new Material(_light.shader);
                    _previews.EnableKeyword("CITY_PREVIEW");
                }
                return _previews;
            }
        }

        private void Dress(int venue)
        {
            if (_venue == venue) return;
            _venue = venue;
            _room.texture = Resources.Load<Texture2D>("Maya/" + Cities[venue]);
            _light.SetFloat("_Venue", venue);
            if (!_table) return;
            _cloth.texture = _room.texture;
            _neon.city = venue;
            for (int i = 0; i < 2; i++)
            {
                int pair = (venue + i + 1) % 4;
                // Stop at the brass rim so the chairs in the panorama hide the pedestal.
                // The second row is 602 px below the first on the 1254 px atlas.
                _guests[i].uvRect = new Rect(.5f * (pair % 2), .61f - .48f * (pair / 2), .5f, .39f);
            }
            if (_actor) _actor.DressFor(venue);
        }

        // The panorama and felt share a seam under Maya's wrists. A short screen
        // can give space back to the controls without stretching her portrait.
        public void Layout(float width, float height)
        {
            if (width < 1 || height < 1 || _size == new Vector2(width, height)) return;
            _size = new Vector2(width, height);
            float size = _host ? Mathf.Min(height - HostHeadroom, width * .82f) : _table ? height - Theme.Xs : Mathf.Min(height * 1.52f, width * .82f);
            float centre = width * (_table || _host ? .5f : .75f);
            float visible = _table || _host ? 1 : (height - Theme.Xs) / size;
            float right = Mathf.Min(1, .5f + (width - centre) / size);
            _body.At(centre, (_host ? HostHeadroom : Theme.Xs) + size / 2, Vector2.one * .5f);
            _body.sizeDelta = Vector2.one * size;
            if (!_actor)
            {
                _actor = _body.gameObject.AddComponent<DealerActor>();
                _actor.Bind(_sound ? _sound.DealerVoice : null, false, visible, right);
                _actor.DressFor(_venue);
            }
            else _actor.Resize(size, visible, right);
            if (_table)
            {
                _room.rectTransform.PinTop(height);
                _cloth.rectTransform.Fill(0, height - .5f, 0, 0);
                _tap.PinTop(height, 0, width * .24f, width * .20f);
                var sky = _neon.rectTransform;
                sky.At(width / 2, height / 2, Vector2.one * .5f);
                sky.sizeDelta = new Vector2(720, height * 720 / width);
                sky.localScale = Vector3.one * (width / 720);
                float guestWidth = Mathf.Min(height * .35f, width * .27f);
                for (int i = 0; i < 2; i++)
                {
                    var party = _guests[i].rectTransform;
                    party.sizeDelta = new Vector2(guestWidth, guestWidth * .78f);
                    party.At(width * (i == 0 ? .15f : .85f), height * .70f, new Vector2(.5f, 0));
                }
                _caption.PinTop(40, height - Theme.Sm, Theme.Md, Theme.Md);
            }
            else
            {
                _tap.Fill();
                if (_host)
                {
                    // A square of the panorama's 941 x 1672, so the skyline is not stretched.
                    float part = Mathf.Min(1, width / height * .26f * 1672 / 941);
                    _room.uvRect = new Rect((1 - part) / 2, .74f, part, .26f);
                    _caption.PinBottom(HostCaption, Theme.Sm, HostSide, HostSide);
                }
                else _caption.PinBottom(42, Theme.Xs, Theme.Sm, Theme.Sm);
            }
        }

        public void Refresh(RoundState hand)
        {
            Dress(Venue(hand.Stake?.Key));
            // The betting call sits directly on the pool of light beneath the rail.
            var tint = ClubPage.Cloth(_game.State.Club.Felt);
            _cloth.color = hand.Phase == RoundPhase.Betting ? Color.Lerp(Color.black, tint, .52f) : tint;
            var state = _game.State;
            bool phaseChanged = _prior?.Phase != hand.Phase;
            bool playerMoved = hand.Phase == RoundPhase.Playing && _prior != null &&
                (_prior.ActiveHandIndex != hand.ActiveHandIndex || _prior.ActiveHand != hand.ActiveHand);
            if (phaseChanged || playerMoved)
            {
                _commentAt = -1;
                _silentKey = null;
                if (_sound) _sound.StopComment();
                if (hand.Phase == RoundPhase.Playing || hand.Phase == RoundPhase.Insurance)
                    _commentAt = Time.unscaledTime + 2.8f;
                if (hand.Phase == RoundPhase.Settlement)
                    _commentAt = Time.unscaledTime + 1.5f;
            }
            bool potLesson =
                Tutorial.Active(state.TutorialDismissed, state.Screen == AppScreen.Table,
                    state.TutorialRoundsSeen, hand.Phase, stake: hand.Stake)?.BodyKey == "coachPotBody";
            if (potLesson && !_potLesson)
                ExplainPot();
            else if (_potLesson && !potLesson && _sound)
                _sound.SilenceVoice();
            _potLesson = potLesson;
            if (state.Club.Talk != 2 && !potLesson && _prior == null && hand.Phase == RoundPhase.Betting)
            {
                Say(MayaBanter.Greeting(hand, state.Club.Talk, !_greeted));
                _greeted = true;
                _commentAt = Time.unscaledTime + 5.5f;
            }
            if (_prior != null && _prior.Phase == RoundPhase.Betting && hand.DealerHand.Count > 0)
            {
                if (_actor) _actor.DealCards();
            }
            else if (_actor && _prior != null && (_prior.ActingSeat != hand.ActingSeat ||
                _prior.DealerHand.Count != hand.DealerHand.Count || _prior.ActiveHand.Cards.Count != hand.ActiveHand.Cards.Count))
            {
                _actor.WatchCards(hand.ActingSeat.HasValue ? (hand.ActingSeat.Value < 2 ? .8f : -.8f) : 0);
            }
            if (hand.Phase == RoundPhase.Settlement && phaseChanged)
                _reactAt = Time.unscaledTime + (_prior?.HoleRevealed == true ? 0 : .5f);
            if (hand.Phase != RoundPhase.Settlement) _reactAt = -1;
            if (_prior?.Phase == RoundPhase.Settlement && hand.Phase == RoundPhase.Betting)
            {
                if (_handsUntilJoke > 0) _handsUntilJoke--;
                _commentAt = Time.unscaledTime + 1.5f;
            }
            if (!_game.CanChat || (hand.Phase == RoundPhase.Betting && hand.Bet > 0))
                _commentAt = -1;
            _prior = hand;
        }

        // One opportunity per decision or result. Wait through the entire pot/total
        // sequence, including the silent pause between its two announcements.
        internal void CheckForComment(bool overlayOpen)
        {
            if (_commentAt < 0) return;
            if (overlayOpen || !_game.CanChat || _potLesson ||
                (_prior.Phase == RoundPhase.Playing && _game.TurnSecondsLeft <= 5))
            {
                _commentAt = -1;
                return;
            }
            if (_game.CallPending || (_sound && _sound.DealerVoice.clip) ||
                (_silentKey != null && Time.unscaledTime < _silentUntil))
            {
                _commentAt = Mathf.Max(_commentAt, Time.unscaledTime + .55f);
                return;
            }
            if (Time.unscaledTime < _commentAt) return;
            _commentAt = -1;
            switch (_prior.Phase)
            {
                case RoundPhase.Betting:
                    if (_handsUntilJoke == 0) TellJoke();
                    else
                    {
                        var line = _prior.Stats.CurrentStreak == 1 && _lastComment != "beatMe" ? "beatMe" :
                            NextComment(BetweenHands, ref _betweenLine);
                        Say(line);
                    }
                    break;
                case RoundPhase.Insurance:
                case RoundPhase.Playing:
                    Say(TurnLine());
                    break;
                case RoundPhase.Settlement:
                    var followUp = MayaBanter.AfterResult(_prior, _game.State.Club.Talk, Result());
                    if (followUp != null) Say(followUp);
                    break;
            }
        }

        // A lobby visit can prompt one greeting. Switching tabs alone doesn't re-arm it.
        internal void CheckLobby()
        {
            int hands = _game.Round.Stats.HandsPlayed;
            if (hands == 0 || _lobbyHands == hands || !_game.CanChat) return;
            if (_commentAt < 0) _commentAt = Time.unscaledTime + 1.2f;
            if (Time.unscaledTime < _commentAt) return;
            _lobbyHands = hands;
            _commentAt = -1;
            if (_sound && _sound.DealerVoice.clip) return;
            if (_game.State.Club.Talk == 1) Say(hands % 2 == 0 ? "mayaGrin" : "mayaGlad");
            else Say(hands % 2 == 0 ? "welcome" : "return");
        }

        private string TurnLine()
        {
            var cards = _prior.ActiveHand.Cards;
            var lines = _game.State.Club.Talk == 1 ? Playful : Friendly;
            string line = _prior.Hands.Count > 1 ? "mayaSplit" :
                cards.Count > 2 && BlackjackRules.HandValue(cards) >= 20 ? "rareHand" : null;
            return line != null && line != _lastComment ? line : NextComment(lines, ref _turnLine);
        }

        private string NextComment(string[] lines, ref int index)
        {
            var line = lines[index++ % lines.Length];
            return line == _lastComment ? lines[index++ % lines.Length] : line;
        }

        private void TellJoke()
        {
            if (_game.State.Club.Talk == 2) return;
            _handsUntilJoke = 2;
            Say(_game.Jokes.Next());
        }

        public DealerActor Dealer => _actor;
        public bool ShowingCaption => _caption.gameObject.activeSelf;
        private bool Audible => _sound && _game.State.VoiceOn && _game.State.SoundOn;

        private string Result() => _game.ResultLine(_prior);

        private void Talk()
        {
            if (_potLesson) { ExplainPot(); return; }
            if (_game.State.Club.Talk == 2 && _prior?.Phase != RoundPhase.Settlement) return;
            if (_table && (_game.CallPending || _reactAt >= 0)) return;
            _commentAt = -1;
            if (!_table) _lobbyHands = _game.Round.Stats.HandsPlayed;
            if (_game.CheckShoes && _prior?.Phase == RoundPhase.Betting)
            {
                _game.CheckShoes = false;
                Say("mayaHearts");
                return;
            }
            if (!_table)
            {
                var line = Conversation[_story++ % Conversation.Length];
                if (line == "joke") TellJoke();
                else Say(line);
                return;
            }
            if (_prior?.Phase == RoundPhase.Betting)
            {
                TellJoke();
                return;
            }
            if (_prior == null) return;
            switch (_prior.Phase)
            {
                case RoundPhase.Settlement: Say(Result()); break;
                case RoundPhase.Insurance:
                case RoundPhase.Playing: Say(TurnLine()); break;
                default: Say("mayaBold"); break;
            }
        }

        private void ExplainPot()
        {
            // The localized coach card remains visible with speech muted.
            if (Audible) _sound.Comment("sweepIntro", "sweepRule", "sweepTie");
        }

        private void ShowBust(string key)
        {
            if (!isActiveAndEnabled) return;
            _silentKey = key;
            _silentUntil = Time.unscaledTime + 2.4f;
        }

        /// <summary>Several sentences in a row, each with its own caption; nothing when table talk is off.</summary>
        public void Tell(params string[] keys)
        {
            if (_game.State.Club.Talk == 2) return;
            _silentNext.Clear();
            if (Audible && _sound.Comment(keys)) { _silentKey = null; return; }
            Say(keys[0]);
            for (int i = 1; i < keys.Length; i++) _silentNext.Enqueue(keys[i]);
        }

        public bool Speaking => (_sound && _sound.DealerVoice.isPlaying) || Time.unscaledTime < _silentUntil || _silentNext.Count > 0;

        private void Say(string key)
        {
            if (Audible)
            {
                if (!_sound.Comment(key)) return;
                _silentKey = null;
                _silentUntil = 0;
            }
            if (_prior?.Phase != RoundPhase.Settlement) _lastComment = key;
            if (Audible) return;
            _silentKey = key;
            _silentUntil = Time.unscaledTime + (key.StartsWith("joke") ? SilentJokeDuration : 3.5f);
        }

        private void Update()
        {
            if (!_actor) return;
            if (_reactAt >= 0 && Time.unscaledTime >= _reactAt)
            {
                _reactAt = -1;
                var result = Result();
                _actor.Respond(_prior.MessageType, result == "rareHand", _prior.SweepInfo?.HeroTook == true);
                if (!Audible) Say(result);
            }
            if (_silentNext.Count > 0 && Time.unscaledTime >= _silentUntil)
            {
                _silentKey = _silentNext.Dequeue();
                _silentUntil = Time.unscaledTime + 3.5f;
            }
            var voice = _sound ? _sound.DealerVoice : null;
            bool speaking = voice && voice.isPlaying;
            string key = speaking ? voice.clip.name : Time.unscaledTime < _silentUntil ? _silentKey : null;
            if (_displayed != key)
            {
                _displayed = key;
                _caption.gameObject.SetActive(key != null);
                if (_meet) _meet.gameObject.SetActive(key == null);
                _punchlineAt = -1;
                if (key == null) return;
                var caption = DealerActor.Caption(key);
                if (key.StartsWith("joke"))
                {
                    _punchlineAt = speaking ? DealerActor.JokePause(key) : 2.2f;
                    caption = caption.Substring(0, caption.IndexOfAny(new[] { '.', '?' }) + 1);
                }
                _subtitle.text = caption;
            }
            if (_punchlineAt < 0) return;
            float elapsed = speaking ? (float)voice.timeSamples / voice.clip.frequency : Time.unscaledTime - (_silentUntil - SilentJokeDuration);
            if (elapsed < _punchlineAt) return;
            _punchlineAt = -1;
            _subtitle.text = DealerActor.Caption(key);
        }

        private void OnDisable()
        {
            _reactAt = -1;
            _commentAt = -1;
            _prior = null;
            _potLesson = false;
            _silentKey = null;
            _silentNext.Clear();
            if (_sound && _sound.DealerVoice && _sound.DealerVoice.clip) _sound.SilenceVoice();
        }

        private void OnDestroy()
        {
            if (_table && _game) _game.SilentBust -= ShowBust;
            if (_light) Destroy(_light);
            if (_previews) Destroy(_previews);
        }
    }
}
