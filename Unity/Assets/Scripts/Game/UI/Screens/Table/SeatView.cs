using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// One opponent round the table: their portrait (a friend's initial) with the cards fanned over its lower half, the
    /// name and what they hold in plain text under those, and the chips they bet beside them. A seat that busts is
    /// cleared like a real table: the cards go, the portrait dims and the line says "bust".
    /// </summary>
    public sealed class SeatView
    {
        private const float FaceSize = 58f;
        private const float CardsTop = 40f;
        private const float RingWidth = 3f;
        private const float GlowSize = 150f;
        private const float StackDiameter = 20f;

        /// <summary>A long hand closes up rather than reaching over the hero's cards.</summary>
        private const float WidestFan = 90f;

        /// <summary>The whole column, cards and both lines of text included.</summary>
        private const float ColumnHeight = CardsTop + FeltMetrics.SeatCardHeight + 34f;

        private static readonly Color ActingGlow = Theme.GoldLight.WithAlpha(0.3f);
        private static readonly Color OutTint = Theme.Hex(0xFF6A6468);

        private int _index;
        private RectTransform _root, _faceHost, _textHost, _fanHost, _betHost;
        private Dyn _face, _text, _bet;
        private CardFan _fan;
        private UnityEngine.UI.RawImage _glow;

        public void Build(RectTransform canvas, int index)
        {
            _index = index;
            _root = Ui.Node("Seat" + index, canvas);
            _root.sizeDelta = new Vector2(WidestFan, ColumnHeight);
            _glow = FeltBits.Glow(_root, GlowSize, ActingGlow);
            _faceHost = Ui.Node("Face", _root);
            _faceHost.sizeDelta = new Vector2(FaceSize, FaceSize);
            _faceHost.At(WidestFan / 2f, 0);
            _face = new Dyn(_faceHost);
            _betHost = Ui.VStack(_root, 0, null, TextAnchor.LowerCenter, false, "Bet");
            _betHost.FitContent(true, true);
            _bet = new Dyn(_betHost);
            _fanHost = Ui.Node("Fan", _root);
            _fan = new CardFan(_fanHost);
            _textHost = Ui.VStack(_root, 0, null, TextAnchor.UpperCenter, false, "Name");
            _textHost.FitContent(true, true);
            _text = new Dyn(_textHost);
        }

        /// <param name="seatCount">How many opponents sit at this room: it decides which places round the table are used.</param>
        public void Refresh(AppState s, FeltMetrics m, Friend friend, int seatCount = TableCatalog.OpponentSeats)
        {
            var r = s.Round;
            _root.gameObject.SetActive(friend != null);
            if (friend == null) return;
            var place = m.SeatSlot(_index, seatCount);
            _root.At(place.X, TopOf(place, m, seatCount));

            var npc = _index < r.NpcSeats.Count ? r.NpcSeats[_index] : null;
            var cards = npc?.Cards ?? System.Array.Empty<PlayingCard>();
            var busted = npc != null && npc.Action == "BUST";
            var acting = r.ActingSeat == _index;
            _glow.gameObject.SetActive(acting);
            _face.Update($"{friend.Id}|{friend.Initial}|{acting}|{busted}", host =>
            {
                var face = W.Face(host, friend, FaceSize);
                face.Fill();
                if (busted) face.GetComponent<UnityEngine.UI.Image>().color = OutTint;
                if (!acting) return;
                var ring = Ui.Box(face, Theme.Gold, 0, "Ring");
                Ui.StyleRing(ring, Theme.Gold, FaceSize * Gfx.PortraitRadius, RingWidth);
                ring.rectTransform.Fill();
            });

            // The fan leans a little toward the dealer (the design's angles are clockwise; Unity turns the other way).
            const float w = FeltMetrics.SeatCardWidth, h = FeltMetrics.SeatCardHeight;
            var showCards = cards.Count > 0 && !busted;
            _fanHost.gameObject.SetActive(showCards);
            var step = w * (1f - FeltMetrics.SeatOverlap);
            if (cards.Count > 1) step = Mathf.Min(step, (WidestFan - w) / (cards.Count - 1));
            var width = w + Mathf.Max(0, cards.Count - 1) * step;
            _fanHost.sizeDelta = new Vector2(width, h);
            _fanHost.At(WidestFan / 2f, CardsTop);
            _fanHost.localRotation = Quaternion.Euler(0, 0, -place.Tilt);
            if (showCards) _fan.Sync(cards, w, h, (card, i, n) => card.anchoredPosition = new Vector2(w / 2f + i * step, -h / 2f));
            else _fan.Clear();

            var line = LineContent(s, npc, friend, busted);
            _text.Update($"{line.total}|{line.note}|{line.delta}|{line.tone}|{friend.FirstName}|{Loc.Code}", host => BuildText(host, friend.FirstName, line));
            _textHost.At(WidestFan / 2f, (showCards ? CardsTop + h : FaceSize) + Theme.Xs);

            // The bet stands on the table's side of the player, above the cards.
            var bet = busted ? 0 : npc?.Bet ?? 0;
            _bet.Update(bet.ToString(), host => { if (bet > 0) FeltBits.ChipStacks(host, FeltBits.StacksFor(bet).Take(1), StackDiameter); });
            var inner = WidestFan / 2f - place.Side * (FaceSize / 2f + Theme.Xs);
            _betHost.At(inner, CardsTop - Theme.Xs, new Vector2(place.Side > 0 ? 1f : 0f, 0f));
        }

        /// <summary>
        /// An upper seat sits high enough that its text ends above the seat below it, however much the felt is squeezed.
        /// Fixed per room, so a seat never moves as its cards arrive.
        /// </summary>
        private float TopOf(SeatPlace place, FeltMetrics m, int seatCount)
        {
            var slot = FeltMetrics.CurveIndex(_index, seatCount);
            if (slot == 1 || slot == 2 || seatCount < TableCatalog.OpponentSeats) return place.Y;
            return Mathf.Max(0f, Mathf.Min(place.Y, m.SeatSlot(slot == 0 ? 1 : 2, seatCount).Y - ColumnHeight - Theme.Xs));
        }

        private enum Tone { Plain, Good, Bad }

        private readonly struct LineText
        {
            public readonly string total, note, delta;
            public readonly Tone tone, deltaTone;

            public LineText(string total, string note, Tone tone, string delta = "", Tone deltaTone = Tone.Plain)
            {
                this.total = total; this.note = note; this.tone = tone; this.delta = delta; this.deltaTone = deltaTone;
            }
        }

        /// <summary>What the seat's second line says: the bet while betting, then the total and the last thing they did, then the result.</summary>
        private static LineText LineContent(AppState s, NpcSeat npc, Friend friend, bool busted)
        {
            var r = s.Round;
            if (npc == null) return new LineText("", "", Tone.Plain);
            if (npc.Cards.Count == 0) return new LineText("$" + TableCatalog.FormatChips(npc.Bet), "", Tone.Plain);

            var total = BlackjackRules.HandValue(npc.Cards).ToString();
            if (r.Phase == RoundPhase.Settlement)
            {
                int? dealer = BlackjackRules.HandValue(r.DealerHand);
                var lost = TablePot.SeatLost(npc, dealer);
                var takes = r.SweepInfo != null && !r.SweepInfo.HeroTook && r.SweepInfo.Winner == friend.FirstName;
                var won = takes ? r.SweepInfo.TotalWin : npc.Bet;
                // Short at the result: the total (red if it bust) and what the seat won or lost.
                if (TablePot.SeatPushed(npc, dealer))
                    return new LineText(total, "", Tone.Plain, "$0", Tone.Plain);
                return new LineText(total, "", busted ? Tone.Bad : Tone.Plain,
                    (lost ? "−$" : "+$") + TableCatalog.FormatChips(lost ? npc.Bet : won), lost ? Tone.Bad : Tone.Good);
            }
            switch (npc.Action)
            {
                case "BUST": return new LineText("", Loc.T("seatBust"), Tone.Bad);
                case "STAND": return new LineText(total, Loc.T("seatStand"), Tone.Good);
                case "HIT": return new LineText(total, Loc.T("seatHits"), Tone.Plain);
            }
            var soft = BlackjackRules.IsSoft(npc.Cards) && BlackjackRules.HandValue(npc.Cards) < 21;
            return new LineText(total, soft ? Loc.T("handSoft") : "", Tone.Plain);
        }

        private static Color ToneColour(Tone tone) => tone switch
        {
            Tone.Good => Theme.WinOnFelt,
            Tone.Bad => Theme.LoseOnFelt,
            _ => Theme.TextPrimary,
        };

        private static void BuildText(RectTransform host, string name, LineText p)
        {
            Ui.Text(host, name, Type.BodySm.WithFont(FontKind.Bold), Theme.TextPrimary, TextAlignmentOptions.Center, false);
            var row = Ui.HStack(host, Theme.Xs, null, TextAnchor.MiddleCenter, false, "Line");
            if (p.total.Length > 0) Ui.Text(row, p.total, Type.Numeral(15), ToneColour(p.tone), TextAlignmentOptions.Left, false);
            if (p.note.Length > 0)
                Ui.Text(row, p.note, Type.Caption.WithFont(FontKind.Text), p.tone == Tone.Bad ? Theme.LoseOnFelt : Theme.TextMutedOnFelt, TextAlignmentOptions.Left, false);
            if (p.delta.Length > 0) Ui.Text(row, p.delta, Type.Numeral(Type.Floor), ToneColour(p.deltaTone), TextAlignmentOptions.Left, false);
        }
    }
}
