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
        private RectTransform _screenHost, _navHost;
        private LayoutElement _bannerSpace;
        private float _bannerPx, _bannerScale;
        private Dyn _nav;
        private readonly Dictionary<AppScreen, ScreenView> _screens = new Dictionary<AppScreen, ScreenView>();
        private AppScreen? _shown;
        private AppState _state;
        private bool _rebuildForLanguage;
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
            var column = Blackjack.Game.UI.Ui.VStack(_ui.Safe, 0, null, TextAnchor.UpperCenter, true, "Shell").Fill();
            _screenHost = Blackjack.Game.UI.Ui.Node("Screens", column);
            _screenHost.Flex();
            _navHost = Blackjack.Game.UI.Ui.VStack(column, 0, null, TextAnchor.UpperLeft, true, "Nav");
            _navHost.Ensure<LayoutElement>().flexibleHeight = 0;
            _nav = new Dyn(_navHost);
            // The AdMob banner is a native view drawn over the canvas, so the bottom of the column is left empty under it.
            _bannerSpace = Blackjack.Game.UI.Ui.Node("BannerSpace", column).Ensure<LayoutElement>();
            _bannerSpace.flexibleHeight = 0;

            _overlays = new Overlays(_ui.Overlay);
            _toasts = new ToastLayer(_ui.Overlay);
            _g.OverlayBack = () => _accept != null || _overlays.CloseTop(); // Back cannot skip the ACCEPT screen
            _g.Changed += OnState;
            _g.LowChipsOffer += OnLowChipsOffer;
            _g.TournamentFinished += OnTournamentFinished;
            Loc.Changed += OnLanguageChanged;
            OnState(_g.State);
        }

        /// <summary>Puts the ACCEPT screen over everything; <paramref name="accepted"/> runs once the player has tapped ACCEPT.</summary>
        public void ShowAccept(Action accepted)
        {
            var host = Blackjack.Game.UI.Ui.Node("AcceptHost", _ui.Overlay).Fill();
            host.gameObject.AddComponent<SafeAreaFitter>();
            _accept = host.gameObject;
            AcceptScreen.Build(host, _g, () => { Destroy(_accept); _accept = null; accepted(); });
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
            var show = s.Screen != AppScreen.Table && s.Screen != AppScreen.Onboarding;
            _navHost.gameObject.SetActive(show);
            if (!show) return;
            _nav.Update($"nav{s.Screen}|{Loc.Code}", host => BuildNav(host, s.Screen));
        }

        private void BuildNav(RectTransform host, AppScreen current)
        {
            var bar = Blackjack.Game.UI.Ui.Card(host, Theme.NavSurface, 0, null, 0, Blackjack.Game.UI.Ui.Pad(4, 8, 4, 8), 0, true, "NavBar");
            var line = Blackjack.Game.UI.Ui.Box(bar, Theme.Border, 0, "TopLine");
            line.rectTransform.IgnoreLayout();
            line.rectTransform.PinTop(1);
            var row = Blackjack.Game.UI.Ui.HStack(bar, 0, null, TextAnchor.MiddleCenter, true);
            NavItem(row, AppScreen.Lobby, "home", Loc.Or("navHome", "Home"), current, _g.GoLobby);
            NavItem(row, AppScreen.Rewards, "gift", Loc.T("navRewards"), current, _g.GoRewards);
            NavItem(row, AppScreen.Stats, "bar_chart", Loc.Or("navStats", "Stats"), current, _g.GoStats);
            NavItem(row, AppScreen.Friends, "people", Loc.Or("navFriends", "Friends"), current, _g.GoFriends);
            NavItem(row, AppScreen.Settings, "settings", Loc.Or("navSettings", "Settings"), current, _g.GoSettings);
        }

        private static void NavItem(RectTransform row, AppScreen screen, string icon, string label, AppScreen current, Action onTap)
        {
            var active = current == screen;
            var color = active ? Theme.Gold : Theme.TextFaint;
            var item = Blackjack.Game.UI.Ui.VStack(row, 2, Blackjack.Game.UI.Ui.Pad(0, 4), TextAnchor.MiddleCenter, false, "Item_" + screen);
            item.FlexW();
            var lit = Blackjack.Game.UI.Ui.Box(item, active ? Theme.GoldSoft : Color.clear, Theme.RadiusPill, "Lit");
            lit.rectTransform.Size(52, 30);
            var ic = W.Icon(lit.transform, icon, 24, color);
            ic.rectTransform.IgnoreLayout();
            ic.rectTransform.PinCentre(Vector2.zero, new Vector2(24, 24));
            Blackjack.Game.UI.Ui.Text(item, label, 12, color, FontKind.Bold, TMPro.TextAlignmentOptions.Center, false);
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
            for (var i = _navHost.childCount - 1; i >= 0; i--) Destroy(_navHost.GetChild(i).gameObject);
            OnState(_g.State);
        }

        private void Update()
        {
            if (_rebuildForLanguage) RebuildForLanguage();
            if (_shown.HasValue && _screens.TryGetValue(_shown.Value, out var view)) view.Tick();
            _toasts?.Tick();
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

        private void OnTournamentFinished(int place, int prize) => TournamentResultDialog.Show(_overlays, place, prize);

        private void OnDestroy()
        {
            if (_g != null) { _g.LowChipsOffer -= OnLowChipsOffer; _g.TournamentFinished -= OnTournamentFinished; }
            Loc.Changed -= OnLanguageChanged;
            if (_g != null) { _g.Changed -= OnState; _g.OverlayBack = null; }
        }
    }
}
