using System;
using System.Collections.Generic;
using Blackjack.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// Hosts the screens: shows the one the state names, keeps the bottom navigation, toasts and overlays,
    /// and routes the Android back button. Screens are built lazily and kept, so tabs switch instantly.
    /// </summary>
    public sealed class AppRoot : MonoBehaviour
    {
        private UiRoot _ui;
        private GameController _g;
        private Overlays _overlays;
        private ToastLayer _toasts;
        private RectTransform _screenHost, _navHost, _topSpace;
        private RawImage _glow;
        private TopBar _top;
        private LayoutElement _bannerSpace;
        private float _bannerPx, _bannerScale;
        private Dyn _nav;
        private readonly Dictionary<AppScreen, ScreenView> _screens = new Dictionary<AppScreen, ScreenView>();
        private AppScreen? _shown;
        private AppState _state;
        private bool _rebuildForLanguage;
        private float _nextNavCheck;
        private GameObject _accept;

        public GameController Controller => _g;
        public UiRoot Ui => _ui;

        /// <summary>Builds the whole UI under <paramref name="ui"/> and wires it to <paramref name="controller"/>.</summary>
        public static AppRoot Attach(UiRoot ui, GameController controller)
        {
            var app = ui.gameObject.AddComponent<AppRoot>();
            app._ui = ui;
            app._g = controller;
            app.Build();
            return app;
        }

        private void Build()
        {
            // One light behind every menu page. It reaches past the safe area, so there is no edge under the status bar.
            _glow = W.Raw(_ui.Safe, Gfx.PageGlow(), "PageGlow");
            _glow.rectTransform.Fill(0, -W.PhotoOverhang, 0, -W.PhotoOverhang);
            var column = Blackjack.Game.UI.Ui.VStack(_ui.Safe, 0, null, TextAnchor.UpperCenter, true, "Shell").Fill();
            _topSpace = Blackjack.Game.UI.Ui.Node("TopSpace", column);
            _topSpace.Size(null, TopBar.Height);
            _screenHost = Blackjack.Game.UI.Ui.Node("Screens", column);
            _screenHost.Flex();
            _navHost = Blackjack.Game.UI.Ui.VStack(column, 0, null, TextAnchor.UpperLeft, true, "Nav");
            _navHost.Ensure<LayoutElement>().flexibleHeight = 0;
            _nav = new Dyn(_navHost);
            // The AdMob banner is a native view drawn over the canvas, so the bottom of the column is left empty under it.
            _bannerSpace = Blackjack.Game.UI.Ui.Node("BannerSpace", column).Ensure<LayoutElement>();
            _bannerSpace.flexibleHeight = 0;

            // Drawn after the screens, so the lobby's photo runs under it to the top of the phone.
            _top = new TopBar(_g, Blackjack.Game.UI.Ui.Node("TopBar", _ui.Safe).PinTop(TopBar.Height));

            _overlays = new Overlays(_ui.Overlay);
            _overlays.Shown += _g.OnOverlay;
            _toasts = new ToastLayer(_ui.Overlay);
            _g.OverlayBack = () => _accept != null || _overlays.CloseTop(); // Back cannot skip the ACCEPT screen
            _g.Changed += OnState;
            _g.LowChipsOffer += OnLowChipsOffer;
            _g.EventFinished += OnEventFinished;
            Loc.Changed += OnLanguageChanged;
            OnState(_g.State);
        }

        /// <summary>Puts the ACCEPT screen over everything; <paramref name="accepted"/> runs once the player has tapped ACCEPT.</summary>
        public void ShowAccept(Action accepted)
        {
            var host = Blackjack.Game.UI.Ui.Node("AcceptHost", _ui.Overlay).Fill();
            host.gameObject.AddComponent<SafeAreaFitter>();
            _accept = host.gameObject;
            _overlays.Covered = true;
            AcceptScreen.Build(host, _g, () => { Destroy(_accept); _accept = null; _overlays.Covered = false; accepted(); });
        }

        public void ShowReportsChoice() => OnboardingScreen.ShowReportsChoice(_overlays, _g);

        /// <summary>Greets a returning player with the daily bonus when it is ready. Called once, at launch.</summary>
        public void OfferDailyBonus()
        {
            if (_state.Screen != AppScreen.Lobby || _state.Round.Stats.HandsPlayed == 0 || _overlays.Any) return;
            if (DailyBonus.IsReady(_state.LastDailyBonusClaimAt, DateTime.Now)) DailyBonusDialog.Show(_g, _overlays);
        }

        private ScreenView Create(AppScreen screen) => screen switch
        {
            AppScreen.Onboarding => new OnboardingScreen(_g, _overlays),
            AppScreen.Lobby => new LobbyScreen(_g, _overlays),
            AppScreen.Table => new TableScreen(_g, _overlays),
            AppScreen.Stats => new StatsScreen(_g, _overlays),
            AppScreen.Friends => new FriendsScreen(_g, _overlays),
            AppScreen.Settings => new SettingsScreen(_g, _overlays),
            AppScreen.Rewards => new RewardsScreen(_g, _overlays),
            AppScreen.Shop => new ShopScreen(_g, _overlays),
            _ => throw new ArgumentOutOfRangeException(nameof(screen)),
        };

        private void OnState(AppState s)
        {
            _state = s;
            CardViews.BackColour = Theme.Hex(CardBacks.ById(s.Meta.CardBack).Argb);
            if (_shown != s.Screen)
            {
                if (_shown.HasValue && _screens.TryGetValue(_shown.Value, out var old)) old.Root.gameObject.SetActive(false);
                _overlays.CloseAll();
                if (!_screens.TryGetValue(s.Screen, out var view))
                {
                    view = Create(s.Screen);
                    view.Build(_screenHost);
                    _screens[s.Screen] = view;
                }
                view.Root.gameObject.SetActive(true);
                _shown = s.Screen;
            }
            _screens[s.Screen].Refresh(s);
            _toasts.Apply(s);
            RefreshNav(s);
        }

        private void RefreshNav(AppState s)
        {
            // Settings is a page of its own with a way back; the table and the first screen have no menus around them.
            var show = s.Screen != AppScreen.Table && s.Screen != AppScreen.Onboarding && s.Screen != AppScreen.Settings;
            _glow.gameObject.SetActive((show && s.Screen != AppScreen.Lobby) || s.Screen == AppScreen.Settings); // the home photo fades to black
            _navHost.gameObject.SetActive(show);
            _topSpace.gameObject.SetActive(show);
            _top.Show(show);
            if (!show) return;
            _top.Refresh(s);
            var missions = _g.MissionsToClaim;
            var video = _g.RewardedOfferAvailable;
            _nav.Update($"nav{s.Screen}|{missions}|{video}|{Loc.Code}", host => BuildNav(host, s.Screen, missions, video));
        }

        private void BuildNav(RectTransform host, AppScreen current, int missions, bool video)
        {
            var bar = Blackjack.Game.UI.Ui.Card(host, Theme.NavSurface, 0, null, 0, Blackjack.Game.UI.Ui.Pad(Theme.Xs, 0), 0, true, "NavBar");
            bar.gameObject.AddComponent<FaceLight>().Top = Theme.TileTop;
            var line = Blackjack.Game.UI.Ui.Box(bar, Theme.GoldDark, 0, "TopLine");
            line.rectTransform.IgnoreLayout();
            line.rectTransform.PinTop(1.5f);
            var row = Blackjack.Game.UI.Ui.HStack(bar, 0, null, TextAnchor.LowerCenter, true);
            NavItem(row, AppScreen.Shop, "shop", Loc.T("sectionStore"), current, _g.GoShop, video ? "!" : null);
            NavItem(row, AppScreen.Rewards, "missions", Loc.T("navRewards"), current, () => _g.GoRewards(), missions > 0 ? missions.ToString() : null);
            NavItem(row, AppScreen.Lobby, "play", Loc.Or("navHome", "Home"), current, _g.GoLobby, null);
            if (_g.OnlineFeatures) NavItem(row, AppScreen.Friends, "friends", Loc.Or("navFriends", "Friends"), current, _g.GoFriends, null);
            NavItem(row, AppScreen.Stats, "stats", Loc.Or("navStats", "Stats"), current, _g.GoStats, null);
        }

        private const float NavHeight = 68f;

        /// <summary>A tab: its picture over its name. The open one stands taller, on a pool of gold light.</summary>
        private static void NavItem(RectTransform row, AppScreen screen, string art, string label, AppScreen current, Action onTap, string badge)
        {
            var active = current == screen;
            var item = Blackjack.Game.UI.Ui.Node("Item_" + screen, row).EqualW();
            item.Size(null, NavHeight);
            item.Ensure<LayoutElement>().preferredWidth = 0;
            if (active)
            {
                var glow = W.Raw(item, Gfx.Glow(), "Lit");
                glow.color = Theme.Gold.WithAlpha(0.55f);
                glow.rectTransform.PinCentre(new Vector2(0, 14), new Vector2(92, 92));
            }
            var size = active ? 50f : 36f;
            var img = W.Art(item, art, size);
            img.rectTransform.Pin(new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 24), new Vector2(size, size));
            if (badge != null) W.Badge(img.rectTransform, badge, 4);
            var text = Blackjack.Game.UI.Ui.Text(item, label, Type.Caption, active ? Theme.Gold : Theme.TextMuted, TMPro.TextAlignmentOptions.Center, false);
            text.rectTransform.PinBottom(16, 6);
            item.MakePressable(onTap);
        }

        // Direction, alignment and every label depend on the language, so a language change rebuilds the whole UI.
        private void OnLanguageChanged() => _rebuildForLanguage = true;

        private void RebuildForLanguage()
        {
            _rebuildForLanguage = false;
            _overlays.CloseAll();
            foreach (var view in _screens.Values) view.Dispose();
            _screens.Clear();
            _shown = null;
            _nav.Invalidate();
            _top.Invalidate();
            for (var i = _navHost.childCount - 1; i >= 0; i--) Destroy(_navHost.GetChild(i).gameObject);
            OnState(_g.State);
        }

        private void Update()
        {
            if (_rebuildForLanguage) RebuildForLanguage();
            if (_shown.HasValue && _screens.TryGetValue(_shown.Value, out var view)) view.Tick();
            _toasts?.Tick();
            // A rewarded video can finish loading while a menu is open: the shop's badge must notice.
            if (_state != null && Time.unscaledTime >= _nextNavCheck) { _nextNavCheck = Time.unscaledTime + 5f; RefreshNav(_state); }
            var bannerPx = _g.Services.Ads.BannerHeightPixels;
            // The canvas scale is still 1 on the first frame, so the room is refitted when the scale settles too, not only
            // when the banner's height changes; otherwise a cold start leaves the banner ~2.8x its height in room.
            if (bannerPx != _bannerPx || !Mathf.Approximately(_ui.Canvas.scaleFactor, _bannerScale)) FitBanner(bannerPx);
            // Android's back button arrives as Escape. At the lobby there is nothing left to close: leave the app.
            if (Input.GetKeyDown(KeyCode.Escape) && !_g.HandleBack()) Application.Quit();
        }

        private void FitBanner(float px)
        {
            _bannerPx = px;
            var scale = _ui.Canvas.scaleFactor;
            _bannerScale = scale;
            _bannerSpace.preferredHeight = px / scale;
            // Sheets, dialogs and toasts are laid out from the very bottom of the screen, so they also clear the gesture bar
            // in case the banner sits above it.
            _ui.Overlay.offsetMin = new Vector2(0, px > 0 ? (px + Screen.safeArea.yMin) / scale : 0);
        }

        private void OnLowChipsOffer() => RewardedOfferSheet.Show(_g, _overlays);

        private void OnEventFinished(EventResult result) => EventResultDialog.Show(_overlays, result);

        private void OnDestroy()
        {
            if (_g != null) { _g.LowChipsOffer -= OnLowChipsOffer; _g.EventFinished -= OnEventFinished; }
            Loc.Changed -= OnLanguageChanged;
            if (_g != null) { _g.Changed -= OnState; _g.OverlayBack = null; }
        }
    }
}
