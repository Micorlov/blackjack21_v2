using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>Both reporting choices start a guest game.</summary>
    public sealed class OnboardingScreen : ScreenView
    {
        private MayaStage _stage;
        private Dyn _body;
        private RectTransform _host;
        private ScrollRect _scroll;
        private RectTransform _welcome;
        private float _greetAt = -1;
        private bool _greeted;

        public OnboardingScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.Node("Onboarding", parent).Fill();
            Ui.Box(Root, Theme.ShellBlack, 0, "Background").rectTransform.Fill();
            _welcome = Ui.Node("Welcome", Root).PinTop(224);
            _stage = MayaStage.Build(_welcome, G, false);
            var scroll = W.Scroll(Root, Ui.Pad(28, 24, 28, 12), 0, true, false, out var sr);
            scroll.Fill(0, 224);
            _scroll = sr;
            _host = Ui.VStack(sr.content, 0, null, TextAnchor.LowerCenter, true, "Body");
            _body = new Dyn(_host);
        }

        public override void Tick()
        {
            // Maya takes the room the column leaves; the reports question makes it taller.
            var stage = Mathf.Clamp(Root.rect.height - (G.OnlineFeatures ? 440f : 340f), 224f, 420f);
            _welcome.PinTop(stage);
            ((RectTransform)_scroll.transform).Fill(0, stage);
            _stage.Layout(Root.rect.width, stage);
            // She greets once the screen has settled.
            if (_greetAt < 0) _greetAt = Time.unscaledTime + 0.8f;
            else if (!_greeted && Time.unscaledTime >= _greetAt) { _greeted = true; _stage.Tell("hostHello", "hostSeat"); }
            // Centre the column on tall screens; it scrolls instead when the viewport is short.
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

            void Enter(bool allow) { AcceptScreen.AcceptNow(); G.PlayNow(allow); }
            // The offline build has no reports to ask about.
            if (G.OnlineFeatures) BuildReportsChoice(host, Enter, 300);
            else W.GoldButton(host, Loc.T("playNow"), () => Enter(false)).Size(300);
            Ui.Spacer(host, Theme.Lg);
            VoiceToggle(host, s.VoiceOn).Size(300);
            Ui.Spacer(host, Theme.Sm);

            var consent = Ui.Text(host, Loc.Or("consentLine", "By continuing you agree to the Terms & Privacy Policy."), 13,
                Theme.TextPrimary.WithAlpha(0.7f), FontKind.Text, TextAlignmentOptions.Top, true);
            consent.rectTransform.Size(300);
            var links = Ui.HStack(host, Theme.Sm, null, TextAnchor.MiddleCenter, false);
            W.TextLink(links, Loc.T("terms"), () => LegalPage.Show(Overlays, LegalContent.Terms), Theme.Gold, 14);
            W.TextLink(links, Loc.T("privacy"), () => LegalPage.Show(Overlays, LegalContent.Privacy), Theme.Gold, 14);
        }

        public static void ShowReportsChoice(Overlays overlays, GameController g)
        {
            var allow = false;
            overlays.Dialog((card, close) => BuildReportsChoice(card, choice => { allow = choice; close(); }),
                onClose: () => g.SetAnalytics(allow));
        }

        private static void BuildReportsChoice(RectTransform host, System.Action<bool> choose, float? width = null)
        {
            Ui.Text(host, Loc.T("analyticsAskTitle"), Type.Title, Theme.TextPrimary, TextAlignmentOptions.Center, true)
                .rectTransform.Size(width);
            Ui.Spacer(host, Theme.Sm);
            Ui.Text(host, Loc.T("analyticsAskBody"), Type.Body, Theme.TextMuted, TextAlignmentOptions.Center, true)
                .rectTransform.Size(width);
            Ui.Spacer(host, Theme.Lg);
            W.GoldButton(host, Loc.T("analyticsAllow"), () => choose(true)).Size(width);
            Ui.Spacer(host, Theme.Md);
            W.WoodButton(host, Loc.T("analyticsNotNow"), () => choose(false)).Size(width);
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
                W.IconButton(head, W.BackIcon, close);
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
            }, report: "Legal");
        }
    }
}
