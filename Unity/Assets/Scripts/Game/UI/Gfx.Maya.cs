using UnityEngine;

namespace Blackjack.Game.UI
{
    /// <summary>The printed cards and clay chips of Maya's table.</summary>
    public static partial class Gfx
    {
        private const float MayaCardRadius = 18f;

        private static float CardInset(float x, float y, float inset) =>
            RoundRectCoverage(x - inset, y - inset, CardW - 2 * inset, CardH - 2 * inset, MayaCardRadius - inset);

        // Warm white stock, with a single fine champagne rule just inside the edge.
        public static Sprite CardFace() => Bake("seatCardFace", CardW, CardH, (x, y) =>
        {
            float edge = CardInset(x, y, 0);
            Color paper = Mix(Color.white, ChipIvory, .06f + .21f * y / CardH);
            float rule = CardInset(x, y, 7) - CardInset(x, y, 8.6f);
            return WithA(Mix(paper, Theme.Brass, .70f * rule + .55f * (1 - CardInset(x, y, 2))), edge);
        });

        // Woven navy ground with a quiet centre for the foil spade.
        public static Sprite CardBack(int style = 0) => Bake("seatCardBack" + style, CardW, CardH, (x, y) =>
        {
            float u = x - CardW / 2f, v = y - CardH / 2f;
            float dist = Mathf.Sqrt(u * u + v * v);
            float weave = Mathf.Min(Mathf.Abs(Mathf.Repeat(u + v, 24) - 12),
                                    Mathf.Abs(Mathf.Repeat(u - v, 24) - 12));
            Color baseColor = style switch { 1 => Theme.FeltDark, 2 => Theme.CardRed, 3 => Theme.CardBlack, _ => Theme.Panel };
            if (style >= 4)
            {
                baseColor = Color.HSVToRGB(Mathf.Repeat((style - 4) * .381966f, 1), .76f, .43f);
                weave = Mathf.Abs(Mathf.Repeat(dist + 8 * Mathf.Sin(Mathf.Atan2(v,u) * style), 21) - 10);
            }
            Color cloth = Mix(baseColor, Theme.BorderStrong, .19f * Mathf.Clamp01(1.5f - weave));
            Color foil = Mix(Theme.BrassLight, Theme.Brass, .5f + u / CardW);
            Color ink = Mix(baseColor, cloth, Mathf.Clamp01((dist - 72) / 15));
            float ring = Mathf.Clamp01(1.6f - Mathf.Abs(dist - 71));
            float trim = CardInset(x, y, 12) - CardInset(x, y, 14);
            ink = Mix(ink, foil, ring + trim);
            if (Sprites.Spade(u / 52, -v / 52)) ink = foil;
            return WithA(Mix(Theme.Ivory, ink, CardInset(x, y, 6)), CardInset(x, y, 0));
        });

        private static readonly Color ChipIvory = Theme.Hex(0xFFFFF4DC);
        private static readonly Color ChipBrass = Theme.Hex(0xFFE6B96D);
        public const float ChipDepth = 0.06f; // fraction of the button height below the face

        /// <summary>Soft contact shadow, stretched to the footprint of a chip or stack.</summary>
        public static Sprite ChipShadow() => Bake("chipShadow", 96, 96, (px, py) =>
        {
            var x = (px - 48f) / 48f;
            var y = (py - 48f) / 48f;
            var falloff = Mathf.Clamp01((1f - x * x - y * y) * 1.8f);
            return WithA(Color.black, falloff * falloff * 0.78f);
        });

        public static Sprite Chip(Color color, bool labelled = false)
        {
            var size = labelled ? 256 : 160;
            return BakeChips($"seatChip{ColorUtility.ToHtmlStringRGB(color)}{labelled}", color,
                size, size, 1, size * ChipDepth, labelled);
        }

        public static Sprite ChipStack(Color color, int count, float diameter)
        {
            count = Mathf.Clamp(count, 1, 12);
            var w = Mathf.CeilToInt(diameter * FixtureTexels);
            var slice = w * 0.105f;
            var h = Mathf.CeilToInt(w * 0.40f + count * slice);
            return BakeChips($"stack{ColorUtility.ToHtmlStringRGB(color)}x{count}@{w}", color,
                w, h, count, slice, false);
        }

