using System;
using System.Collections.Generic;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>Playing-card visuals: the white face with its large index, the gold-latticed back, soft shadows.</summary>
    public static class CardViews
    {
        private static void AddShadow(RectTransform host, float w, float h, float scale, float alpha, float inset, float offset)
        {
            var shadow = Ui.Box(host, Color.black.WithAlpha(alpha), 0, "Shadow");
            shadow.sprite = Gfx.SoftShadow();
            shadow.type = Image.Type.Sliced;
            shadow.pixelsPerUnitMultiplier = 3f / Mathf.Max(0.5f, scale);
            // The sprite's own soft margin first, so its half-dark line falls just inside the card's edge and the rest shows round it.
            var pad = 2f * (ShadowMargin - inset) * scale;
            shadow.rectTransform.IgnoreLayout();
            shadow.rectTransform.Pin(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -offset * scale),
                new Vector2(w + pad, h + pad));
        }

        // The clear margin baked round the shadow sprite's shape, in units on a 58-wide card (40 texels at 3 to the unit).
        private const float ShadowMargin = 40f / 3f;

        // A card lies close to the felt: the shadow starts 2 units inside its edge and drops 4% of the width. Wider, it
        // greys the corner index of the card beneath.
        private const float CardShadowInset = 2f;
        private const float CardShadowDrop = 58f * 0.04f;

        /// <summary>Below this width a card is one of the other seats' small ones, whose shadow is kept light.</summary>
        private const float SmallBelow = 60f;

        /// <summary>
        /// A card face with a jumbo index: the rank tall and condensed at the top left with its suit under it, a big suit at
        /// the foot, and a small crown over that for J, Q and K. The returned node is the layout-sized root; its first child
        /// carries the animation.
        /// </summary>
        public static RectTransform Face(Transform parent, PlayingCard card, float width, float height, bool shadow = true)
        {
            var root = Ui.Node("Card", parent);
            root.Size(width, height);
            var anim = Ui.Node("Anim", root).Fill();
            // A small card's shadow falls on the index of the card beneath it; it is kept lighter.
            if (shadow) AddShadow(anim, width, height, width / 58f, width < SmallBelow ? 0.32f : 0.5f, CardShadowInset, CardShadowDrop);

            var face = Ui.Box(anim, Color.white, 0, "Face");
            face.sprite = Gfx.CardFace();
            face.type = Image.Type.Simple;
            face.rectTransform.Fill();

            var ink = card.IsRed ? Theme.CardRed : Theme.CardBlack;
            Art(anim, Sprites.Suit(card.Suit), ink, new Vector2(1, 0), new Vector2(-0.07f, 0.07f) * width, Vector2.one * 0.56f * width, "BigPip");
            if (card.Rank == "J" || card.Rank == "Q" || card.Rank == "K")
                Art(anim, Gfx.Crown(card.Rank), Color.white, new Vector2(1, 0), new Vector2(-0.13f, 0.66f) * width, new Vector2(0.44f, 0.24f) * width, "Crown");
            Art(anim, Sprites.Suit(card.Suit), ink, new Vector2(0, 1), new Vector2(0.09f, -0.62f) * width, Vector2.one * 0.25f * width, "Pip");

            var size = width * 0.58f;
            var rank = Ui.Text(anim, card.Rank, size, ink, FontKind.Display, TextAlignmentOptions.TopLeft, false, card.Rank == "10" ? -4f : 0f, 0, "Rank");
            // A card reads the same in every language: the index stays at the left, where the fan leaves it showing.
            rank.alignment = TextAlignmentOptions.TopLeft;
            rank.rectTransform.IgnoreLayout();
            rank.rectTransform.Pin(new Vector2(0, 1), new Vector2(0, 1), new Vector2(0.09f * width, 0.01f * width), new Vector2(width * 0.7f, size * 1.15f));
            return root;
        }

        private static void Art(RectTransform anim, Sprite sprite, Color colour, Vector2 corner, Vector2 offset, Vector2 size, string name)
        {
            var img = Ui.Box(anim, colour, 0, name);
            img.sprite = sprite;
            img.type = Image.Type.Simple;
            img.preserveAspect = true;
            img.rectTransform.IgnoreLayout();
            img.rectTransform.Pin(corner, corner, offset, size);
        }

        /// <summary>The field colour of the player's chosen card back; set from the state by <see cref="AppRoot"/>.</summary>
        public static Color BackColour = Theme.Hex(0xFFA8202A);

        public static RectTransform Back(Transform parent, float width, float height, bool shadow = true)
        {
            var root = Ui.Node("CardBack", parent);
            root.Size(width, height);
            var anim = Ui.Node("Anim", root).Fill();
            var scale = width / 58f;
            if (shadow) AddShadow(anim, width, height, scale, 0.5f, CardShadowInset, CardShadowDrop);
            var back = Ui.Box(anim, Color.white, 0, "Back");
            back.sprite = Gfx.CardBack(BackColour);
            back.type = Image.Type.Simple;
            back.rectTransform.Fill();
            return root;
        }

        public static Transform AnimOf(RectTransform card) => card.Find("Anim");

        /// <summary>Eases a card in as it is dealt: it drops 12 units, un-tilts 4 degrees, scales .92→1 and fades in.</summary>
        public static void DealIn(RectTransform card)
        {
            var anim = AnimOf(card);
            if (anim == null) return;
            anim.gameObject.AddComponent<DealInAnimation>();
        }
    }

    /// <summary>The deal-in motion — the design's <c>bjDeal</c>, 350ms ease-out.</summary>
    public sealed class DealInAnimation : MonoBehaviour
    {
        private const float Duration = 0.35f;
        private float _start;
        private CanvasGroup _group;
        private RectTransform _rt;

        private void Awake()
        {
            _group = gameObject.AddComponent<CanvasGroup>();
            _rt = (RectTransform)transform;
            _start = Time.unscaledTime;
            Apply(0f);
        }

        private void Update()
        {
            var t = Mathf.Clamp01((Time.unscaledTime - _start) / Duration);
            Apply(1f - Mathf.Pow(1f - t, 3f));
            if (t >= 1f) Destroy(this);
        }

        private void Apply(float t)
        {
            _group.alpha = t;
            _rt.anchoredPosition = new Vector2(0, 12f * (1f - t));
            _rt.localRotation = Quaternion.Euler(0, 0, -4f * (1f - t));
            _rt.localScale = Vector3.one * (0.92f + 0.08f * t);
        }

        private void OnDestroy()
        {
            if (_group != null) { _group.alpha = 1; Destroy(_group); }
            if (_rt != null) { _rt.anchoredPosition = Vector2.zero; _rt.localRotation = Quaternion.identity; _rt.localScale = Vector3.one; }
        }
    }

    /// <summary>The dealer's hole card: face-down until revealed, then it turns over in place (500ms, eased).</summary>
    public sealed class FlipCard : MonoBehaviour
    {
        private const float Duration = 0.5f;
        private RectTransform _back, _face;
        private bool _revealed;
        private float _start = -1f;

        public static FlipCard Make(Transform parent, PlayingCard card, float w, float h, bool revealed)
        {
            var root = Ui.Node("HoleCard", parent);
            root.Size(w, h);
            var back = CardViews.Back(root, w, h);
            back.Fill();
            var face = CardViews.Face(root, card, w, h);
            face.Fill();
            var flip = root.gameObject.AddComponent<FlipCard>();
            flip._back = back; flip._face = face; flip._revealed = revealed;
            flip.Pose(revealed ? 1f : 0f);
            return flip;
        }

        public RectTransform Root => (RectTransform)transform;

        /// <summary>Turns the card face up or down; true when it actually turned.</summary>
        public bool Set(bool revealed, PlayingCard card = default)
        {
            if (revealed == _revealed) return false;
            _revealed = revealed;
            if (revealed) _start = Time.unscaledTime; else { _start = -1f; Pose(0f); }
            return true;
        }

        private void Update()
        {
            if (_start < 0f) return;
            var t = Mathf.Clamp01((Time.unscaledTime - _start) / Duration);
            Pose(t);
            if (t >= 1f) _start = -1f;
        }

        private void Pose(float linear)
        {
            // Emphasised in/out cubic.
            var t = linear < 0.5f ? 4f * linear * linear * linear : 1f - Mathf.Pow(-2f * linear + 2f, 3f) / 2f;
            var faceUp = t >= 0.5f;
            _back.gameObject.SetActive(!faceUp);
            _face.gameObject.SetActive(faceUp);
            // rotateY(t*pi): the visible width follows |cos|, and the face is shown un-mirrored.
            var width = Mathf.Max(0.02f, Mathf.Abs(Mathf.Cos(t * Mathf.PI)));
            (faceUp ? _face : _back).localScale = new Vector3(width, 1f, 1f);
        }
    }

    /// <summary>
    /// A row of cards positioned by absolute offsets under one host. New cards animate in alone; a shorter
    /// hand (a new round) clears and rebuilds, so a card joining the fan never restarts the others.
    /// </summary>
    public sealed class CardFan
    {
        private readonly RectTransform _host;
        private readonly List<RectTransform> _cards = new List<RectTransform>();
        private readonly List<PlayingCard> _shown = new List<PlayingCard>();
        private Vector2 _size;

        public CardFan(RectTransform host) { _host = host; }

        public int Count => _cards.Count;
        public IReadOnlyList<RectTransform> Cards => _cards;

        public void Clear()
        {
            foreach (var c in _cards) if (c != null) UnityEngine.Object.Destroy(c.gameObject);
            _cards.Clear();
            _shown.Clear();
        }

        /// <summary>Makes the fan show <paramref name="cards"/>. <paramref name="place"/> positions card i (anchored top-left, size w x h).</summary>
        public void Sync(IReadOnlyList<PlayingCard> cards, float w, float h, Action<RectTransform, int, int> place,
            Func<Transform, int, PlayingCard, RectTransform> create = null)
        {
            // A shorter hand (a new round) or a new card size (a split) starts the fan again.
            if (cards.Count < _cards.Count || _size != new Vector2(w, h)) Clear();
            _size = new Vector2(w, h);
            for (var i = 0; i < cards.Count; i++)
            {
                if (i < _cards.Count)
                {
                    if (_shown[i].Equals(cards[i])) { place(_cards[i], i, cards.Count); continue; }
                    UnityEngine.Object.Destroy(_cards[i].gameObject);
                    _cards.RemoveAt(i); _shown.RemoveAt(i);
                }
                var card = create != null ? create(_host, i, cards[i]) : CardViews.Face(_host, cards[i], w, h);
                card.IgnoreLayout();
                card.anchorMin = card.anchorMax = new Vector2(0, 1);
                card.pivot = new Vector2(0.5f, 0.5f);
                card.sizeDelta = new Vector2(w, h);
                CardViews.DealIn(card);
                _cards.Insert(i, card);
                _shown.Insert(i, cards[i]);
                place(card, i, cards.Count);
            }
            // Re-place everything: the row's overall width depends on the count.
            for (var i = 0; i < _cards.Count; i++) place(_cards[i], i, cards.Count);
        }
    }
}
