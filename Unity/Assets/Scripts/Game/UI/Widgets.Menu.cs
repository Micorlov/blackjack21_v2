using System;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The menus' parts: rendered icons with badges, the green Play button, progress bars, reward pills and light rays.</summary>
    public static partial class W
    {
        /// <summary>A rendered picture from Resources/Menu (made by <c>tool/make_menu_art.py</c>).</summary>
        public static Image Art(Transform parent, string name, float size)
        {
            var img = Ui.Box(parent, Color.white, 0, "Art_" + name);
            img.sprite = Gfx.Art(name);
            img.type = Image.Type.Simple;
            img.preserveAspect = true;
            img.rectTransform.Size(size, size);
            return img;
        }

        /// <summary>The red counter on the shoulder of an icon: something is waiting there.</summary>
        public static void Badge(RectTransform on, string text, float inset = 0f)
        {
            var side = Loc.IsRtl ? 0f : 1f;
            var disc = Dot(on, 24, Color.white);
            disc.name = "Badge";
            disc.rectTransform.IgnoreLayout();
            disc.rectTransform.Pin(new Vector2(side, 1), new Vector2(0.5f, 0.5f), new Vector2(Loc.IsRtl ? inset : -inset, -inset), new Vector2(24, 24));
            var red = Dot(disc.transform, 20, Theme.ChipRed);
            red.rectTransform.PinCentre(Vector2.zero, new Vector2(20, 20));
            TextFloor.Apply(Ui.Text(red.transform, text, Type.Caption, Theme.TextPrimary, TextAlignmentOptions.Center, false)).rectTransform.Fill();
        }

        /// <summary>The green button: sit down and play. Only the way to a table is ever green.</summary>
        public static RectTransform PlayButton(Transform parent, string label, string sub, Action onClick, float fontSize = 28)
        {
            var shell = Chunky(parent, Theme.PlayTop, Theme.PlayBottom, Theme.PlayLip, Theme.RadiusXl, Ui.Pad(Theme.Lg, Theme.Sm), onClick, true, "PlayButton", out var face);
            Ui.Text(face, label, fontSize, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.Center, false).Shrink();
            if (!string.IsNullOrEmpty(sub))
                Ui.Text(face, sub, Type.BodySm.WithFont(FontKind.Bold), Theme.TextPrimary, TextAlignmentOptions.Center, false).Shrink();
            return shell;
        }

        /// <summary>What stands in the Play button's place over a room that is not open yet.</summary>
        public static RectTransform LockedButton(Transform parent, string label, string sub, Action onClick)
        {
            var shell = Chunky(parent, Theme.DarkButtonTop, Theme.DarkButton, Theme.DarkLip, Theme.RadiusXl, Ui.Pad(Theme.Lg, Theme.Sm), onClick, true, "LockedButton", out var face);
            Ui.Text(face, label, 28, Theme.Gold, FontKind.Display, TextAlignmentOptions.Center, false).Shrink();
            Ui.Text(face, sub, Type.BodySm.WithFont(FontKind.Bold), Theme.TextMuted, TextAlignmentOptions.Center, false).Shrink();
            return shell;
        }

        /// <summary>A moulded button: a face lit from above, standing on a darker lip.</summary>
        private static RectTransform Chunky(Transform parent, Color top, Color foot, Color lip, float radius, RectOffset padding,
            Action onClick, bool enabled, string name, out RectTransform face)
        {
            var shell = Ui.Card(parent, lip, radius, null, 0, Ui.Pad(0, 0, 0, Theme.Xs), 0, true, name);
            face = Ui.Card(shell, foot, radius, null, 0, padding, 0, true, "Face");
            face.gameObject.AddComponent<FaceLight>().Top = top;
            face.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            face.MinSize(null, Theme.MinTarget - Theme.Xs);
            shell.MinSize(null, Theme.MinTarget);
            shell.MakePressable(onClick).Interactable = enabled;
            return shell;
        }

        /// <summary>A progress bar thick enough to carry its own count; <paramref name="label"/> may be null for a bare one.</summary>
        public static RectTransform Bar(Transform parent, float fraction, string label = null, float height = 0f, bool done = false)
        {
            if (height <= 0f) height = label == null ? 10f : 20f;
            var radius = label == null ? Theme.RadiusPill : Theme.RadiusSm;
            var track = Ui.Box(parent, Theme.BarTrack, radius, "Bar");
            track.rectTransform.Size(null, height);
            var well = Ui.Node("Well", track.transform).Fill(2, 2, 2, 2);
            var fill = Ui.Box(well, done ? Theme.PlayBottom : Theme.GoldDark, label == null ? radius : radius - 2f, "Fill");
            fill.gameObject.AddComponent<FaceLight>().Top = done ? Theme.PlayTop : Theme.GoldTop;
            var share = Mathf.Clamp01(fraction);
            fill.rectTransform.anchorMin = new Vector2(Loc.IsRtl ? 1f - share : 0f, 0);
            fill.rectTransform.anchorMax = new Vector2(Loc.IsRtl ? 1f : share, 1);
            fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
            fill.enabled = share > 0f;
            if (label == null) return track.rectTransform;
            // The count stands in the longer part, dark on the gold or light on the empty track, never across the edge between them.
            var onFill = share >= 0.5f;
            var text = Ui.Text(well, label, Type.Caption.WithFont(FontKind.Bold), onFill && !done ? Theme.GoldInk : Theme.TextPrimary, TextAlignmentOptions.Center, false).rectTransform;
            var atStart = onFill != Loc.IsRtl;
            var edge = Loc.IsRtl ? 1f - share : share;
            text.anchorMin = new Vector2(atStart ? 0f : edge, 0);
            text.anchorMax = new Vector2(atStart ? edge : 1f, 1);
            text.offsetMin = text.offsetMax = Vector2.zero;
            return track.rectTransform;
        }

        /// <summary>An amount of chips on a dark pill, with the chip in front.</summary>
        public static RectTransform ChipAmount(Transform parent, string amount, Color? ink = null, float size = 17f)
        {
            var pill = Ui.HStack(parent, Theme.Xs, null, TextAnchor.MiddleCenter, false, "ChipAmount");
            Art(pill, "coin", size + 5f);
            Ui.Text(pill, amount, Type.Numeral(size), ink ?? Theme.Gold, TextAlignmentOptions.Left, false);
            return pill;
        }

        /// <summary>A lit tile the menus are made of: a gradient face inside a hairline, in one of the room's colours.</summary>
        public static RectTransform Tile(Transform parent, Color top, Color foot, RectOffset padding = null, float spacing = 0, Color? border = null, string name = "Tile")
        {
            var card = Ui.Card(parent, foot, Theme.RadiusXl, border ?? Color.white.WithAlpha(0.12f), 1.5f, padding ?? Ui.Pad(Theme.Lg), spacing, true, name);
            card.gameObject.AddComponent<FaceLight>().Top = top;
            card.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = true; // in a row too: what it holds spans the tile
            return card;
        }

        /// <summary>A popup's name on a crimson ribbon laid across its top edge, its tails folded behind.</summary>
        public static void Ribbon(RectTransform frame, string text)
        {
            const float height = 52f, inset = 44f;
            foreach (var side in new[] { 0f, 1f })
            {
                var tail = Ui.Box(frame, Theme.RibbonFoot, Theme.RadiusSm, "Tail");
                tail.rectTransform.IgnoreLayout();
                tail.rectTransform.Pin(new Vector2(side, 1), new Vector2(side, 0.5f), new Vector2(side > 0 ? -inset + 18 : inset - 18, -7), new Vector2(40, height - 12));
            }
            var band = Ui.Box(frame, Theme.RibbonFoot, Theme.RadiusMd, "Ribbon");
            band.gameObject.AddComponent<FaceLight>().Top = Theme.RibbonTop;
            band.rectTransform.IgnoreLayout();
            band.rectTransform.PinTop(height, -height / 2f, inset, inset);
            var line = Ui.Box(band.transform, Theme.Gold, 0, "Line");
            Ui.StyleRing(line, Theme.Gold, Theme.RadiusMd, 1.5f);
            line.rectTransform.Fill(3, 3, 3, 3);
            Ui.Text(band.transform, text, Type.H2, Theme.TextPrimary, TextAlignmentOptions.Center, false).Shrink().rectTransform.Fill(Theme.Md, 0, Theme.Md, 0);
        }

        /// <summary>The round X on a popup's corner.</summary>
        public static void CornerClose(RectTransform frame, Action close)
        {
            var side = Loc.IsRtl ? 0f : 1f;
            var hit = Ui.Node("Close", frame);
            hit.IgnoreLayout();
            hit.Pin(new Vector2(side, 1), new Vector2(0.5f, 0.5f), new Vector2(side > 0 ? -12 : 12, -12), new Vector2(Theme.MinTarget, Theme.MinTarget));
            var rim = Dot(hit, 38, Theme.Gold);
            rim.rectTransform.PinCentre(Vector2.zero, new Vector2(38, 38));
            var disc = Dot(rim.transform, 34, Theme.RibbonFoot);
            disc.rectTransform.PinCentre(Vector2.zero, new Vector2(34, 34));
            Icon(disc.transform, "close", 20, Theme.TextPrimary).rectTransform.PinCentre(Vector2.zero, new Vector2(20, 20));
            hit.MakePressable(close);
        }

        /// <summary>A page's head: its picture beside its name.</summary>
        public static void PageHead(Transform parent, string art, string title)
        {
            var row = Ui.HStack(parent, Theme.Md, Ui.Pad(0, 0, 0, Theme.Md), TextAnchor.MiddleLeft, false, "PageHead");
            Art(row, art, 48);
            Ui.Text(row, title, Type.H1, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink().rectTransform.FlexW();
        }

        /// <summary>Light rays that turn slowly behind a prize.</summary>
        public static void Rays(Transform parent, float size, Color color)
        {
            var rays = Ui.Box(parent, color, 0, "Rays");
            rays.sprite = Gfx.Rays();
            rays.type = Image.Type.Simple;
            rays.rectTransform.IgnoreLayout();
            rays.rectTransform.PinCentre(Vector2.zero, new Vector2(size, size));
            rays.gameObject.AddComponent<Idle>().Turn = 8f;
        }

        /// <summary>A prize standing in front of its rays, centred in a row of its own.</summary>
        public static RectTransform Prize(Transform parent, string art, float size, Color? rays = null)
        {
            var host = Ui.Node("Prize", parent);
            host.Size(null, size);
            Rays(host, size * 1.9f, rays ?? Theme.Gold.WithAlpha(0.35f));
            var img = Art(host, art, size);
            img.rectTransform.PinCentre(Vector2.zero, new Vector2(size, size));
            img.gameObject.AddComponent<Idle>().Bob = 3f;
            return host;
        }
    }

    /// <summary>The small idle motions of a menu: a slow turn, a bob, a breath. Only the ones above zero run.</summary>
    public sealed class Idle : MonoBehaviour
    {
        /// <summary>Degrees a second.</summary>
        public float Turn;
        /// <summary>Units up and down.</summary>
        public float Bob;
        /// <summary>How much larger the node grows at the top of a breath (0.04 = 4%). Never smaller than its own size.</summary>
        public float Breathe;

        private Vector2 _rest;
        private bool _started;

        private void Update()
        {
            var rt = (RectTransform)transform;
            if (!_started) { _started = true; _rest = rt.anchoredPosition; }
            var wave = Mathf.Sin(Time.unscaledTime * 2.4f);
            if (Turn != 0f) rt.localRotation = Quaternion.Euler(0, 0, -Time.unscaledTime * Turn);
            if (Bob != 0f) rt.anchoredPosition = _rest + new Vector2(0, wave * Bob);
            if (Breathe != 0f) rt.localScale = Vector3.one * (1f + Breathe * (0.5f + 0.5f * wave));
        }
    }

    /// <summary>A popup springs open instead of appearing.</summary>
    public sealed class PopIn : MonoBehaviour
    {
        private const float Seconds = 0.22f;
        private float _start = -1f;

        private void OnEnable() { _start = Time.unscaledTime; transform.localScale = Vector3.one * 0.86f; }

        private void Update()
        {
            var t = Mathf.Clamp01((Time.unscaledTime - _start) / Seconds);
            // Overshoots by a few percent, then settles on its true size.
            var s = 1.7f;
            var u = t - 1f;
            transform.localScale = Vector3.one * Mathf.LerpUnclamped(0.86f, 1f, 1f + u * u * ((s + 1f) * u + s));
            if (t >= 1f) { transform.localScale = Vector3.one; enabled = false; }
        }
    }

    /// <summary>Chips that fly from the middle of the screen to the balance when it grows.</summary>
    public sealed class CoinShower : MonoBehaviour
    {
        private const int Coins = 9;
        private const float Flight = 0.55f, Gap = 0.045f;

        private readonly RectTransform[] _coins = new RectTransform[Coins];
        private readonly Vector2[] _scatter = new Vector2[Coins];
        private RectTransform _target;
        private float _start;

        public static void Play(RectTransform host, RectTransform target)
        {
            if (!host.gameObject.activeInHierarchy) return;
            var layer = Ui.Node("CoinShower", host).Fill();
            layer.IgnoreLayout();
            var shower = layer.gameObject.AddComponent<CoinShower>();
            shower._target = target;
            shower._start = Time.unscaledTime;
            for (var i = 0; i < Coins; i++)
            {
                var coin = W.Art(layer, "coin", 30);
                coin.raycastTarget = false;
                coin.enabled = false;
                shower._coins[i] = coin.rectTransform;
                var angle = i * Mathf.PI * 2f / Coins;
                shower._scatter[i] = new Vector2(Mathf.Cos(angle) * 70f, Mathf.Sin(angle) * 50f);
            }
        }

        private void Update()
        {
            // The bar is rebuilt when a reward also pays XP, and takes the coin aimed at with it.
            if (_target == null) { Destroy(gameObject); return; }
            var layer = (RectTransform)transform;
            var root = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
            Vector2 from = layer.InverseTransformPoint(root.TransformPoint(root.rect.center));
            Vector2 to = layer.InverseTransformPoint(_target.TransformPoint(_target.rect.center));
            var landed = 0;
            for (var i = 0; i < Coins; i++)
            {
                var t = (Time.unscaledTime - _start - i * Gap) / Flight;
                var image = _coins[i].GetComponent<Image>();
                image.enabled = t > 0f && t < 1f;
                if (t >= 1f) landed++;
                if (!image.enabled) continue;
                var spread = Vector2.Lerp(from, from + _scatter[i], Mathf.Clamp01(t * 4f));
                _coins[i].localPosition = Vector2.Lerp(spread, to, t * t * t);
                _coins[i].localScale = Vector3.one * Mathf.Lerp(1.2f, 0.8f, t);
            }
            if (landed == Coins) Destroy(gameObject);
        }
    }
}
