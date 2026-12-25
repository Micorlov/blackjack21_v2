using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The app's reusable controls — ports of the Flutter <c>widgets/buttons.dart</c> family and friends.</summary>
    public static partial class W
    {
        // ---- icons ------------------------------------------------------------------------------------

        public static Image Icon(Transform parent, string name, float size, Color color)
        {
            var rt = Ui.Node("Icon_" + name, parent);
            var img = rt.gameObject.AddComponent<FlatImage>();
            img.sprite = Icons.Get(name);
            img.color = color;
            img.raycastTarget = false;
            img.preserveAspect = true;
            rt.Size(size, size);
            return img;
        }

        public static Image Dot(Transform parent, float size, Color color)
        {
            var img = Ui.Box(parent, color, 0, "Dot");
            img.sprite = Sprites.Circle;
            img.type = Image.Type.Simple;
            img.rectTransform.Size(size, size);
            return img;
        }

        // ---- text ---------------------------------------------------------------------------------------

        public static RectTransform SectionLabel(Transform parent, string text)
        {
            var box = Ui.VStack(parent, 0, Ui.Pad(2, 4, 2, 10));
            Ui.Text(box, text, Type.Title, Theme.TextPrimary);
            return box;
        }

        public static RectTransform ScreenTitle(Transform parent, string text)
        {
            var box = Ui.VStack(parent, 0, Ui.Pad(0, 0, 0, 16));
            Ui.Text(box, text, Type.H1, Theme.TextPrimary);
            return box;
        }

        // ---- buttons ------------------------------------------------------------------------------------

        private static RectTransform ButtonShell(Transform parent, Color fill, Color? border, float radius, float vPad, float hPad,
            Action onClick, bool enabled, string name, out RectTransform content)
        {
            RectTransform shell;
            if (border.HasValue)
            {
                content = Ui.Card(parent, fill, radius, border, 1.5f, Ui.Pad(hPad, vPad), 0, true, name);
                shell = content;
                // The pressable lives on the outer border node so the whole control is the hit area.
                shell = (RectTransform)content.parent;
                // The outline is what tells the control apart from its background, so it must reach 3:1.
                shell.Ensure<ControlBorder>();
                // The fill reaches the outline all round when the button is taller than its label asks for.
                content.MinSize(null, Theme.MinTarget - 3f);
            }
            else
            {
                content = Ui.Card(parent, fill, radius, null, 0, Ui.Pad(hPad, vPad), 0, true, name);
                shell = content;
            }
            var group = content.GetComponent<VerticalLayoutGroup>();
            group.childAlignment = TextAnchor.MiddleCenter;
            shell.MinSize(null, Theme.MinTarget);
            var p = shell.MakePressable(onClick);
            p.Interactable = enabled;
            shell.GetComponentInChildren<Image>().raycastTarget = true;
            return shell;
        }

        /// <summary>The next step: one per screen wherever the screen has one.</summary>
        public static RectTransform GoldButton(Transform parent, string label, Action onClick, float vPad = 16,
            float hPad = 0, float fontSize = 17, bool enabled = true)
            => FilledButton(parent, label, onClick, Theme.GoldTop, Theme.GoldBottom, Theme.GoldInk, vPad, hPad, fontSize, enabled, "GoldButton");

        /// <summary>The white button: an action worth taking that is not the screen's next step.</summary>
        public static RectTransform LightButton(Transform parent, string label, Action onClick, float vPad = 12,
            float hPad = 18, float fontSize = 15, bool enabled = true)
            => FilledButton(parent, label, onClick, Theme.LightTop, Theme.LightBottom, Theme.GoldInk, vPad, hPad, fontSize, enabled, "LightButton");

        private static RectTransform FilledButton(Transform parent, string label, Action onClick, Color top, Color foot, Color ink,
            float vPad, float hPad, float fontSize, bool enabled, string name)
        {
            var shell = ButtonShell(parent, foot, null, Theme.RadiusLg, vPad, hPad, onClick, enabled, name, out var content);
            content.gameObject.AddComponent<FaceLight>().Top = top;
            Ui.Text(content, label, fontSize, ink, FontKind.Bold, TextAlignmentOptions.Center, false);
            return shell;
        }

        /// <summary>The dark wood button: everything that is neither the next step nor worth a white one.</summary>
        public static RectTransform WoodButton(Transform parent, string label, Action onClick, float vPad = 15,
            float fontSize = 16, Color? color = null, bool enabled = true)
            => FilledButton(parent, label, onClick, Theme.DarkButtonTop, Theme.DarkButton, color ?? Theme.TextPrimary, vPad, 0, fontSize, enabled, "WoodButton");

        public static RectTransform TextLink(Transform parent, string label, Action onClick, Color? color = null,
            float fontSize = 15, bool enabled = true)
        {
            var box = Ui.VStack(parent, 0, Ui.Pad(Theme.Sm, 14), TextAnchor.MiddleCenter, false, "TextLink");
            box.MinSize(null, Theme.MinTarget);
            Ui.Text(box, label, fontSize, color ?? Theme.Gold, FontKind.Bold, TextAlignmentOptions.Center, false);
            var p = box.MakePressable(onClick);
            p.Interactable = enabled;
            return box;
        }

        /// <summary>A round-cornered dark square with an icon; <paramref name="bare"/> leaves only the icon.</summary>
        public static RectTransform IconButton(Transform parent, string icon, Action onClick, float iconSize = 24, bool bare = false)
        {
            var box = Ui.Box(parent, bare ? Color.clear : Theme.DarkButton, Theme.RadiusLg, "IconButton");
            box.rectTransform.Size(Theme.MinTarget, Theme.MinTarget);
            var ic = Icon(box.transform, icon, iconSize, Theme.TextPrimary);
            ic.rectTransform.PinCentre(Vector2.zero, new Vector2(iconSize, iconSize));
            ic.rectTransform.IgnoreLayout();
            box.rectTransform.MakePressable(onClick);
            return box.rectTransform;
        }

        // ---- chips --------------------------------------------------------------------------------------

        public static RectTransform ChipDisc(Transform parent, Color color, float size, string label = null)
        {
            var rt = Ui.Node("ChipDisc", parent);
            var shadow = Ui.Box(rt, Color.black.WithAlpha(0.45f), 0, "Shadow");
            shadow.sprite = Sprites.Circle;
            shadow.type = Image.Type.Simple;
            shadow.rectTransform.PinCentre(new Vector2(0, -size * 0.06f), new Vector2(size, size));
            var img = Ui.Box(rt, Color.white, 0, "Chip");
            img.sprite = Gfx.Chip(color);
            img.type = Image.Type.Simple;
            img.rectTransform.Fill();
            rt.Size(size, size);
            if (label != null)
            {
                var t = Ui.Text(rt, label, Mathf.Max(Type.Floor, size * 0.32f), Theme.InkOn(color), FontKind.Display, TextAlignmentOptions.Center, false);
                t.rectTransform.Fill();
            }
            return rt;
        }

        public static RectTransform ChipButton(Transform parent, int amount, Color color, bool disabled, Action onClick, float size = 64)
        {
            // The figure alone, as on a real chip: "$25" spills onto the white ring and loses its contrast.
            var disc = ChipDisc(parent, color, Mathf.Max(size, Theme.MinTarget), amount.ToString());
            var p = disc.MakePressable(onClick);
            p.Interactable = !disabled;
            if (disabled) disc.Ensure<CanvasGroup>().alpha = 0.4f;
            disc.GetComponentInChildren<Image>().raycastTarget = true;
            return disc;
        }

        // ---- avatar -------------------------------------------------------------------------------------

        public static RectTransform Avatar(Transform parent, string initial, Color color, float size)
        {
            var rt = Ui.Node("Avatar", parent);
            rt.Size(size, size);
            var disc = Ui.Box(rt, color, 0, "Disc");
            disc.sprite = Sprites.Circle; disc.type = Image.Type.Simple; disc.rectTransform.Fill();
            var t = Ui.Text(rt, initial, Mathf.Max(Type.Floor, size * 0.42f), Theme.InkOn(color), FontKind.Bold,
                TextAlignmentOptions.Center, false);
            t.rectTransform.Fill();
            return rt;
        }

        /// <summary>
        /// A portrait from Resources/Portraits as a rounded tile, or a disc. Only practice bots, the dealer and the coach
        /// have one (they are AI-made, and the lobby says so); a real friend is always drawn as an <see cref="Avatar"/>.
        /// </summary>
        public static Image Portrait(Transform parent, string who, float size, bool round = false)
        {
            var img = Ui.Box(parent, Color.white, 0, "Portrait_" + who);
            img.sprite = Gfx.Portrait(who, round);
            img.type = Image.Type.Simple;
            img.rectTransform.Size(size, size);
            return img;
        }

        /// <summary>How far the photo reaches above its parent, to run under the status bar to the edge of the screen.</summary>
        // shortcut: a fixed reach, taller than today's status bars and notches; read the safe area if one is ever taller.
        public const float PhotoOverhang = 72f;

        /// <summary>
        /// The coach's photo filling the top of a screen, darkened toward its head and foot so text reads over it. Fills
        /// <paramref name="parent"/>; what stands on it is laid out over it by the caller.
        /// </summary>
        public static void HeroPhoto(RectTransform parent)
        {
            var frame = Ui.Node("Photo", parent).Fill();
            frame.offsetMax = new Vector2(0, PhotoOverhang);
            frame.IgnoreLayout();
            frame.gameObject.AddComponent<RectMask2D>();
            var photo = Raw(frame, Resources.Load<Texture2D>("Portraits/" + Gfx.Coach), "Image");
            var fit = photo.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio = 1f;
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            var shade = Ui.Box(frame, Color.white, 0, "Shade");
            shade.sprite = Gfx.PhotoShade();
            shade.type = Image.Type.Simple;
            shade.rectTransform.Fill();
        }

        /// <summary>A player's face: the portrait of a practice bot, the initial of a real friend.</summary>
        public static RectTransform Face(Transform parent, Core.Friend friend, float size, bool round = false)
        {
            if (Gfx.PortraitOf(friend.Id) is { } who) return Portrait(parent, who, size, round).rectTransform;
            return round ? Avatar(parent, friend.Initial, Theme.DarkButtonTop, size) : InitialTile(parent, friend.Initial, size);
        }

        private static RectTransform InitialTile(Transform parent, string initial, float size)
        {
            var tile = Ui.Box(parent, Theme.DarkButtonTop, size * Gfx.PortraitRadius, "InitialTile");
            tile.rectTransform.Size(size, size);
            Ui.Text(tile.transform, initial, size * 0.5f, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.Center, false).rectTransform.Fill();
            return tile.rectTransform;
        }

        // ---- panels -------------------------------------------------------------------------------------

        public static RectTransform Panel(Transform parent, RectOffset padding = null, float spacing = 0,
            Color? border = null, Color? background = null, float radius = Theme.RadiusXxl)
            => Ui.Card(parent, background ?? Theme.Panel, radius, border ?? Theme.Border, 1, padding ?? Ui.Pad(16), spacing);

        public static RectTransform Divider(Transform parent, Color? color = null, float height = 1)
        {
            var img = Ui.Box(parent, color ?? Theme.Border, 0, "Divider");
            img.rectTransform.Size(null, height);
            return img.rectTransform;
        }

        /// <summary>The short bar at the top of a sheet.</summary>
        public static void Grip(Transform sheet)
        {
            // In a row of its own: the sheet's stack stretches its children to the full width.
            var row = Ui.HStack(sheet, 0, null, TextAnchor.MiddleCenter, false, "GripRow");
            Ui.Box(row, Theme.BorderStrong, 2, "Grip").rectTransform.Size(40, 4);
        }

        // ---- switch -------------------------------------------------------------------------------------

        /// <summary>An on/off switch. Returns the root; call <see cref="SetSwitch"/> to move it.</summary>
        /// <param name="onToggle">Null draws the switch only: the row it sits in is the 48-unit target.</param>
        public static RectTransform Switch(Transform parent, bool on, Action onToggle, bool enabled = true)
        {
            var track = Ui.Box(parent, on ? Theme.Gold : Theme.Border, 0, "Switch");
            track.sprite = Sprites.Circle; track.type = Image.Type.Simple;
            track.rectTransform.Size(52, 30);
            Ui.Style(track, on ? Theme.Gold : Theme.BorderStrong, 15);
            var knob = Ui.Box(track.transform, on ? Theme.GoldInk : Theme.TextPrimary, 0, "Knob");
            knob.sprite = Sprites.Circle; knob.type = Image.Type.Simple;
            knob.rectTransform.Pin(new Vector2(on ? 1 : 0, 0.5f), new Vector2(on ? 1 : 0, 0.5f),
                new Vector2(on ? -4 : 4, 0), new Vector2(22, 22));
            if (onToggle == null) return track.rectTransform;
            var p = track.rectTransform.MakePressable(onToggle);
            p.Interactable = enabled;
            track.raycastTarget = true;
            return track.rectTransform;
        }

        // ---- scroll -------------------------------------------------------------------------------------

        /// <summary>A vertical scroll view; children go in the returned content stack.</summary>
        public static RectTransform Scroll(Transform parent, RectOffset padding, float spacing,
            bool stretch, bool reverse, out ScrollRect scroll)
        {
            var root = Ui.Node("Scroll", parent);
            var view = Ui.Node("Viewport", root).Fill();
            view.gameObject.AddComponent<RectMask2D>();
            var content = Ui.VStack(view, spacing, padding, TextAnchor.UpperLeft, stretch, "Content");
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = content.offsetMax = Vector2.zero;
            content.FitContent();
            scroll = root.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = view;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.elasticity = 0.08f;
            scroll.scrollSensitivity = 30f;
            scroll.inertia = true;
            scroll.decelerationRate = 0.12f;
            if (reverse)
            {
                // Anchored to the bottom, so growth pushes upward and the newest content stays in reach.
                content.anchorMin = new Vector2(0, 0);
                content.anchorMax = new Vector2(1, 0);
                content.pivot = new Vector2(0.5f, 0);
                content.offsetMin = content.offsetMax = Vector2.zero;
            }
            // A ScrollRect needs a graphic under the finger to receive drags.
            var hit = root.gameObject.AddComponent<FlatImage>();
            hit.color = Color.clear;
            return root;
        }

        public static RectTransform Scroll(Transform parent, RectOffset padding = null, float spacing = 0, bool stretch = true)
            => Scroll(parent, padding, spacing, stretch, false, out _);

        public static ScrollRect ScrollOf(RectTransform content) => content.GetComponentInParent<ScrollRect>();

        // ---- input --------------------------------------------------------------------------------------

        public static TMP_InputField Input(Transform parent, string placeholder, string initial, float fontSize,
            Action<string> onChanged, int characterLimit = 0, TMP_InputField.CharacterValidation validation = TMP_InputField.CharacterValidation.None)
        {
            var box = Ui.Card(parent, Theme.ShellBlack, Theme.RadiusLg, Theme.BorderStrong, 1.5f, Ui.Pad(14, 12), 0, true, "Input");
            var area = Ui.Node("TextArea", box).Fill();
            var areaLayout = area.Ensure<LayoutElement>();
            areaLayout.minHeight = fontSize * 1.6f;
            areaLayout.flexibleWidth = 1;   // fills the field even when the field sits in a content-sized row
            area.gameObject.AddComponent<RectMask2D>();
            var hint = Ui.Text(area, placeholder, fontSize, Theme.TextFaint, FontKind.Text, TextAlignmentOptions.Left, false);
            hint.rectTransform.Fill();
            var text = Ui.Text(area, initial ?? "", fontSize, Theme.TextPrimary, FontKind.Text, TextAlignmentOptions.Left, false);
            text.rectTransform.Fill();
            var field = box.parent.gameObject.AddComponent<TMP_InputField>();
            field.textViewport = area;
            field.textComponent = text;
            field.placeholder = hint;
            field.characterLimit = characterLimit;
            field.characterValidation = validation;
            field.text = initial ?? "";
            field.onValueChanged.AddListener(v => onChanged?.Invoke(v));
            box.GetComponent<Image>().raycastTarget = true;
            ((RectTransform)box.parent).GetComponent<Image>().raycastTarget = true;
            return field;
        }

        // ---- misc ---------------------------------------------------------------------------------------

        public static RawImage Raw(Transform parent, Texture texture, string name = "Raw")
        {
            var rt = Ui.Node(name, parent);
            var raw = rt.gameObject.AddComponent<RawImage>();
            raw.texture = texture;
            raw.raycastTarget = false;
            return raw;
        }
    }

    /// <summary>
    /// Marks an outline that is a control's only visible boundary, so <c>RulesAudit</c> holds it to the WCAG
    /// non-text contrast ratio (3:1) against what lies behind it. Disabled controls are exempt.
    /// </summary>
    public sealed class ControlBorder : MonoBehaviour { }

    /// <summary>A number that rolls to its new value instead of snapping — the balance, the round result.</summary>
    public sealed class CountUpText : MonoBehaviour
    {
        private const float Duration = 0.6f;
        private const float HapticGap = 0.125f;

        public TMP_Text Text;
        public string Prefix = "";
        public string Suffix = "";
        public bool Signed;
        public Action OnTick;

        private int _from, _to, _shown;
        private float _start = -1f;
        private float _lastTick;
        private bool _initialised;

        public static CountUpText Make(TMP_Text text, int value, string prefix = "", bool signed = false, Action onTick = null)
        {
            var c = text.gameObject.AddComponent<CountUpText>();
            c.Text = text; c.Prefix = prefix; c.Signed = signed; c.OnTick = onTick;
            c.SetValue(value, animate: false);
            return c;
        }

        public void SetValue(int value, bool animate = true)
        {
            if (_initialised && value == _to) return;
            _from = _initialised && animate ? _shown : value;
            _to = value;
            _initialised = true;
            if (!animate || _from == _to || !Application.isPlaying)
            {
                _shown = _to; _start = -1f; Render(); return;
            }
            _start = Time.unscaledTime;
        }

        private void Update()
        {
            if (_start < 0f) return;
            var t = Mathf.Clamp01((Time.unscaledTime - _start) / Duration);
            var eased = 1f - Mathf.Pow(1f - t, 3f);
            _shown = Mathf.RoundToInt(Mathf.Lerp(_from, _to, eased));
            if (t >= 1f) { _shown = _to; _start = -1f; }
            else if (OnTick != null && Time.unscaledTime - _lastTick >= HapticGap) { _lastTick = Time.unscaledTime; OnTick(); }
            Render();
        }

        private void Render()
        {
            var sign = Signed && _shown > 0 ? "+" : (_shown < 0 ? "-" : "");
            Text.text = sign + Prefix + Core.TableCatalog.FormatChips(Mathf.Abs(_shown)) + Suffix;
        }
    }

    /// <summary>Rebuilds a container's children only when a signature of what it shows changes.</summary>
    public sealed class Dyn
    {
        private readonly RectTransform _host;
        private string _signature;

        public Dyn(RectTransform host) { _host = host; }

        public RectTransform Host => _host;

        public bool Update(string signature, Action<RectTransform> build)
        {
            if (signature == _signature) return false;
            _signature = signature;
            for (var i = _host.childCount - 1; i >= 0; i--)
            {
                // Destroy is deferred to the end of the frame; hidden now, the old content is not measured with the new.
                var old = _host.GetChild(i).gameObject;
                old.SetActive(false);
                UnityEngine.Object.Destroy(old);
            }
            build(_host);
            return true;
        }

        public void Invalidate() => _signature = null;
    }
}
