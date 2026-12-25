using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// The felt: one 384-wide design canvas (see <see cref="FeltMetrics"/>) scaled to the room it is given, holding the
    /// table art in the room's own cloth, the print, the dealer behind the rail, the opponents round it (four, two or
    /// none, by room) and the hero's own place. Built once; refreshed in place so cards animate alone.
    /// </summary>
    public sealed class FeltView
    {
        // The oval is wider than the screen, so only its far side and shoulders show.
        private const float RailReach = 0.72f;
        private const float RailDepth = 0.8f;
        private const float RailWidth = 18f;
        private const float PrintLineGap = 24f;
        private const float PrintRadius = 357f;
        private const float PrintWidth = 168f;
        private const float PrintHeight = 22f;

        private readonly GameController _g;
        private RectTransform _host, _canvas, _print, _note;
        private RawImage _feltImage;
        private Material _feltMaterial;
        private CanvasGroup _printGroup, _noteGroup;
        private DealerView _dealer;
        private readonly SeatView[] _seats = new SeatView[TableCatalog.OpponentSeats];
        private HeroView _hero;
        private FeltEffects _effects;
        private AppState _state;
        private Vector2 _lastSize;
        private FeltMetrics _metrics;

        public FeltView(GameController g) { _g = g; }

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

            _feltMaterial = Gfx.NewFeltMaterial();
            _feltImage = W.Raw(_canvas, Texture2D.whiteTexture, "Table");
            _feltImage.material = _feltMaterial;
            _feltImage.rectTransform.Fill();

            BuildPrint();

            _dealer = new DealerView();
            _dealer.Build(_canvas);
            var seatsLayer = Ui.Node("Seats", _canvas).Fill();
            _hero = new HeroView();
            _hero.Build(_canvas);
            for (var i = 0; i < _seats.Length; i++)
            {
                _seats[i] = new SeatView();
                _seats[i].Build(seatsLayer, i);
            }
            _effects = new FeltEffects(_canvas);
        }

        /// <summary>The print on the felt, bent along the table's curve.</summary>
        private void BuildPrint()
        {
            _print = Ui.Text(_canvas, Loc.T("feltPaysThreeToTwo"), Type.Title, Theme.TextMutedOnFelt, TextAlignmentOptions.Center, false, 0, "Print").Shrink().rectTransform;
            ArcText.Apply(_print.GetComponent<TMP_Text>(), PrintRadius);
            _printGroup = _print.gameObject.AddComponent<CanvasGroup>();
            _note = Ui.Text(_canvas, Loc.T("feltDealerStands"), Type.BodySm, Theme.TextMutedOnFelt, TextAlignmentOptions.Center, false, 0, "Note").Shrink().rectTransform;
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
            // The print is for the wait between hands: once cards are out it steps aside for the pot and the ribbons.
            var inPlay = _state != null && _state.Round.DealerHand.Count > 0;
            _printGroup.alpha = _noteGroup.alpha = inPlay ? 0f : 1f;
        }

        /// <summary>The felt's material is made per view; a language change rebuilds the view, so it is freed here.</summary>
        public void Dispose()
        {
            if (_feltMaterial != null) Object.Destroy(_feltMaterial);
        }

        private void Relayout()
        {
            if (_state == null) return;
            var size = _host.rect.size;
            if (size.x < 8 || size.y < 8) return;
            _lastSize = size;

            var r = _state.Round;
            var m = FeltMetrics.For(size.x, size.y);
            _metrics = m;

            _canvas.sizeDelta = new Vector2(m.CanvasWidth, m.CanvasHeight);
            _canvas.localScale = Vector3.one * m.Scale;
            _canvas.anchoredPosition = Vector2.zero;
            _feltMaterial.SetVector("_Canvas", new Vector4(m.CanvasWidth, m.CanvasHeight, 0, 0));
            _feltMaterial.SetVector("_Rail", new Vector4(m.Y(FeltMetrics.RailTop), m.CanvasWidth * RailReach, m.CanvasHeight * RailDepth, RailWidth));
            _feltMaterial.SetVector("_Table", new Vector4(m.CentreX, 0, 0, 0));
            var cloth = Theme.ClothOf(r.Stake?.Key);
            _feltMaterial.SetVector("_Lit", cloth.Lit);
            _feltMaterial.SetVector("_Mid", cloth.Mid);
            _feltMaterial.SetVector("_Dark", cloth.Dark);
            _feltMaterial.SetVector("_Base", Theme.ShellBlack);

            _print.At(m.CentreX, m.Y(FeltMetrics.PrintTop));
            _print.sizeDelta = new Vector2(PrintWidth, PrintHeight);
            _note.At(m.CentreX, m.Y(FeltMetrics.PrintTop) + PrintLineGap);
            _note.sizeDelta = new Vector2(PrintWidth, PrintHeight);

            _dealer.Refresh(_state, m);
            var friends = Roster.TableSeats(_state.Friends, r.Stake?.Key);
            var seatCount = System.Math.Min(TableCatalog.OpponentsFor(r.Stake?.Key), _seats.Length);
            for (var i = 0; i < _seats.Length; i++) _seats[i].Refresh(_state, m, i < seatCount && i < friends.Count ? friends[i] : null, seatCount);
            _hero.Refresh(_state, m);
            _effects.Refresh(_state, m);
        }
    }
}
