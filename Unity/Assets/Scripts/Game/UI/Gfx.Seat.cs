using System;
using UnityEngine;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// The table's baked art, in the drawing of the poker and blackjack trainers: playing cards and the crown on a court
    /// card, casino chips seen from above and from the side, and the players' portraits. Each is drawn once into a
    /// texture and cached, so none of it costs anything per frame.
    /// </summary>
    public static partial class Gfx
    {
        /// <summary>Texels per canvas unit for the small fixtures, so they stay sharp up to the felt's 1.4x scale on a dense phone.</summary>
        private const float FixtureTexels = 4f;

        /// <summary>
        /// Bakes <paramref name="shade"/> (pixel centre, y down from the top) into a cached sprite. Art with hard edges
        /// inside it asks for <paramref name="samples"/> per side of each texel, so those edges come out smooth.
        /// </summary>
        private static Sprite Bake(string key, int w, int h, Func<float, float, Color> shade, int samples = 1)
        {
            if (SpriteCache.TryGetValue(key, out var cached)) return cached;
            var tex = NewTexture(w, h);
            var pixels = new Color32[w * h];
            for (var y = 0; y < h; y++)
            for (var x = 0; x < w; x++)
                pixels[y * w + x] = samples == 1 ? shade(x + 0.5f, h - y - 0.5f) : Average(shade, x, h - y - 1, samples);
            tex.SetPixels32(pixels);
            tex.Apply();
            var sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            SpriteCache[key] = sprite;
            return sprite;
        }

        /// <summary>The mean of samples x samples points in a texel, weighted by alpha so a clear sample never darkens the edge.</summary>
        private static Color Average(Func<float, float, Color> shade, float left, float top, int samples)
        {
            float r = 0f, g = 0f, b = 0f, a = 0f;
            for (var sy = 0; sy < samples; sy++)
            for (var sx = 0; sx < samples; sx++)
            {
                var c = shade(left + (sx + 0.5f) / samples, top + (sy + 0.5f) / samples);
                r += c.r * c.a; g += c.g * c.a; b += c.b * c.a; a += c.a;
            }
            return a <= 0f ? Color.clear : new Color(r / a, g / a, b / a, a / (samples * samples));
        }

        private static Color WithA(Color c, float a) => new Color(c.r, c.g, c.b, a);

        private static Color Mix(Color under, Color over, float amount) => Color.Lerp(under, over, Mathf.Clamp01(amount));

        // ---- cards ------------------------------------------------------------------------------------

        // Big enough that an 88-unit hero card on a 1080-wide phone (about 2.6 px per unit) is drawn from texels.
        private const int CardW = 256, CardH = 372;
        private const float CardRadius = CardW * 0.11f;

        private static readonly Color CardEdge = Theme.Hex(0xFF8A8088);
        private static readonly Color CardBackRed = Theme.Hex(0xFFA81D30);

        private static Color CardOutline(Color c, float px, float py)
        {
            var inner = RoundRectCoverage(px - 2f, py - 2f, CardW - 4f, CardH - 4f, CardRadius - 2f);
            return Color.Lerp(Mix(c, CardEdge, 0.7f), c, inner);
        }

        /// <summary>The white face, shading to warm grey toward the foot, inside a hairline edge.</summary>
        public static Sprite CardFace() => Bake("cardFace", CardW, CardH, (px, py) =>
        {
            var cover = RoundRectCoverage(px, py, CardW, CardH, CardRadius);
            if (cover <= 0f) return Color.clear;
            var c = Color.Lerp(Theme.CardFaceTop, Theme.CardFaceBottom, Mathf.InverseLerp(0.55f, 1f, py / CardH));
            return WithA(CardOutline(c, px, py), cover);
        });

        /// <summary>The back: a white border round a field in <paramref name="colour"/> with a gold hairline and a gold diamond lattice.</summary>
        public static Sprite CardBack(Color colour) => Bake("cardBack" + ColorUtility.ToHtmlStringRGB(colour), CardW, CardH, (px, py) =>
        {
            var cover = RoundRectCoverage(px, py, CardW, CardH, CardRadius);
            if (cover <= 0f) return Color.clear;
            const float inset = CardW * 0.055f, line = 3f, period = CardW * 0.12f;
            var field = RoundRectCoverage(px - inset, py - inset, CardW - 2 * inset, CardH - 2 * inset, CardRadius - inset);
            var inside = RoundRectCoverage(px - inset - line, py - inset - line, CardW - 2 * (inset + line), CardH - 2 * (inset + line), CardRadius - inset - line);
            float LatticeLine(float at) => Mathf.Clamp01(line / 2f + 0.5f - Mathf.Abs(Mathf.Repeat(at, period) - period / 2f));
            var lattice = Mathf.Max(LatticeLine((px + py) * 0.7071f), LatticeLine((px - py) * 0.7071f));
            var ground = Mix(Mix(colour, Color.black, 0.3f * py / CardH), Theme.Gold, lattice * 0.35f);
            var c = Color.Lerp(Theme.CardFaceTop, Color.Lerp(Theme.Gold, ground, inside), field);
            return WithA(CardOutline(c, px, py), cover);
        });

        /// <summary>
        /// The small crown over a court card's suit, twice as wide as it is high: two points for a jack, three for a queen,
        /// four for a king, each with a pearl.
        /// </summary>
        public static Sprite Crown(string rank)
        {
            var gaps = rank == "K" ? 4 : rank == "Q" ? 3 : 2;
            const int w = 160, h = 88;
            const float unit = 160f, top = 8f;                 // one crown width; room above for the pearls
            float TipY(int i) => 0.2f + 0.12f * Mathf.Abs(2f * i / gaps - 1f);
            float TipX(int i) => 0.06f + 0.88f * i / gaps;
            return Bake("crown" + rank, w, h, (px, py) =>
            {
                float x = px / unit, y = (py - top) / (unit * 0.5f);
                for (var i = 0; i <= gaps; i++)
                {
                    float dx = x - TipX(i), dy = (y - TipY(i) + 0.08f) * 0.5f;
                    if (dx * dx + dy * dy < 0.055f * 0.055f) return Theme.GoldBottom;
                }
                if (y > 1f || y < 0f) return Color.clear;
                // The jagged top edge at this x: straight from each tip down to the valley half way to the next.
                var at = Mathf.Clamp((x - 0.06f) / 0.88f * gaps, 0f, gaps - 0.0001f);
                var near = Mathf.FloorToInt(at);
                var part = at - near;
                var edge = part < 0.5f ? Mathf.Lerp(TipY(near), 0.56f, part * 2f) : Mathf.Lerp(0.56f, TipY(near + 1), part * 2f - 1f);
                var side = Mathf.Lerp(0.06f, 0.1f, Mathf.InverseLerp(0.3f, 1f, y));
                if (y < edge || x < side || x > 1f - side) return Color.clear;
                return y > 0.74f && y < 0.83f ? Theme.GoldTop : Theme.GoldDark;
            }, 3);
        }

        // ---- portraits ------------------------------------------------------------------------------

        /// <summary>A portrait tile's corner radius, as a share of its side.</summary>
        public const float PortraitRadius = 0.2f;

        /// <summary>The portrait of a practice bot, by the id it has in the roster; null for a real friend.</summary>
        public static string PortraitOf(string friendId) => friendId switch
        {
            "f1" => "anna", "f2" => "ben", "f3" => "iris", "f4" => "carla", _ => null,
        };

        /// <summary>A portrait cut to a rounded tile or a disc, with a hairline of light round it.</summary>
        public static Sprite Portrait(string who, bool round)
        {
            const int size = 288;
            var key = "portrait" + who + round;
            if (SpriteCache.TryGetValue(key, out var cached)) return cached;
            var source = Resources.Load<Texture2D>("Portraits/" + who);
            // The coach's picture is a half-length one: her tile is cut to the face.
            var crop = who == Coach ? new Rect(0.24f, 0.45f, 0.52f, 0.52f) : new Rect(0f, 0f, 1f, 1f);
            var radius = round ? size / 2f : size * PortraitRadius;
            return Bake(key, size, size, (px, py) =>
            {
                var cover = RoundRectCoverage(px, py, size, size, radius);
                if (cover <= 0f) return Color.clear;
                var c = source.GetPixelBilinear(crop.x + crop.width * px / size, crop.y + crop.height * (1f - py / size));
                var inner = RoundRectCoverage(px - 4f, py - 4f, size - 8f, size - 8f, radius - 4f);
                return WithA(Mix(c, Color.white, (1f - inner) * 0.22f), cover);
            });
        }

        private static readonly float[] ShadeAt = { 0f, 0.25f, 0.37f, 0.46f, 0.56f, 0.7f, 0.86f, 1f };
        private static readonly float[] ShadeAlpha = { 0.75f, 0.62f, 0.06f, 0f, 0.3f, 0.78f, 0.94f, 1f };

        /// <summary>The dark that closes over the coach's photo at its head and foot.</summary>
        public static Sprite PhotoShade() => Bake("photoShade", 4, 256, (px, py) =>
        {
            var y = py / 256f;
            var i = 1;
            while (i < ShadeAt.Length - 1 && y > ShadeAt[i]) i++;
            return WithA(Theme.ShellBlack, Mathf.Lerp(ShadeAlpha[i - 1], ShadeAlpha[i], Mathf.InverseLerp(ShadeAt[i - 1], ShadeAt[i], y)));
        });

        public const string Coach = "emily", Dealer = "calder";

        // ---- chips ------------------------------------------------------------------------------------

        private static readonly Color ChipEdgeWhite = Theme.Hex(0xFFFFF3E2);

        /// <summary>
        /// A casino chip from above: the colour field, a thin white ring, a coloured band, and eight white edge
        /// spots round the rim (the design's repeating conic stripe).
        /// </summary>
        public static Sprite Chip(Color color)
        {
            const int size = 192;
            return Bake("seatChip" + ColorUtility.ToHtmlStringRGB(color), size, size, (px, py) =>
            {
                var r = size / 2f;
                var dx = px - r;
                var dy = py - r;
                var dist = Mathf.Sqrt(dx * dx + dy * dy) / r;
                var cover = Mathf.Clamp01((1f - dist) * r + 0.5f);
                if (cover <= 0f) return Color.clear;
                Color c;
                if (dist < 0.46f) c = color;
                else if (dist < 0.505f) c = Mix(color, Color.white, 0.85f);
                else if (dist < 0.64f) c = color;
                else
                {
                    var angle = Mathf.Repeat(Mathf.Atan2(dy, dx) * Mathf.Rad2Deg + 90f, 45f);
                    c = angle < 14f ? ChipEdgeWhite : color;
                }
                // The inner edge of the rim and a hairline round the outside, as the design's inset shadow.
                c = Mix(c, Color.black, Mathf.Clamp01(1f - Mathf.Abs(dist - 0.645f) * r) * 0.25f);
                c = Mix(c, Color.black, Mathf.Clamp01((dist - 0.97f) * 30f) * 0.25f);
                // The moulded rim is lit from the top left; the face, which carries the figure, stays flat.
                var lit = dist > 0.64f ? -(dx + dy) / (dist * r * 1.4142f) * Mathf.Sin(Mathf.InverseLerp(0.64f, 1f, dist) * Mathf.PI) : 0f;
                c = lit > 0f ? Mix(c, Color.white, lit * 0.28f) : Mix(c, Color.black, -lit * 0.28f);
                return WithA(c, cover);
            }, 2);
        }

        /// <summary>
        /// A stack of <paramref name="count"/> chips seen from the side, <paramref name="diameter"/> units wide: ridged
        /// coloured slices with white edge marks, shaded at the sides, under an elliptical top face.
        /// </summary>
        public static Sprite ChipStack(Color color, int count, float diameter)
        {
            count = Mathf.Clamp(count, 1, 12);
            const float slice = 4f;
            var capHalf = diameter * 0.18f;
            var w = Mathf.CeilToInt(diameter * FixtureTexels);
            var h = Mathf.CeilToInt((count * slice + 2f * capHalf) * FixtureTexels);
            var key = $"stack{ColorUtility.ToHtmlStringRGB(color)}x{count}@{diameter:0}";
            return Bake(key, w, h, (px, py) =>
            {
                var u = px / FixtureTexels;           // units across
                var v = py / FixtureTexels;           // units down
                var rx = diameter / 2f;
                var nx = (u - rx) / rx;               // -1..1 across the chip
                var bodyTop = capHalf;
                var bodyBottom = capHalf + count * slice;
                // The bottom is the lower half of an ellipse, like the cap.
                var bottomEdge = bodyBottom + capHalf * Mathf.Sqrt(Mathf.Max(0f, 1f - nx * nx));
                Color c = Color.clear;
                if (v >= bodyTop && v <= bottomEdge && Mathf.Abs(nx) <= 1f)
                {
                    var across = u / diameter;
                    var mark = (across > 0.16f && across < 0.26f) || (across > 0.74f && across < 0.84f);
                    c = mark ? ChipEdgeWhite : color;
                    if (Mathf.Repeat(v - bodyTop, slice) > slice * 0.8f) c = Mix(c, Color.black, 0.4f);
                    var shade = across < 0.3f ? (0.3f - across) / 0.3f * 0.35f : across > 0.65f ? (across - 0.65f) / 0.35f * 0.4f : 0f;
                    c = WithA(Mix(c, Color.black, shade), 1f);
                }
                // The top face: an ellipse with the chip's ring.
                var ey = (v - capHalf) / capHalf;
                var e = nx * nx + ey * ey;
                if (e <= 1f)
                {
                    var rr = Mathf.Sqrt(e);
                    var spot = rr > 0.72f && Mathf.Repeat(Mathf.Atan2(ey, nx) * Mathf.Rad2Deg + 14f, 60f) < 22f;
                    var top = spot || (rr >= 0.44f && rr < 0.53f) ? ChipEdgeWhite : color;
                    top = Mix(top, Color.white, Mathf.Clamp01(-ey) * 0.14f);
                    top = Mix(top, Color.black, Mathf.Clamp01((rr - 0.92f) * 12f) * 0.3f);
                    c = WithA(top, 1f);
                }
                return c;
            }, 3);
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
                // Half the line and its soft edge stay inside the texture, or the ring is cut flat at its sides.
                var rx = w / 2f - line * FixtureTexels / 2f - 1f;
                var ry = h / 2f - line * FixtureTexels / 2f - 1f;
                var dx = (px - w / 2f) / rx;
                var dy = (py - h / 2f) / ry;
                var k = Mathf.Sqrt(dx * dx + dy * dy);
                // Distance from the ellipse in texels: how far k is off, over how fast it changes here. Even all the way round.
                var slope = Mathf.Sqrt(dx * dx / (rx * rx) + dy * dy / (ry * ry)) / Mathf.Max(k, 1e-3f);
                var d = Mathf.Abs(k - 1f) / Mathf.Max(slope, 1e-5f);
                var cover = Mathf.Clamp01(line * FixtureTexels / 2f - d + 0.5f);
                if (dashed && Mathf.Repeat(Mathf.Atan2(dy, dx) * Mathf.Rad2Deg + 180f, 20f) > 11f) cover = 0f;
                return new Color(1f, 1f, 1f, cover);
            });
        }

        /// <summary>A soft round glow, white at the centre fading to nothing; tint it (the acting seat, a blackjack).</summary>
        public static Texture2D Glow() => RadialCircular("seatGlow", 64, 64, Vector2.zero, 0.5f,
            new[] { Color.white, new Color(1f, 1f, 1f, 0.35f), new Color(1f, 1f, 1f, 0f) }, new[] { 0f, 0.4f, 1f });
    }
}
