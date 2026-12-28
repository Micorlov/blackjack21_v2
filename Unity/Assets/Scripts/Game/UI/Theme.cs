using UnityEngine;

namespace Blackjack.Game.UI
{
    /// <summary>Design tokens of the "Private room" look, shared with the poker and blackjack trainers.</summary>
    public static class Theme
    {
        public static Color Hex(uint argb)
        {
            var a = ((argb >> 24) & 0xFF) / 255f;
            var r = ((argb >> 16) & 0xFF) / 255f;
            var g = ((argb >> 8) & 0xFF) / 255f;
            var b = (argb & 0xFF) / 255f;
            return new Color(r, g, b, a);
        }

        public static Color WithAlpha(this Color c, float alpha) => new Color(c.r, c.g, c.b, alpha);

        // Shell / backgrounds: the private room. Near-black with a breath of plum, and cards one step lighter.
        public static readonly Color ShellBlack = Hex(0xFF0D0B0E);
        public static readonly Color Surface = Hex(0xFF141114);
        public static readonly Color Panel = Hex(0xFF19161A);
        public static readonly Color NavSurface = Hex(0xFF141114);
        public static readonly Color Border = Hex(0xFF2A252B);
        /// <summary>The well a bar or a switch runs in.</summary>
        public static readonly Color Well = Hex(0xFF332D35);
        /// <summary>A keyline that must read as a boundary: 3:1 or more against Panel and Surface.</summary>
        public static readonly Color BorderStrong = Hex(0xFF857A83);

        // Buttons: gold is the next step, dark wood everything else, white the equal choice beside a gold one.
        public static readonly Color GoldTop = Hex(0xFFFFC96B);
        public static readonly Color GoldBottom = Hex(0xFFFFAF38);
        public static readonly Color DarkButton = Hex(0xFF2A252B);
        public static readonly Color DarkButtonTop = Hex(0xFF3A343C);
        public static readonly Color LightTop = Hex(0xFFFFFFFF);
        public static readonly Color LightBottom = Hex(0xFFECE5DF);

        /// <summary>Green is the way to a table and nothing else: the Play buttons and a finished bar.</summary>
        public static readonly Color PlayTop = Hex(0xFF1B9249);
        public static readonly Color PlayBottom = Hex(0xFF0A6A30);
        public static readonly Color PlayLip = Hex(0xFF053D1B);

        // The lips the moulded buttons stand on.
        public static readonly Color GoldLip = Hex(0xFFA86410);
        public static readonly Color LightLip = Hex(0xFFA79C95);
        public static readonly Color DarkLip = Hex(0xFF171318);

        // Menu pages: wine-red light from above, and the crimson of ribbons and prizes.
        public static readonly Color PageLit = Hex(0xFF4A1530);
        public static readonly Color PageMid = Hex(0xFF26101F);
        public static readonly Color RibbonTop = Hex(0xFFC22339);
        public static readonly Color RibbonFoot = Hex(0xFF7D1020);
        public static readonly Color TileTop = Hex(0xFF3D2536);
        public static readonly Color TileFoot = Hex(0xFF231620);
        public static readonly Color NightTop = Hex(0xFF4B3392);
        public static readonly Color NightFoot = Hex(0xFF251752);
        public static readonly Color SeaTop = Hex(0xFF1F5080);
        public static readonly Color SeaFoot = Hex(0xFF0E2747);
        public static readonly Color BarTrack = Hex(0xFF0D0B0E);

        // Text
        public static readonly Color TextPrimary = Hex(0xFFFFFFFF);
        public static readonly Color TextMuted = Hex(0xFFBDB3B8);
        public static readonly Color TextFaint = Hex(0xFFA0959B);

        // Gold accent
        public static readonly Color GoldLight = Hex(0xFFFFC96B);
        public static readonly Color Gold = Hex(0xFFFFB84D);
        public static readonly Color GoldDark = Hex(0xFFD98F1F);
        public static readonly Color GoldSoft = Hex(0xFF3A2A12);
        public static readonly Color GoldInk = Hex(0xFF241500);

        // Results
        public static readonly Color Win = Hex(0xFF5BD6A0);
        public static readonly Color Lose = Hex(0xFFFF6B73);
        public static readonly Color Push = Hex(0xFFBDB3B8);

