using System;
using Blackjack.Game.Services;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// The one-time acceptance of the Terms of Service and Privacy Policy, worldwide. A fresh install accepts on the welcome screen
    /// (<see cref="AcceptOnEntry"/>); a player who is already past that screen without having accepted gets the ACCEPT screen
    /// (<see cref="AppRoot.ShowAccept"/>). Either way the ad and consent SDK (and so Google's consent form in the EEA, UK and
    /// Switzerland) waits for the acceptance. Accepted once is accepted for good (PlayerPrefs).
    /// </summary>
    public static class AcceptScreen
    {
        private const string Pref = "termsAcceptedV1";

        // shortcut: the site has no separate Terms page, so both links open the privacy policy; point Terms at its own page when one exists.
        public const string TermsUrl = "https://blackjack21-v2.web.app/privacy-policy.html";
        public const string PrivacyUrl = "https://blackjack21-v2.web.app/privacy-policy.html";

        public static bool Required => PlayerPrefs.GetInt(Pref, 0) == 0;

        private static Action _onEntry;

        /// <summary>
        /// A fresh install skips this screen: the welcome screen's consent line sits under Play now and Continue with Google,
        /// so tapping either is the acceptance (<see cref="AcceptNow"/>). <paramref name="accepted"/> runs on that tap.
        /// </summary>
        public static void AcceptOnEntry(Action accepted) => _onEntry = accepted;

        /// <summary>Records the acceptance made on the welcome screen and starts what was waiting for it; once only.</summary>
        public static void AcceptNow()
        {
            if (_onEntry == null) return;
            PlayerPrefs.SetInt(Pref, 1);
            PlayerPrefs.Save();
            var accepted = _onEntry;
            _onEntry = null;
            accepted();
        }

        public static void Build(RectTransform parent, GameController g, Action accepted)
        {
            // Without these the funnel cannot show who stops here.
            g.Services.Analytics?.LogEvent(AnalyticsEvent.TermsShown);
            var root = Ui.Node("Accept", parent).Fill();
            var table = Ui.Box(root, Theme.ShellBlack, 0, "Table");
            table.rectTransform.Fill();
            table.raycastTarget = true; // swallows every tap behind the screen
            W.Raw(root, Gfx.PageGlow(), "PageGlow").rectTransform.Fill();

            var col = Ui.VStack(root, 0, Ui.Pad(Theme.Xl, Theme.Xxl), TextAnchor.MiddleCenter, true, "Column").Fill();
            Ui.Text(col, "Blackjack <color=#" + ColorUtility.ToHtmlStringRGB(Theme.Gold) + ">21</color>", Type.Display, Theme.TextPrimary,
                TextAlignmentOptions.Center, false);
            Ui.Text(col, "BIG CARDS", Type.Title.WithTracking(1), Theme.TextPrimary, TextAlignmentOptions.Center, false);
            Ui.Spacer(col, Theme.Space48);

            var card = W.Tile(col, Theme.PageLit, Theme.TileFoot, Ui.Pad(Theme.Xl, Theme.Space48, Theme.Xl, Theme.Xl), 0, Theme.Gold, "Modal");
            card.GetComponent<UnityEngine.UI.VerticalLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
            W.Ribbon((RectTransform)card.parent, Loc.Or("acceptTitle", "READY TO PLAY?"));

            void Open(string id) => g.Services.Platform?.OpenUrl(id == "terms" ? TermsUrl : PrivacyUrl);
            var words = Loc.Or("acceptBody",
                "By tapping ACCEPT, you agree to our [Terms of Service] and acknowledge that our [Privacy Policy] applies.");
            if (Loc.IsRtl)
            {
                // Tagged text cannot be put in right-to-left order (UiText.Reorders), so the links go under a plain sentence.
                Ui.Text(card, words.Replace("[", "").Replace("]", ""), Type.Body, Theme.TextPrimary, TextAlignmentOptions.Center, true, 6);
                var links = Ui.HStack(card, Theme.Sm, null, TextAnchor.MiddleCenter, false);
                W.TextLink(links, Loc.T("terms"), () => Open("terms"));
                W.TextLink(links, Loc.T("privacy"), () => Open("privacy"));
            }
            else
            {
                var body = Ui.Text(card, Links(words), Type.Body, Theme.TextPrimary, TextAlignmentOptions.Center, true, 6);
                body.raycastTarget = true;
                body.gameObject.AddComponent<LinkTap>().Init(body, Open);
            }

            Ui.Spacer(card, Theme.Xxxl);
            W.GoldButton(card, Loc.Or("acceptButton", "ACCEPT"), () =>
            {
                PlayerPrefs.SetInt(Pref, 1);
                PlayerPrefs.Save();
                g.Services.Analytics?.LogEvent(AnalyticsEvent.TermsAccepted);
                accepted();
            }, 20, 0, 24);
            Ui.Spacer(card, Theme.Md);
            Ui.Text(card, Loc.Or("acceptTip", "Tip: Stand on 17 or higher."), Type.BodySm, Theme.TextMuted, TextAlignmentOptions.Center, true);
        }

        // "[a] ... [b]" becomes gold underlined links, the first for the Terms and the second for the Privacy Policy.
        private static string Links(string text)
        {
            var n = 0;
            var hex = ColorUtility.ToHtmlStringRGB(Theme.Gold);
            return Regex.Replace(text, @"\[(.+?)\]", m => $"<link=\"{(n++ == 0 ? "terms" : "privacy")}\"><u><color=#{hex}>{m.Groups[1].Value}</color></u></link>");
        }

        private sealed class LinkTap : MonoBehaviour, IPointerClickHandler
        {
            private TMP_Text _text;
            private Action<string> _open;
            public void Init(TMP_Text text, Action<string> open) { _text = text; _open = open; }

            public void OnPointerClick(PointerEventData e)
            {
                var canvas = _text.canvas;
                var cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
                var i = TMP_TextUtilities.FindIntersectingLink(_text, e.position, cam);
                if (i >= 0) _open(_text.textInfo.linkInfo[i].GetLinkID());
            }
        }
    }
}
