using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The hands, totals and effects share a scaled canvas below the portrait.</summary>
    public sealed class FeltView
    {
        private const float PrintLineGap = 24f;
        private const float PrintRadius = 357f;
        private const float PrintHeight = 22f;
        // Below this scale the 12-unit text floor makes the texts wider and taller than the gaps between them.
        private const float ReadableScale = .65f;
        public const float ReadableHeight = (FeltMetrics.SqueezedHeight - (FeltMetrics.DesignHeight - FeltMetrics.RailChipsTop)) * ReadableScale;
        /// <summary>Once cards are out the print recedes, so the hands and pills in front of it read cleanly.</summary>
        private const float PrintInPlayAlpha = 0f;

        private RectTransform _host, _canvas, _print, _note;
        private CanvasGroup _printGroup, _noteGroup;
        private DealerView _dealer;
        private readonly SeatView[] _seats = new SeatView[TableCatalog.OpponentSeats];
        private HeroView _hero;
        private FeltEffects _effects;
        private AppState _state;
        private Vector2 _lastSize;
        private FeltMetrics _metrics;


        public FeltMetrics Metrics => _metrics;
        public RectTransform Canvas => _canvas;

        public void Build(RectTransform parent)
        {
            _host = Ui.Node("Felt", parent);
            _host.Flex();
            _host.gameObject.AddComponent<RectMask2D>();

            _canvas = Ui.Node("FeltCanvas", _host);
            _canvas.anchorMin = _canvas.anchorMax = new Vector2(0, 1);
            _canvas.pivot = new Vector2(0, 1);
            // The felt scales from 0.65 to 1.4; its labels never land under the 12-unit floor.
            _canvas.gameObject.AddComponent<FloorScope>();

            BuildPrint();

            _dealer = new DealerView();
            _dealer.Build(_canvas);
            var seatsLayer = Ui.Node("Seats", _canvas).Fill();
            _hero = new HeroView();
            _hero.Build(_canvas);
            // Names and totals sit above every card, the hero's included, as on the design.
            var pillsLayer = Ui.Node("SeatPills", _canvas).Fill();
            for (var i = 0; i < _seats.Length; i++)
            {
                _seats[i] = new SeatView();
                _seats[i].Build(seatsLayer, pillsLayer, i);
            }
            _effects = new FeltEffects(_canvas, _seats);
        }

        /// <summary>The print on the felt, bent along the table's curve.</summary>
        private void BuildPrint()
        {
            _print = Ui.Text(_canvas, Loc.T("feltPaysThreeToTwo"), Type.FeltPrint, Theme.FeltPrint, TextAlignmentOptions.Center, false, 0, "Print").rectTransform;
            ArcText.Apply(_print.GetComponent<TMP_Text>(), PrintRadius);
            _printGroup = _print.gameObject.AddComponent<CanvasGroup>();
            _note = Ui.Text(_canvas, Loc.T("feltDealerStands"), Type.FeltNote, Theme.Ivory, TextAlignmentOptions.Center, false, 0, "Note").rectTransform;
            ArcText.Apply(_note.GetComponent<TMP_Text>(), PrintRadius);
            _noteGroup = _note.gameObject.AddComponent<CanvasGroup>();
        }

        public void Refresh(AppState state)
        {
            _state = state;
            Relayout();
        }

        public void Tick()
        {
            if (_host == null) return;
            if (_host.rect.size != _lastSize) Relayout();
            _dealer.Tick(_effects.RibbonShowing);
            _effects.Tick();
            // A ribbon is pinned over the first line of print; the print steps aside rather than show through. While a
            // hand is out the print is felt decoration, not something to read, and fades back behind the play.
            var inPlay = _state != null && _state.Round.DealerHand.Count > 0;
            // On a small felt the call to bet takes the print's place; the rules are in How to play.
            var crowded = !inPlay && _metrics != null && _metrics.Scale < ReadableScale + .1f;
            var print = _effects.RibbonShowing || crowded ? 0f : inPlay ? PrintInPlayAlpha : 1f;
            _printGroup.alpha = print;
            _noteGroup.alpha = crowded ? 0f : inPlay ? PrintInPlayAlpha : 1f;
            _printGroup.interactable = _noteGroup.interactable = !inPlay;
        }

        private void Relayout()
        {
            if (_state == null) return;
            var size = _host.rect.size;
            if (size.x < 8 || size.y < 8) return;
            _lastSize = size;

            var r = _state.Round;
            // The balance now lives in the header. Reclaim the old bottom rail.
            const float rail = FeltMetrics.DesignHeight - FeltMetrics.RailChipsTop;
            float scale = Mathf.Min(size.x / FeltMetrics.ReferenceWidth, size.y / (FeltMetrics.SqueezedHeight - rail), FeltMetrics.MaxScale);
            var m = FeltMetrics.For(size.x, size.y + scale * rail);
            _metrics = m;

            _canvas.sizeDelta = new Vector2(m.CanvasWidth, m.CanvasHeight);
            _canvas.localScale = Vector3.one * m.Scale;
            _canvas.anchoredPosition = Vector2.zero;
            var printWidth = m.ContentWidth - 2 * Theme.Space48;
            // Open the gap gradually as the panel grows. At .65 scale the minimum
            // font size needs the full gap to keep the rules clear of the seat names.
            var printTop = m.Y(FeltMetrics.PrintTop);
            var compact = Mathf.InverseLerp(.75f, .65f, m.Scale);
            _print.At(m.CentreX, printTop - compact * PrintLineGap);
            _print.sizeDelta = new Vector2(printWidth, PrintHeight);
            _note.At(m.CentreX, printTop + PrintLineGap + compact * Theme.Sm);
            _note.sizeDelta = new Vector2(printWidth, PrintHeight);
            _note.GetComponent<TMP_Text>().text = Loc.T(r.Stake?.HighHand == true ? "feltHighHand" : "feltDealerStands");

            _dealer.Refresh(_state, m);
            var friends = Roster.TableSeats(_state.Friends, r.Stake?.Key);
            var seatCount = System.Math.Min(TableCatalog.OpponentsFor(r.Stake?.Key), _seats.Length);
            for (var i = 0; i < _seats.Length; i++) _seats[i].Refresh(_state, m, i < seatCount && i < friends.Count ? friends[i] : null, seatCount);
            _hero.Refresh(_state, m);
            _effects.Refresh(_state, m);
        }
    }
}