        // Project the same cylinder for buttons and bets. The front half of the ellipse determines
        // both the curved seam between layers and the angle where a face insert meets the wall.
        private static Sprite BakeChips(string key, Color clay, int w, int h, int count, float slice, bool labelled)
        {
            var rx = w * 0.5f;
            var ry = (h - count * slice) * 0.5f;
            // Vary the orientation by denomination without rotating the printed value.
            var rotation = 60f * (clay.r + 0.5f * clay.b);
            return Bake(key, w, h, (px, py) =>
            {
                var x = px / rx - 1f;
                var y = py / ry - 1f;
                var front = Mathf.Sqrt(1f - x * x);
                var depth = (py - ry * (1f + front)) / slice;
                if (y < -front || depth >= count) return Color.clear;

                var layer = Mathf.Max(0, Mathf.FloorToInt(depth));
                var angle = Mathf.Atan2(depth > 0f ? front : y, x) * Mathf.Rad2Deg;
                // Fixed offsets keep the lower chips in place as the stack grows.
                var sector = Mathf.Repeat(angle + rotation + (count - layer - 1) * 23f, 60f);
                var spot = Mathf.Abs(sector - 30f);
                var edge = spot < 10f ? ChipIvory : clay;
                if (spot < 2.4f) edge = Mix(clay, Color.black, 0.36f);

                Color c;
                if (depth <= 0f)
                {
                    c = ChipFace(clay, edge, x, y, sector, labelled);
                }
                else
                {
                    var t = depth - layer;
                    var light = Mathf.Clamp01(0.85f * front - 0.48f * x);
                    c = edge * (0.38f + 0.42f * light);
                    c = Mix(c, Color.white, 0.09f * Mathf.Pow(light, 8f));
                    // Reflected light along the upper lip and occlusion below each chip.
                    c = Mix(c, Color.white, (0.06f + 0.30f * light) * Mathf.Clamp01(1f - t * 4f));
                    c = Mix(c, Color.black, 0.78f * Mathf.Clamp01((t - 0.60f) / 0.40f));
                }

                // Fine clay grain, stable across redraws and independent of the game's RNG.
                var grain = Mathf.Repeat(52.982f * Mathf.Repeat(px * 0.06711f + py * 0.00584f, 1f), 1f);
                c += Color.white * ((grain - 0.5f) * 0.065f);
                return WithA(c, 1f);
            });
        }

        private static Color ChipFace(Color clay, Color edge, float x, float y, float sector, bool labelled)
        {
            var r = Mathf.Sqrt(x * x + y * y);
            var light = -0.55f * x - 0.83f * y;
            if (r < 0.63f)
            {
                // Recessed printed inlay. Small chips carry the deck's spade in place of a number.
                var ink = !labelled && Sprites.Spade(x / 0.42f, -y / 0.42f);
                var paper = ink ? Mix(clay, Color.black, 0.26f) : ChipIvory;
                var keyline = Mathf.Clamp01(1.55f - Mathf.Abs(r - 0.581f) * 100f);
                paper = Mix(paper, clay, 0.8f * keyline);
                return paper * (0.96f + 0.10f * light - 0.24f * Mathf.Clamp01((r - 0.59f) * 25f));
            }

            var c = clay;
            if (r < 0.65f) c *= 0.45f;
            else if (r < 0.676f) c = ChipBrass;
            else if (r > 0.735f)
            {
                c = edge;
                // Brass diamonds set between the pairs of ivory edge spots.
                if (Mathf.Abs(r - 0.85f) + Mathf.Min(sector, 60f - sector) * 0.014f < 0.088f)
                    c = ChipBrass;
            }
            // A shallow groove inside the outer bevel.
            c *= 0.98f + 0.20f * light - 0.18f * Mathf.Clamp01(1f - Mathf.Abs(r - 0.94f) * 76f);
            c = Mix(c, Color.white, 0.16f * Mathf.Clamp01(light + 0.15f));
            var bevel = Mathf.Clamp01((r - 0.95f) * 20f);
            c = Mix(c, Color.white, bevel * (0.35f + 0.42f * light));
            return Mix(c, Color.black, bevel * Mathf.Clamp01(-light) * 0.42f);
        }
    }
}