        // Text straight on the cloth needs lighter tones than on the dark shell to keep 4.5:1 under the lamp.
        public static readonly Color TextMutedOnFelt = Hex(0xFFE4DFE1);
        public static readonly Color GoldOnFelt = Hex(0xFFFFE6B5);
        public static readonly Color WinOnFelt = Hex(0xFFB8F2D6);
        public static readonly Color LoseOnFelt = Hex(0xFFFFE2E2);

        // Cards
        public static readonly Color CardFaceTop = Hex(0xFFFFFDF8);
        public static readonly Color CardFaceBottom = Hex(0xFFF0E9D9);
        public static readonly Color CardRed = Hex(0xFFA10B29);
        public static readonly Color CardBlack = Hex(0xFF09192D);

        // Maya's table: the navy city room, its green cloth and brass, and the inks printed on them.
        public static readonly Color Felt = Hex(0xFF175943);
        public static readonly Color FeltDark = Hex(0xFF0E3B2E);
        public static readonly Color FeltDarkest = Hex(0xFF0A2018);
        public static readonly Color Room = Hex(0xFF102943);
        public static readonly Color RoomDeep = Hex(0xFF071221);
        public static readonly Color Ivory = Hex(0xFFF7FAFF);
        public static readonly Color TextLabel = Hex(0xFFC2D5EB);
        public static readonly Color TextBody = Hex(0xFFDCE9F8);
        public static readonly Color TextFaintOnFelt = Hex(0xFFCBD4CD);
        public static readonly Color TextFaintOnPanel = Hex(0xFFB9C6BD);
        public static readonly Color WinLight = Hex(0xFF9FE6C9);
        public static readonly Color LoseLight = Hex(0xFFF2B0A5);
        public static readonly Color LoseSoft = Hex(0xFFE39084);
        public static readonly Color LoseOnPanel = Hex(0xFFFF9C8C);
        public static readonly Color PushOnFelt = Hex(0xFFC4C0B4);
        public static readonly Color DiamondBlue = Hex(0xFF1553A2);
        public static readonly Color ClubGreen = Hex(0xFF006444);
        public static readonly Color Wood = Hex(0xFF8A5530);
        public static readonly Color WoodDark = Hex(0xFF4A2812);
        public static readonly Color Leather = Hex(0xFF6A321A);
        public static readonly Color LeatherDark = Hex(0xFF3A1609);
        public static readonly Color Stitch = Hex(0xFFF0D2AA);
        public static readonly Color Brass = Hex(0xFFCDA65A);
        public static readonly Color BrassLight = Hex(0xFFF2DCA0);
        public static readonly Color FeltPrint = Hex(0xFFFFDD90);
        public static readonly Color PillInk = Hex(0xFF1A1206);
        public static readonly Color Silver = Hex(0xFF9FB8C9);
        public static readonly Color ChipOrange = Hex(0xFFD9731E);

        public static readonly Color Scrim = Hex(0xFF0D0B0E);

        /// <summary>Google's own blue, only on the Google sign-in button, at the shade that keeps 4.5:1 on white.</summary>
        public static readonly Color GoogleBlue = Hex(0xFF1967D2);

        /// <summary>A room's cloth: under the lamp, away from it, and at the rail.</summary>
        public readonly struct Cloth
        {
            public readonly Color Lit, Mid, Dark;
            public Cloth(uint lit, uint mid, uint dark) { Lit = Hex(lit); Mid = Hex(mid); Dark = Hex(dark); }
        }

        private static readonly Cloth Green = new Cloth(0xFF175C43, 0xFF135540, 0xFF0A3226);
        private static readonly Cloth Midnight = new Cloth(0xFF1F5080, 0xFF143A66, 0xFF0A1F3D);
        private static readonly Cloth Burgundy = new Cloth(0xFF8C263D, 0xFF601528, 0xFF360A17);

        private static readonly Cloth Plum = new Cloth(0xFF5C3282, 0xFF422161, 0xFF251138);
        private static readonly Cloth Onyx = new Cloth(0xFF46403A, 0xFF2E2A27, 0xFF171514);
        private static readonly Cloth Teal = new Cloth(0xFF12606C, 0xFF0D4752, 0xFF072931);
        private static readonly Cloth Royal = new Cloth(0xFF343F96, 0xFF232C6C, 0xFF11173B);

