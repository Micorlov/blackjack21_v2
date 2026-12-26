using System;
using UnityEngine;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// The Seat's baked art (docs/design-concepts/the-seat): playing cards, casino chips seen from above and from
    /// the side, the dealer's chip tray, the shoe, the discard holder and the room behind the table. Each is drawn
    /// once into a texture and cached, so none of it costs anything per frame.
    /// </summary>
    public static partial class Gfx
    {
        /// <summary>Texels per canvas unit for the small fixtures, so they stay sharp up to the felt's 1.4x scale on a dense phone.</summary>
        private const float FixtureTexels = 4f;

        /// <summary>Bakes <paramref name="shade"/> (pixel centre, y down from the top) into a cached sprite.</summary>
        private static Sprite Bake(string key, int w, int h, Func<float, float, Color> shade, Vector4 border = default, bool mipmaps = false)
        {
            if (SpriteCache.TryGetValue(key, out var cached)) return cached;
            var tex = NewTexture(w, h, mipmaps: mipmaps);
            var pixels = new Color32[w * h];
            for (var y = 0; y < h; y++)
            for (var x = 0; x < w; x++)
                pixels[y * w + x] = shade(x + 0.5f, h - y - 0.5f);
            tex.SetPixels32(pixels);
            tex.Apply();
            var sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
            SpriteCache[key] = sprite;
            return sprite;
        }

        private static Color WithA(Color c, float a) => new Color(c.r, c.g, c.b, a);

        private static Color Mix(Color under, Color over, float amount) => Color.Lerp(under, over, Mathf.Clamp01(amount));

        // ---- cards ------------------------------------------------------------------------------------

        private const int CardW = 256, CardH = 372;
        private const float CardRadius = 18f;
        private static readonly Color CardBackRed = Theme.Hex(0xFFA8202A);

        private static float CardInset(float x, float y, float inset) =>
            RoundRectCoverage(x - inset, y - inset, CardW - 2 * inset, CardH - 2 * inset, CardRadius - inset);

        // Warm white stock, with a single fine champagne rule just inside the edge.
        public static Sprite CardFace() => Bake("seatCardFace", CardW, CardH, (x, y) =>
        {
            float edge = CardInset(x, y, 0);
            Color paper = Mix(Color.white, ChipIvory, .06f + .21f * y / CardH);
            float rule = CardInset(x, y, 7) - CardInset(x, y, 8.6f);
            return WithA(Mix(paper, Theme.Brass, .70f * rule + .55f * (1 - CardInset(x, y, 2))), edge);
        }, mipmaps: true);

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
        }, mipmaps: true);

        // ---- chips ------------------------------------------------------------------------------------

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
            }, mipmaps: true);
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

        // ---- table fixtures -----------------------------------------------------------------------------

        /// <summary>The colours racked in the dealer's tray, left to right.</summary>
        public static readonly Color[] TrayColours =
        {
            Theme.Hex(0xFFF4EFE4), Theme.ChipRed, Theme.ChipRed, Theme.ChipGreen, Theme.ChipGreen,
            Theme.ChipBlack, Theme.ChipBlack, Theme.ChipPurple, Theme.ChipYellow,
        };

        public const float TrayColumnWidth = 12f, TrayColumnHeight = 20f, TrayGap = 2f, TrayPadX = 5f, TrayPadY = 4f;

        public static Vector2 TraySize => new Vector2(
            TrayColours.Length * TrayColumnWidth + (TrayColours.Length - 1) * TrayGap + 2 * TrayPadX, TrayColumnHeight + 2 * TrayPadY);

        /// <summary>The dealer's chip tray: racked columns of chips in a dark well.</summary>
        public static Sprite ChipTray()
        {
            var size = TraySize;
            var w = Mathf.CeilToInt(size.x * FixtureTexels);
            var h = Mathf.CeilToInt(size.y * FixtureTexels);
            return Bake("seatTray", w, h, (px, py) =>
            {
                var cover = RoundRectCoverage(px, py, w, h, 4f * FixtureTexels);
                if (cover <= 0f) return Color.clear;
                var u = px / FixtureTexels;
                var v = py / FixtureTexels;
                var well = Color.Lerp(Theme.Hex(0xFF0D0D0D), Theme.Hex(0xFF2A2A2A), v / size.y);
                well = Mix(well, Color.black, Mathf.Clamp01(1f - v / 3f) * 0.6f);
                var col = (u - TrayPadX) / (TrayColumnWidth + TrayGap);
                var index = Mathf.FloorToInt(col);
                var within = (u - TrayPadX) - index * (TrayColumnWidth + TrayGap);
                if (index >= 0 && index < TrayColours.Length && within < TrayColumnWidth && v > TrayPadY && v < size.y - TrayPadY)
                {
                    var c = Mathf.Repeat(v - TrayPadY, 3.2f) < 2.6f ? TrayColours[index] : Mix(TrayColours[index], Color.black, 0.45f);
                    var x = within / TrayColumnWidth;
                    var shade = x < 0.4f ? (0.4f - x) / 0.4f * 0.35f : x > 0.55f ? -(1f - Mathf.Abs(x - 0.55f) / 0.45f) * 0.18f : 0f;
                    c = shade >= 0 ? Mix(c, Color.black, shade) : Mix(c, Color.white, -shade);
                    return WithA(c, cover);
                }
                return WithA(well, cover);
            });
        }

        public static readonly Vector2 ShoeSize = new Vector2(46f, 36f);

        /// <summary>The card shoe on the dealer's right: a dark box with the edges of the deck showing at its mouth.</summary>
        public static Sprite Shoe()
        {
            var w = Mathf.CeilToInt(ShoeSize.x * FixtureTexels);
            var h = Mathf.CeilToInt(ShoeSize.y * FixtureTexels);
            return Bake("seatShoe", w, h, (px, py) =>
            {
                var cover = RoundRectCoverage(px, py, w, h, 6f * FixtureTexels);
                if (cover <= 0f) return Color.clear;
                var u = px / FixtureTexels;
                var v = py / FixtureTexels;
                var c = Color.Lerp(Theme.Hex(0xFF3A3A3A), Theme.Hex(0xFF0E0E0E), Mathf.Clamp01((u / ShoeSize.x) * 0.35f + (v / ShoeSize.y) * 0.65f));
                if (u > 6f && u < ShoeSize.x - 8f && v > ShoeSize.y - 15f && v < ShoeSize.y - 6f)
                    c = Mathf.Repeat(u, 2f) < 1f ? Theme.Hex(0xFFF4EEE0) : Theme.Hex(0xFFCFC6B2);
                return WithA(c, cover);
            });
        }

        public static readonly Vector2 DiscardSize = new Vector2(34f, 30f);

        /// <summary>The discard holder on the dealer's left: a smoked box with the used cards stacked edge-on.</summary>
        public static Sprite DiscardHolder()
        {
            var w = Mathf.CeilToInt(DiscardSize.x * FixtureTexels);
            var h = Mathf.CeilToInt(DiscardSize.y * FixtureTexels);
            return Bake("seatDiscard", w, h, (px, py) =>
            {
                var cover = RoundRectCoverage(px, py, w, h, 3f * FixtureTexels);
                if (cover <= 0f) return Color.clear;
                var u = px / FixtureTexels;
                var v = py / FixtureTexels;
                var edge = RoundRectCoverage(px - FixtureTexels, py - FixtureTexels, w - 2 * FixtureTexels, h - 2 * FixtureTexels, 2f * FixtureTexels);
                var c = Color.Lerp(new Color(1f, 1f, 1f, 0.12f), new Color(0f, 0f, 0f, 0.45f), edge);
                if (u > 5f && u < DiscardSize.x - 5f && v > 5f && v < DiscardSize.y - 9f)
                    c = Mathf.Repeat(v, 3f) < 1f ? Theme.Hex(0xFFF4EEE0) : CardBackRed;
                return new Color(c.r, c.g, c.b, c.a * cover);
            });
        }

        // ---- bet spots ----------------------------------------------------------------------------------

        /// <summary>
        /// The ellipse a bet sits in, <paramref name="width"/> x <paramref name="height"/> units with a 1.5-unit white
        /// line (tint it). Dashed for an empty spot or a seat that bust.
        /// </summary>
        public static Sprite BetRing(float width, float height, bool dashed)
        {
            var w = Mathf.CeilToInt(width * FixtureTexels);
            var h = Mathf.CeilToInt(height * FixtureTexels);
            const float line = 1.5f;
            return Bake($"ring{width:0}x{height:0}{(dashed ? "d" : "")}", w, h, (px, py) =>
            {
                var rx = w / 2f - line * FixtureTexels / 2f;
                var ry = h / 2f - line * FixtureTexels / 2f;
                var dx = (px - w / 2f) / rx;
                var dy = (py - h / 2f) / ry;
                var k = Mathf.Sqrt(dx * dx + dy * dy);
                // Distance from the ellipse in texels, near enough for a thin line.
                var d = Mathf.Abs(k - 1f) * Mathf.Min(rx, ry);
                var cover = Mathf.Clamp01(line * FixtureTexels / 2f - d + 0.5f);
                if (dashed && Mathf.Repeat(Mathf.Atan2(dy, dx) * Mathf.Rad2Deg + 180f, 20f) > 11f) cover = 0f;
                return new Color(1f, 1f, 1f, cover);
            });
        }

        /// <summary>A soft round glow, white at the centre fading to nothing; tint it (the acting seat, a blackjack).</summary>
        public static Texture2D Glow() => RadialCircular("seatGlow", 64, 64, Vector2.zero, 0.5f,
            new[] { Color.white, new Color(1f, 1f, 1f, 0.35f), new Color(1f, 1f, 1f, 0f) }, new[] { 0f, 0.4f, 1f });

        // ---- the room -----------------------------------------------------------------------------------

        private static readonly (float x, float y, float core, float glow, uint argb)[] Bokeh =
        {
            // Dimmer than the design's lamps: the table title sits over them and must keep 4.5:1.
            (0.12f, 0.04f, 5f, 14f, 0x4DFFC46E),
            (0.30f, 0.09f, 4f, 12f, 0x38FFDC96),
            (0.64f, 0.03f, 6f, 16f, 0x45FFB45A),
            (0.86f, 0.08f, 4f, 12f, 0x38FFD28C),
        };

        /// <summary>
        /// The dark room around the table: a warm glow from above, out-of-focus lights at the top, falling to near
        /// black. Drawn at half the 384x832 design size and stretched; it is all soft gradients.
        /// </summary>
        public static Texture2D Room()
        {
            const string key = "seatRoom";
            if (TextureCache.TryGetValue(key, out var cached)) return cached;
            const int w = 192, h = 416;
            const float unit = 0.5f;                           // texels per design unit
            var tex = NewTexture(w, h);
            var pixels = new Color32[w * h];
            for (var y = 0; y < h; y++)
            for (var x = 0; x < w; x++)
            {
                float px = x + 0.5f, py = h - y - 0.5f;      // y down
                var c = Color.Lerp(Theme.Room, Theme.RoomDeep, Mathf.Clamp01(py / (h * 0.3f)));
                var gx = (px / w - 0.5f) / 0.7f;
                var gy = (py / h) / 0.22f;
                c = Mix(c, Theme.Hex(0xFF783C14), Mathf.Clamp01(1f - Mathf.Sqrt(gx * gx + gy * gy)) * 0.55f);
                foreach (var (bx, by, core, glow, argb) in Bokeh)
                {
                    var light = Theme.Hex(argb);
                    var d = Vector2.Distance(new Vector2(px, py), new Vector2(bx * w, by * h)) / unit;
                    var a = d <= core ? 1f : Mathf.Clamp01(1f - (d - core) / (glow - core));
                    c = Mix(c, new Color(light.r, light.g, light.b), a * light.a);
                }
                pixels[y * w + x] = c;
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            TextureCache[key] = tex;
            return tex;
        }
    }
}
