using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// A row of cards that always rests with one of them in the middle: swipe, or tap a neighbour. The one in the middle is
    /// drawn at full size and is <see cref="Index"/>.
    /// </summary>
    public sealed class RoomCarousel : MonoBehaviour, IBeginDragHandler, IEndDragHandler
    {
        private const float SideScale = 0.88f;
        private const float SettleSpeed = 12f;   // per second, how fast a card eases into the middle
        private const float FlingSpeed = 500f;   // units a second below which a fling hands over to the snap

        public int Index { get; private set; }
        public Action<int> Changed;

        private ScrollRect _scroll;
        private RectTransform _content;
        private readonly List<RectTransform> _cards = new List<RectTransform>();
        private float _cardWidth, _laidOutFor = -1f;
        private bool _dragging, _placed;

        /// <summary>Makes an empty carousel filling <paramref name="host"/>; add cards with <see cref="Add"/>.</summary>
        public static RoomCarousel Make(RectTransform host, float cardWidth, float spacing)
        {
            var root = Ui.Node("Carousel", host).Fill();
            var c = root.gameObject.AddComponent<RoomCarousel>();
            c._cardWidth = cardWidth;
            root.gameObject.AddComponent<FlatImage>().color = Color.clear; // a ScrollRect needs a graphic under the finger
            c._content = Ui.HStack(root, spacing, null, TextAnchor.MiddleLeft, false, "Cards");
            c._content.anchorMin = new Vector2(0, 0);
            c._content.anchorMax = new Vector2(0, 1);
            c._content.pivot = new Vector2(0, 0.5f);
            c._content.sizeDelta = Vector2.zero;
            c._content.FitContent(false, true);
            c._scroll = root.gameObject.AddComponent<ScrollRect>();
            c._scroll.viewport = root;
            c._scroll.content = c._content;
            c._scroll.vertical = false;
            c._scroll.movementType = ScrollRect.MovementType.Unrestricted; // the snap brings the ends back, so no spring of its own
            c._scroll.decelerationRate = 0.05f;
            return c;
        }

        public RectTransform Add(string name)
        {
            var card = Ui.Node(name, _content);
            card.Size(_cardWidth, null);
            card.FlexH();
            _cards.Add(card);
            return card;
        }

        /// <summary>Brings card <paramref name="index"/> to the middle, at once when the row has not been shown yet.</summary>
        public void Select(int index)
        {
            Index = index;
            _scroll.velocity = Vector2.zero;
        }

        public void OnBeginDrag(PointerEventData e) => _dragging = true;
        public void OnEndDrag(PointerEventData e) => _dragging = false;

        private void LateUpdate()
        {
            var width = ((RectTransform)transform).rect.width;
            if (_cards.Count == 0 || width <= 0f) return;
            if (!Mathf.Approximately(width, _laidOutFor))
            {
                // Room at both ends for the first and the last card to reach the middle.
                _laidOutFor = width;
                _placed = false;
                var side = Mathf.Max(0, Mathf.RoundToInt((width - _cardWidth) / 2f));
                var row = _content.GetComponent<HorizontalLayoutGroup>();
                row.padding = new RectOffset(side, side, 0, 0);
                row.childForceExpandHeight = true;
                LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
            }
            var fling = Mathf.Abs(_scroll.velocity.x) > FlingSpeed;
            if (_dragging || fling)
            {
                var near = Nearest(width);
                if (near != Index) { Index = near; Changed?.Invoke(near); }
            }
            else
            {
                _scroll.velocity = Vector2.zero;
                var goal = width / 2f - CentreOf(Index);
                var at = _content.anchoredPosition;
                at.x = _placed ? Mathf.Lerp(at.x, goal, 1f - Mathf.Exp(-SettleSpeed * Time.unscaledDeltaTime)) : goal;
                if (Mathf.Abs(at.x - goal) < 0.3f) at.x = goal;
                _content.anchoredPosition = at;
                _placed = true;
            }
            foreach (var card in _cards)
            {
                var away = Mathf.Abs(_content.anchoredPosition.x + card.anchoredPosition.x + (0.5f - card.pivot.x) * _cardWidth - width / 2f) / _cardWidth;
                card.localScale = Vector3.one * Mathf.Lerp(1f, SideScale, Mathf.Clamp01(away));
            }
        }

        // From the content's left edge, whichever way the row runs.
        private float CentreOf(int i) => _cards[i].anchoredPosition.x + (0.5f - _cards[i].pivot.x) * _cardWidth;

        private int Nearest(float width)
        {
            var best = 0;
            var bestAway = float.MaxValue;
            for (var i = 0; i < _cards.Count; i++)
            {
                var away = Mathf.Abs(_content.anchoredPosition.x + CentreOf(i) - width / 2f);
                if (away < bestAway) { bestAway = away; best = i; }
            }
            return best;
        }
    }
}