        /// <summary>The cloth of a room or an event, by its table key: green where everybody starts, richer further in.</summary>
        public static Cloth ClothOf(string tableKey) => tableKey switch
        {
            "silver" or "headsup" => Midnight,
            "vip" or "streak" or "highhand" => Burgundy,
            "club" or "duel" => Plum,
            "gold" or "double" => Onyx,
            "diamond" or "sprint" or "showdown" => Teal,
            "penthouse" or "grand" => Royal,
            _ => Green,
        };

        // Casino chip colours, by denomination.
        public static readonly Color ChipGreen = Hex(0xFF1F7A54);
        public static readonly Color ChipBlue = Hex(0xFF2F62C9);
        public static readonly Color ChipBlack = Hex(0xFF2D2A30);
        public static readonly Color ChipPurple = Hex(0xFF6B3FA0);
        public static readonly Color ChipYellow = Hex(0xFFE0A030);
        public static readonly Color ChipRed = Hex(0xFFC8283A);
        public static readonly Color ChipTeal = Hex(0xFF0F6F7C);
        public static readonly Color ChipIvory = Hex(0xFFD9D2C4);

        public static Color ChipColor(int denomination) => denomination switch
        {
            25 => ChipGreen,
            50 => ChipBlue,
            100 => ChipBlack,
            500 => ChipPurple,
            1000 => ChipYellow,
            10000 => ChipTeal,
            25000 => ChipIvory,
            _ => ChipRed,
        };

        /// <summary>White or ink, whichever reads better on <paramref name="background"/> (a chip, an avatar).</summary>
        public static Color InkOn(Color background)
        {
            var bg = new Blackjack.Core.Rgba(background.r, background.g, background.b);
            var light = Blackjack.Core.Contrast.Ratio(new Blackjack.Core.Rgba(TextPrimary.r, TextPrimary.g, TextPrimary.b), bg);
            var dark = Blackjack.Core.Contrast.Ratio(new Blackjack.Core.Rgba(GoldInk.r, GoldInk.g, GoldInk.b), bg);
            return light >= dark ? TextPrimary : GoldInk;
        }

        public static readonly Color[] SeatColors =
        {
            Hex(0xFFC86A9E), Hex(0xFF5BD6A0), Hex(0xFFA8C8FF), Hex(0xFFFFB84D),
        };

        // Deep enough (or light enough) that an initial in white or ink keeps 4.5:1 on every one. Saved by value, so an
        // avatar chosen before keeps its own colour; the picker marks it only when it is one of these.
        public static readonly Color[] AvatarSwatches =
        {
            Hex(0xFF17654B), Hex(0xFFDCBF7A), Hex(0xFFB23A2E), Hex(0xFF2F6688), Hex(0xFF6E4F9C), Hex(0xFF4FAE8E),
        };

        /// <summary>The avatar colour for a saved ARGB value; 0 (never chosen) is the first swatch.</summary>
        public static Color AvatarColorOf(int argb) => argb == 0 ? AvatarSwatches[0] : Hex(unchecked((uint)argb));

        public static int ToArgb(Color c) =>
            unchecked((int)(((uint)Mathf.RoundToInt(c.a * 255) << 24) | ((uint)Mathf.RoundToInt(c.r * 255) << 16)
                            | ((uint)Mathf.RoundToInt(c.g * 255) << 8) | (uint)Mathf.RoundToInt(c.b * 255)));

        public static Color Medal(int rank) => rank switch
        {
            1 => Gold,
            2 => Hex(0xFFC7CCC9),
            3 => Hex(0xFFC98A4B),
            _ => Border,
        };

        // Spacing / radius
        public const float Xxs = 2, Xs = 4, Sm = 8, Md = 12, Lg = 16, Xl = 20, Xxl = 24, Xxxl = 32, Space48 = 48;
        public const float RadiusSm = 8, RadiusMd = 12, RadiusLg = 16, RadiusXl = 20, RadiusXxl = 24, RadiusPill = 999;
        public const float MinTarget = 48;
    }
}
