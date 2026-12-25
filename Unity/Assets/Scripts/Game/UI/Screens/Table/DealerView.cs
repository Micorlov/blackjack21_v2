using Blackjack.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// The dealer's side of the felt: the dealer behind the rail with their cards in front of them and the total under
    /// those, the "Place your bets" call while the table is betting, and the sweep pot.
    /// </summary>
    public sealed class DealerView
    {
        private const float FaceSize = 68f;
        private const float FaceTop = 2f;
        private const float PotChip = 20f;
        private const float PotChipOverlap = -10f;

        /// <summary>The widest the dealer's row may grow between the two seats beside it.</summary>
        private const float RowWidth = 172f;
        private const float RevealWait = 0.5f;

        private static readonly Color[] PotChips = { Theme.ChipRed, Theme.ChipBlack, Theme.ChipGreen };

        private RectTransform _cards, _totalHost, _callHost, _potHost, _face;
        private Dyn _total, _call, _pot;
        private CardFan _fan;
        private RoundState _round;
        private bool _potWaitsForFlip;
        private FlipCard _hole;
        private RectTransform _lead;
        private float _flipStart = -1f;

        public void Build(RectTransform canvas)
        {
            _face = W.Portrait(canvas, Gfx.Dealer, FaceSize).rectTransform;
            _cards = Ui.Node("DealerCards", canvas);
            _cards.sizeDelta = new Vector2(FeltMetrics.CardWidth, FeltMetrics.CardHeight);
            _fan = new CardFan(_cards);
            _totalHost = Ui.HStack(canvas, Theme.Xs, null, TextAnchor.MiddleCenter, false, "DealerTotal");
            _totalHost.FitContent(true, true);
            _total = new Dyn(_totalHost);
            _callHost = Ui.VStack(canvas, Theme.Xxs, null, TextAnchor.UpperCenter, false, "Call");
            _callHost.FitContent(true, true);
            _call = new Dyn(_callHost);
            _potHost = Ui.HStack(canvas, Theme.Sm, null, TextAnchor.MiddleCenter, false, "Pot");
            _potHost.FitContent(true, true);
            _pot = new Dyn(_potHost);
        }

        public void Refresh(AppState s, FeltMetrics m)
        {
            var r = s.Round;
            var count = r.DealerHand.Count;
            _face.At(m.CentreX, FaceTop);

            var top = m.Y(FeltMetrics.DealerTop);
            var step = FeltMetrics.DealerCardStep(count, RowWidth);
            var rowWidth = FeltMetrics.CardWidth + Mathf.Max(0, count - 1) * step;
            _cards.At(m.CentreX, top);
            _cards.sizeDelta = new Vector2(rowWidth, FeltMetrics.CardHeight);
            RefreshCards(r, step);

            var label = DealerLabel(r);
            var bust = TableCalc.DealerBusted(r);
            _total.Update(count == 0 ? "" : $"{label}|{bust}|{Loc.Code}", host =>
            {
                if (count == 0) return;
                Ui.Text(host, Loc.T("seatDealer"), Type.BodySm, Theme.TextMutedOnFelt, TMPro.TextAlignmentOptions.Left, false);
                Ui.Text(host, label, Type.Numeral(22), bust ? Theme.LoseOnFelt : Theme.TextPrimary, TMPro.TextAlignmentOptions.Left, false);
            });
            _totalHost.At(m.CentreX, top + FeltMetrics.CardHeight + Theme.Xxs);

            var callSig = count == 0 && r.Phase == RoundPhase.Betting ? "call" + Loc.Code : "";
            _call.Update(callSig, host => { if (callSig.Length > 0) BuildCall(host); });
            _callHost.At(m.CentreX, m.Y(FeltMetrics.CallTop));

            // The pot sits under the dealer's total, however much the felt is squeezed.
            _potHost.At(m.CentreX, Mathf.Max(m.Y(FeltMetrics.PotTop), top + FeltMetrics.CardHeight + Theme.Xxl + Theme.Xs));
            _round = r;
            RefreshPot(r);
        }

        /// <summary>
        /// The settled pot waits for the hole card to finish turning, so the result is not told before it is shown. "You lead"
        /// steps aside while a ribbon is pinned over the print below the pot, rather than peek out from behind it.
        /// </summary>
        public void Tick(bool ribbonShowing)
        {
            if (_lead != null) _lead.gameObject.SetActive(!ribbonShowing);
            if (_potWaitsForFlip && !Flipping) RefreshPot(_round);
        }

        /// <summary>"6 + ?" while the hole card is down, the total once it is up, "16 · draws" while the dealer must hit.</summary>
        private static string DealerLabel(RoundState r)
        {
            var label = TableCalc.DealerTotalLabel(r);
            if (TableCalc.DealerBusted(r)) return label + " · " + Loc.T("seatBust");
            if (r.Phase == RoundPhase.Dealer && r.HoleRevealed && RoundEngine.DealerShouldHit(r.DealerHand))
                return label + " · " + Loc.T("dealerDraws");
            return label;
        }

        private static void BuildCall(RectTransform host)
        {
            Ui.Text(host, Loc.T("feltPlaceBets"), Type.H2, Theme.TextPrimary, TMPro.TextAlignmentOptions.Center, false);
            Ui.Text(host, Loc.T("feltDealerWaits"), Type.BodySm, Theme.TextMutedOnFelt, TMPro.TextAlignmentOptions.Center, false);
        }

        private void RefreshPot(RoundState r)
        {
            var pot = TableCalc.MidRound(r);
            var settled = r.Phase == RoundPhase.Settlement;
            var show = pot.PotValueLabel.Length > 0 && (!settled || !Flipping);
            _potWaitsForFlip = settled && pot.PotValueLabel.Length > 0 && Flipping;
            var sig = show ? $"{pot.PotLabelText}|{pot.PotValueLabel}|{pot.HeroLeads}|{settled}|{Loc.Code}" : "";
            _pot.Update(sig, host =>
            {
                if (!show) return;
                var col = Ui.VStack(host, 0, null, TextAnchor.UpperCenter, false, "PotColumn");
                col.FitContent(true, true);
                var line = Ui.HStack(col, Theme.Sm, null, TextAnchor.MiddleCenter, false, "PotLine");
                line.FitContent(true, true);
                var chips = Ui.HStack(line, PotChipOverlap, null, TextAnchor.MiddleCenter, false, "Chips");
                foreach (var colour in PotChips) W.ChipDisc(chips, colour, PotChip);
                var ink = settled && r.SweepInfo != null ? Theme.GoldOnFelt : Theme.TextPrimary;
                Ui.Text(line, settled ? pot.PotLabelText : Loc.T("gameSweepPot"), Type.BodySm.WithFont(FontKind.Bold), ink, TMPro.TextAlignmentOptions.Left, false);
                Ui.Text(line, pot.PotValueLabel, Type.Numeral(26), ink, TMPro.TextAlignmentOptions.Left, false);
                if (pot.HeroLeads && !settled)
                {
                    _lead = Ui.Text(col, Loc.T("gameYouLead"), Type.Caption, Theme.GoldOnFelt, TMPro.TextAlignmentOptions.Center, false).rectTransform;
                }
            });
        }

        private bool Flipping => _hole != null && _flipStart >= 0 && Time.unscaledTime - _flipStart < RevealWait;

        private void RefreshCards(RoundState r, float step)
        {
            var hand = r.DealerHand;
            if (hand.Count == 0)
            {
                _fan.Clear();
                _hole = null;
                _flipStart = -1f;
                return;
            }
            const float w = FeltMetrics.CardWidth, h = FeltMetrics.CardHeight;
            if (hand.Count < _fan.Count) { _hole = null; _flipStart = -1f; }
            _fan.Sync(hand, w, h,
                (card, i, n) => card.anchoredPosition = new Vector2(w / 2f + i * step, -h / 2f),
                (parent, i, card) =>
                {
                    if (i != 1) return CardViews.Face(parent, card, w, h);
                    // The hole card turns over in place when the dealer opens it.
                    _hole = FlipCard.Make(parent, card, w, h, r.HoleRevealed);
                    return _hole.Root;
                });
            if (_hole == null) return;
            // Only a card that actually turns over holds the pot back; one built face-up (re-entering a settled
            // table) has nothing to wait for.
            if (_hole.Set(r.HoleRevealed) && r.HoleRevealed) _flipStart = Time.unscaledTime;
            if (!r.HoleRevealed) _flipStart = -1f;
        }
    }
}
