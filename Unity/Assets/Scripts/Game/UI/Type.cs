using UnityEngine;

namespace Blackjack.Game.UI
{
    /// <summary>A step of the type ramp: the size in canvas units, the face, and the tracking.</summary>
    public readonly struct TextStyle
    {
        public readonly float Size;
        public readonly FontKind Font;
        public readonly float Tracking;

        public TextStyle(float size, FontKind font, float tracking = 0f)
        {
            Size = size;
            Font = font;
            Tracking = tracking;
        }

        public TextStyle WithFont(FontKind font) => new TextStyle(Size, font, Tracking);
        public TextStyle WithTracking(float tracking) => new TextStyle(Size, Font, tracking);
    }

    /// <summary>
    /// The app's type ramp. Every size a screen uses is one of these; nothing is drawn below <see cref="Floor"/>
    /// on screen, which <c>RulesAudit</c> checks with the felt's scale included.
    /// </summary>
    public static class Type
    {
        /// <summary>The smallest size any character may have on screen, in canvas units.</summary>
        public const float Floor = 12f;

        // The condensed face runs large: a headline in it is about as wide as body text two thirds of its size.
        public static readonly TextStyle Display = new TextStyle(48, FontKind.Display);
        public static readonly TextStyle H1 = new TextStyle(36, FontKind.Display);
        public static readonly TextStyle H2 = new TextStyle(28, FontKind.Display);
        public static readonly TextStyle Title = new TextStyle(17, FontKind.Bold);

        /// <summary>Button captions: a title's size, written in caps in <c>en.json</c>.</summary>
        public static readonly TextStyle Button = new TextStyle(17, FontKind.Bold);

        public static readonly TextStyle Body = new TextStyle(15, FontKind.Text);
        public static readonly TextStyle BodySm = new TextStyle(13, FontKind.Text);
        public static readonly TextStyle Caption = new TextStyle(Floor, FontKind.Bold);

        /// <summary>The print on the felt ("Blackjack pays 3 to 2") and its second line.</summary>
        public static readonly TextStyle FeltPrint = new TextStyle(13, FontKind.Bold);
        public static readonly TextStyle FeltNote = new TextStyle(13, FontKind.Bold);

        /// <summary>From this size up a figure is set in the condensed headline face; below it that face is too thin to read.</summary>
        private const float DisplayFrom = 20f;

        /// <summary>Figures (chips, totals, timers), never below the floor.</summary>
        public static TextStyle Numeral(float size, bool bold = true) =>
            new TextStyle(Mathf.Max(Floor, size), size >= DisplayFrom ? FontKind.Display : bold ? FontKind.Bold : FontKind.Text);
    }
}
