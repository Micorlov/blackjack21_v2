using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The table's controls: its gold, white, wood and glass buttons, and its outline pills.</summary>
    public static partial class W
    {
        /// <summary>The finish of a table button.</summary>
        public enum Finish
        {
            /// <summary>Gold with dark ink: the move the table is waiting for (HIT, DEAL).</summary>
            Gold,
            /// <summary>White with dark ink: the equal choice beside a gold one (STAND).</summary>
            Light,
            /// <summary>Dark wood with white: the quieter moves (CLEAR, DOUBLE, SPLIT).</summary>
            Wood,
            /// <summary>Dark wood with the loss colour: a move that gives something up (SURRENDER).</summary>
            Loss,
        }

        public const float SeatButtonTall = 60f;
        public const float SeatButtonShort = 52f;

        /// <summary>
        /// A table button: <paramref name="label"/> in caps (as <c>en.json</c> writes it) with an optional
        /// <paramref name="sub"/> line under it.
        /// </summary>
        public static RectTransform SeatButton(Transform parent, string label, string sub, Finish finish, Action onClick,
            bool enabled = true, float height = SeatButtonTall, string name = "SeatButton")
        {
            var (top, foot, ink) = finish switch
            {
                Finish.Gold => (Theme.GoldTop, Theme.GoldBottom, Theme.GoldInk),
                Finish.Light => (Theme.LightTop, Theme.LightBottom, Theme.GoldInk),
                Finish.Wood => (Theme.DarkButtonTop, Theme.DarkButton, Theme.TextPrimary),
                _ => (Theme.DarkButtonTop, Theme.DarkButton, Theme.Lose),
            };

            var root = Ui.Node(name, parent);
            root.Size(null, height);
            var face = Ui.Box(root, foot, Theme.RadiusLg, "Face");
            face.rectTransform.IgnoreLayout();
            face.rectTransform.Fill();
            face.gameObject.AddComponent<FaceLight>().Top = top;

            var text = Ui.VStack(face.transform, 0, null, TextAnchor.MiddleCenter, false, "Label");
            text.Fill(Theme.Xs, 0, Theme.Xs, 0);
            Ui.Text(text, label, new TextStyle(height >= SeatButtonTall ? 20f : 15f, FontKind.Bold), ink, TextAlignmentOptions.Center, false).Shrink();
            if (!string.IsNullOrEmpty(sub))
                Ui.Text(text, sub, Type.Caption.WithFont(FontKind.Text), ink, TextAlignmentOptions.Center, false).Shrink();

            var p = root.MakePressable(onClick);
            p.Interactable = enabled;
            return root;
        }

        /// <summary>A rounded outline pill at least 48 tall: ALL IN, the quick-chat chips.</summary>
        public static RectTransform OutlineChip(Transform parent, string label, Action onClick, Color border, Color fill, Color ink,
            float fontSize = 14f, FontKind font = FontKind.Bold, float minWidth = 0f, bool enabled = true)
        {
            var card = Ui.Card(parent, fill, Theme.RadiusPill, border, 1, Ui.Pad(Theme.Lg, 0), 0, false, "Chip");
            var shell = (RectTransform)card.parent;
            shell.MinSize(minWidth > 0 ? minWidth : (float?)null, Theme.MinTarget);
            card.MinSize(null, Theme.MinTarget - 2f);
            card.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            shell.Ensure<ControlBorder>();
            Ui.Text(card, label, new TextStyle(fontSize, font), ink, TextAlignmentOptions.Center, false);
            var p = shell.MakePressable(onClick);
            p.Interactable = enabled;
            shell.GetComponent<Image>().raycastTarget = true;
            return shell;
        }
    }
}
