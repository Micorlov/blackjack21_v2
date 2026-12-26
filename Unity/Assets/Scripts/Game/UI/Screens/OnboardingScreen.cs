using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The first screen: play now as a guest, or continue with Google. The voice switch is offered up front.</summary>
    public sealed class OnboardingScreen : ScreenView
    {
        private Dyn _body;
        private RectTransform _host;
        private ScrollRect _scroll;

        public OnboardingScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.Node("Onboarding", parent).Fill();
            var bg = Ui.Box(Root, Theme.ShellBlack, 0, "Background");
            bg.rectTransform.Fill();

            var photo = Ui.Node("Hero", Root);
            photo.anchorMin = new Vector2(0, 0.36f);
            photo.anchorMax = Vector2.one;
            photo.offsetMin = photo.offsetMax = Vector2.zero;
            W.HeroPhoto(photo);

            var scroll = W.Scroll(Root, Ui.Pad(28, 24, 28, 12), 0, true, false, out var sr);
            scroll.Fill();
            _scroll = sr;
            _host = Ui.VStack(sr.content, 0, null, TextAnchor.LowerCenter, true, "Body");
            _body = new Dyn(_host);
        }

        public override void Tick()
        {
            // The column stands at the foot of the screen, under the photo; it scrolls instead when the viewport is short.
            var viewport = _scroll.viewport.rect.height - 36f;
            if (viewport > 0) _host.Ensure<LayoutElement>().minHeight = viewport;
        }

        public override void Refresh(AppState s)
        {
            var sig = $"{s.VoiceOn}|{Loc.Code}";
            _body.Update(sig, host => BuildBody(host, s));
        }

        private void BuildBody(RectTransform host, AppState s)
        {
            host.gameObject.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.LowerCenter;
            host.gameObject.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;

            Ui.Text(host, "Blackjack 21", 60, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.Center, false);
            Ui.Spacer(host, Theme.Xs);
            var benefit = Ui.Text(host, Loc.T("welcomeBenefit"), 17, Theme.TextPrimary, FontKind.Text,
                TextAlignmentOptions.Top, true, 0, 18);
            benefit.rectTransform.Size(280);
            Ui.Spacer(host, Theme.Xxl);

            var playNow = W.PlayButton(host, Loc.T("playNow"), null, () => { AcceptScreen.AcceptNow(); G.PlayNow(); });
            playNow.Size(300);
            Ui.Spacer(host, 12);
            GoogleButton(host).Size(300);
            Ui.Spacer(host, 12);
            VoiceToggle(host, s.VoiceOn).Size(300);
            Ui.Spacer(host, Theme.Sm);

            var consent = Ui.Text(host, Loc.Or("consentLine", "By continuing you agree to the Terms & Privacy Policy."), 13,
                Theme.TextPrimary.WithAlpha(0.7f), FontKind.Text, TextAlignmentOptions.Top, true);
            consent.rectTransform.Size(300);
            var links = Ui.HStack(host, Theme.Sm, null, TextAnchor.MiddleCenter, false);
            W.TextLink(links, Loc.Or("terms", "Terms"), () => LegalPage.Show(Overlays, LegalContent.Terms), Theme.Gold, 14);
            W.TextLink(links, Loc.Or("privacy", "Privacy"), () => LegalPage.Show(Overlays, LegalContent.Privacy), Theme.Gold, 14);
        }

        private RectTransform GoogleButton(RectTransform host)
        {
            var card = Ui.Card(host, Color.white, Theme.RadiusLg, null, 0, Ui.Pad(0, Theme.Lg), 0, true, "Google");
            card.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            var row = Ui.HStack(card, 10, null, TextAnchor.MiddleCenter, false);
            var g = Ui.Box(row, Color.white, 0, "G");
            g.sprite = Sprites.Circle; g.type = Image.Type.Simple;
            g.rectTransform.Size(20, 20);
            Ui.Text(g.transform, "G", 15, Theme.GoogleBlue, FontKind.Bold, TextAlignmentOptions.Center, false).rectTransform.Fill();
            Ui.Text(row, Loc.T("continueGoogle"), 17, Theme.GoldInk, FontKind.Bold, TextAlignmentOptions.Center, false);
            card.MakePressable(() => { AcceptScreen.AcceptNow(); G.SignInGoogle(); });
            card.GetComponent<Image>().raycastTarget = true;
            return card;
        }

        private RectTransform VoiceToggle(RectTransform host, bool on)
        {
            var card = Ui.Card(host, Theme.Panel, Theme.RadiusLg, null, 0, Ui.Pad(Theme.Md, Theme.Sm, Theme.Sm, Theme.Sm), 0, true, "Voice");
            card.MinSize(null, Theme.MinTarget);
            var row = Ui.HStack(card, 10, null, TextAnchor.MiddleLeft, false);
            W.Icon(row, on ? "volume_up" : "volume_off", 20, on ? Theme.Gold : Theme.TextPrimary.WithAlpha(0.55f));
            var label = Ui.Text(row, Loc.T("voiceCalloutsLabel"), 15, Theme.TextPrimary.WithAlpha(on ? 0.95f : 0.6f), FontKind.Bold,
                TextAlignmentOptions.Left, true);
            label.rectTransform.FlexW();
            // The card is the target; the switch only shows the state.
            W.Switch(row, on, null);
            card.MakePressable(G.ToggleVoice);
            card.GetComponent<Image>().raycastTarget = true;
            return card;
        }
    }

    /// <summary>The Terms and Privacy pages, shown as full-screen overlays.</summary>
    public static class LegalPage
    {
        public static void Show(Overlays overlays, LegalDoc doc)
        {
            overlays.Page((safe, close) =>
            {
                var col = Ui.VStack(safe, 0, null, TextAnchor.UpperLeft, true, "Legal").Fill();
                var head = Ui.HStack(col, Theme.Md, Ui.Pad(Theme.Lg, Theme.Sm, Theme.Xl, Theme.Sm), TextAnchor.MiddleLeft, false);
                W.IconButton(head, "chevron_left", close);
                var title = Ui.Text(head, doc.Title, 36, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.Left, true);
                title.rectTransform.FlexW();

                var scrollRoot = W.Scroll(col, Ui.Pad(Theme.Xl, 0, Theme.Xl, Theme.Xxl), 0, true, false, out var sr);
                scrollRoot.Flex();
                Ui.Text(sr.content, doc.Updated, 12, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.TopLeft, true);
                Ui.Spacer(sr.content, Theme.Md);
                Ui.Text(sr.content, doc.Intro, 15, Theme.TextPrimary, FontKind.Text, TextAlignmentOptions.TopLeft, true, 0, 20);
                foreach (var section in doc.Sections)
                {
                    Ui.Spacer(sr.content, Theme.Xl);
                    Ui.Text(sr.content, section.Heading, 17, Theme.Gold, FontKind.Bold, TextAlignmentOptions.TopLeft, true);
                    Ui.Spacer(sr.content, Theme.Xs);
                    Ui.Text(sr.content, section.Body, 15, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.TopLeft, true, 0, 20);
                }
            });
        }
    }
}
