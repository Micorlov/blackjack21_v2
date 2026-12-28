using Blackjack.Core;
using Blackjack.Game.Services;
using Blackjack.Game.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Blackjack.Game
{
    /// <summary>
    /// Builds the whole game at startup — services, the controller and the UI — so the "Main" scene can be empty.
    /// Only runs for the Main scene, so tests that build their own stages are left alone.
    /// </summary>
    public static class GameBootstrap
    {
        public const string MainScene = "Main";
        private const int TargetFrameRate = 60;

        public static GameController Controller { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnLoad()
        {
            if (SceneManager.GetActiveScene().name != MainScene) return;
            Launch();
        }

        public static GameController Launch()
        {
            Application.targetFrameRate = TargetFrameRate;
            Screen.sleepTimeout = SleepTimeout.SystemSetting;

            // A canvas in overlay mode needs no camera, but Unity warns when nothing renders; this also paints the bars.
            if (Camera.main == null)
            {
                var camera = new GameObject("Camera", typeof(Camera)).GetComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Theme.ShellBlack;
                camera.cullingMask = 0;
                camera.tag = "MainCamera";
            }

            // Unity mixes nothing without an AudioListener, and a camera made in code does not get one — the
            // empty Main scene has none either, so every tone and call-out played into silence.
            if (Object.FindFirstObjectByType<AudioListener>() == null)
            {
                var anchor = Camera.main != null ? Camera.main.gameObject : new GameObject("Audio Listener");
                anchor.AddComponent<AudioListener>();
            }

            var host = new GameObject("Game");
            Object.DontDestroyOnLoad(host);
            var controller = host.AddComponent<GameController>();
            var sound = host.AddComponent<UnitySoundService>();

            var services = new GameServices
            {
                Sound = sound,
                Haptics = new AndroidHaptics(),
                Store = new PlayerPrefsSaveStore(),
                Notifier = new UnityNotifier(),
                Platform = new UnityPlatform(),
                Social = ServiceFactories.Social(),
                Analytics = ServiceFactories.Analytics(),
                Review = ServiceFactories.Review(),
                Ads = ServiceFactories.Ads(),
            };
            controller.Init(services);
            Loc.Use(controller.State.LanguageOverride);
            Fonts.EnsureScript(Loc.Code);

            var app = AppRoot.Attach(UiRoot.Create(), controller);
            // Ads.Init starts Google's consent form where it is required (EEA, UK, Switzerland), so it waits for acceptance:
            // on a fresh install the welcome screen's choice is it; a player already past that screen gets ACCEPT.
            void AfterTerms()
            {
                // Returning players skip onboarding. Ask once without changing their account or opening a table.
                if (controller.OnlineFeatures && controller.State.Screen == AppScreen.Lobby && !controller.State.AnalyticsChoiceMade)
                    app.ShowReportsChoice();
                services.Ads.Init();
            }
            if (!AcceptScreen.Required) AfterTerms();
            else if (controller.State.Screen == AppScreen.Onboarding) AcceptScreen.AcceptOnEntry(services.Ads.Init);
            else app.ShowAccept(AfterTerms);

            // Invite links: handle the one that launched the app, and any that arrive while it runs.
            Application.deepLinkActivated += controller.HandleIncomingLink;
            if (!string.IsNullOrEmpty(Application.absoluteURL)) controller.HandleIncomingLink(Application.absoluteURL);

            if (!AcceptScreen.Required) app.OfferDailyBonus();

            Controller = controller;
            return controller;
        }
    }
}
