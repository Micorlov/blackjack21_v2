using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The canvas every screen is drawn on, scaled from a 412x892 phone-sized reference.</summary>
    public sealed class UiRoot : MonoBehaviour
    {
        public const float ReferenceWidth = 412f;
        public const float ReferenceHeight = 892f;

        public Canvas Canvas { get; private set; }

        /// <summary>The area inside the system bars / notch; screens live here.</summary>
        public RectTransform Safe { get; private set; }

        /// <summary>Full-screen layer above everything — toasts, dialogs.</summary>
        public RectTransform Overlay { get; private set; }

        /// <param name="offscreenSize">When rendering to a texture (screenshots) the real screen size is unknown to
        /// Unity, so the scale that <see cref="CanvasScaler"/> would pick is computed here instead.</param>
        /// <param name="density">Offscreen only: the screen density (px per dp) to stand in for, so a test can draw a narrow phone.</param>
        public static UiRoot Create(Camera renderCamera = null, Rect? safeArea = null, Vector2? offscreenSize = null, float density = 0f)
        {
            var go = new GameObject("UiRoot", typeof(RectTransform));
            var root = go.AddComponent<UiRoot>();

            root.Canvas = go.AddComponent<Canvas>();
            if (renderCamera == null)
            {
                root.Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }
            else
            {
                root.Canvas.renderMode = RenderMode.ScreenSpaceCamera;
                root.Canvas.worldCamera = renderCamera;
                root.Canvas.planeDistance = 1f;
            }

            if (offscreenSize.HasValue)
            {
                var fixedScaler = go.AddComponent<CanvasScaler>();
                fixedScaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                fixedScaler.scaleFactor = Mathf.Max(ScaleFor(offscreenSize.Value), density);
            }
            else
            {
                var scaler = go.AddComponent<DensityFloorScaler>();
                scaler.Density = DeviceDensity();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;
            }
            go.AddComponent<GraphicRaycaster>();

            // Every screen sits in the Seat's room: warm light from above, out-of-focus lamps, near-black below.
            var background = W.Raw(go.transform, Gfx.Room(), "Background");
            background.rectTransform.Fill();

            root.Safe = Ui.Node("Safe", go.transform).Fill();
            var fitter = root.Safe.gameObject.AddComponent<SafeAreaFitter>();
            fitter.Override = safeArea;
            fitter.ScreenSizeOverride = offscreenSize;
            fitter.Apply();
            root.Overlay = Ui.Node("Overlay", go.transform).Fill();

            if (Object.FindFirstObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            return root;
        }

        /// <summary>Android's display density (px per dp), or 0 where there is none to honour (the editor, tests).</summary>
        private static float DeviceDensity()
        {
            if (Application.platform != RuntimePlatform.Android) return 0f;
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var resources = activity.Call<AndroidJavaObject>("getResources");
                using var metrics = resources.Call<AndroidJavaObject>("getDisplayMetrics");
                return metrics.Get<float>("density");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Display density unknown: " + e.Message);
                return 0f;
            }
        }

        /// <summary>The scale <see cref="CanvasScaler"/> picks for MatchWidthOrHeight at 0.5 (log-space blend).</summary>
        public static float ScaleFor(Vector2 screen) =>
            Mathf.Pow(2f, Mathf.Lerp(Mathf.Log(screen.x / ReferenceWidth, 2f), Mathf.Log(screen.y / ReferenceHeight, 2f), 0.5f));
    }

    /// <summary>
    /// Scales from the 412x892 reference like the stock scaler, but never below the screen's density: one unit is always at
    /// least one dp. On a narrow phone (360 dp wide, where the reference scale would make a unit 0.89 dp) the whole UI is drawn
    /// a little larger, so the design rules' 48-unit targets and 12-unit text meet Android's 48 dp and 12 sp everywhere.
    /// </summary>
    public sealed class DensityFloorScaler : CanvasScaler
    {
        public float Density;

        protected override void HandleScaleWithScreenSize()
        {
            base.HandleScaleWithScreenSize();
            if (Density > 0f && scaleFactor < Density) SetScaleFactor(Density);
        }
    }

    /// <summary>Insets a node to the screen's safe area (cutouts, gesture bar) and tracks changes.</summary>
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        public Rect? Override;
        public Vector2? ScreenSizeOverride;
        private Rect _applied;
        private Vector2Int _screen;

        private Vector2Int ScreenSize() => ScreenSizeOverride.HasValue
            ? new Vector2Int((int)ScreenSizeOverride.Value.x, (int)ScreenSizeOverride.Value.y)
            : new Vector2Int(Screen.width, Screen.height);

        private void OnEnable() => Apply();

        private void Update()
        {
            if (_applied != CurrentArea() || _screen != ScreenSize()) Apply();
        }

        private Rect CurrentArea() => Override ?? Screen.safeArea;

        public void Apply()
        {
            var rt = (RectTransform)transform;
            var area = CurrentArea();
            _applied = area;
            _screen = ScreenSize();
            if (_screen.x <= 0 || _screen.y <= 0) return;
            rt.anchorMin = new Vector2(area.xMin / _screen.x, area.yMin / _screen.y);
            rt.anchorMax = new Vector2(area.xMax / _screen.x, area.yMax / _screen.y);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
