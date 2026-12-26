using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;

namespace Blackjack.Game.UI
{
    /// <summary>The longer lists behind the settings, a page each. Each one redraws itself while it is open.</summary>
    public static class SettingsPages
    {
        /// <summary>A page's bar: the way back and the page's name.</summary>
        public static void Head(RectTransform parent, string title, Action back)
        {
            var head = Ui.HStack(parent, Theme.Md, Ui.Pad(Theme.Lg, Theme.Sm), TextAnchor.MiddleLeft, false, "Head");
            W.IconButton(head, Loc.IsRtl ? "chevron_right" : "chevron_left", back);
            Ui.Text(head, title, Type.H1, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink().rectTransform.FlexW();
        }

        private static void Show(Overlays overlays, GameController g, string title, Action<RectTransform, AppState> build)
        {
            overlays.Page((safe, close) =>
            {
                var col = Ui.VStack(safe, 0, null, TextAnchor.UpperLeft, true, "Column").Fill();
                Head(col, title, close);
                var scroll = W.Scroll(col, Ui.Pad(Theme.Lg, Theme.Xs, Theme.Lg, Theme.Xxl), 0, true, false, out var sr);
                scroll.Flex();
                var body = Ui.VStack(sr.content, 0, null, TextAnchor.UpperLeft, true, "Body");
                if (g == null) build(body, null);
                else body.gameObject.AddComponent<LiveBody>().Watch(g, new Dyn(body), build);
            }, "SettingsPage");
        }

        /// <summary>Redraws a page when what it shows changes, for as long as it is open.</summary>
        private sealed class LiveBody : MonoBehaviour
        {
            private GameController _g;
            private Dyn _dyn;
            private Action<RectTransform, AppState> _build;

            public void Watch(GameController g, Dyn dyn, Action<RectTransform, AppState> build)
            {
                _g = g;
                _dyn = dyn;
                _build = build;
                _g.Changed += Redraw;
                Redraw(_g.State);
            }

            private void Redraw(AppState s) => _dyn.Update(
                $"{s.LanguageOverride}|{s.NotifSocial}{s.NotifLeaderboard}{s.NotifDaily}{s.AnalyticsOn}{_g.AnalyticsCollecting}{_g.AnalyticsUsesConsentForm}|{s.HeroUid}",
                host => _build(host, s));

            private void OnDestroy() { if (_g != null) _g.Changed -= Redraw; }
        }

        // ---- language -----------------------------------------------------------------------------------

        public static string LanguageName(string code) => code == null
            ? Loc.T("languageSystemDefault")
            : Loc.T("languageName" + char.ToUpperInvariant(code[0]) + code.Substring(1));

        public static void Language(GameController g, Overlays overlays) => Show(overlays, g, Loc.T("settingsSectionLanguage"), (host, s) =>
        {
            Fonts.EnsureAllScripts();
            Fonts.Prewarm(string.Concat(Loc.Supported.Select(LanguageName)));
            var codes = new List<string> { null };
            codes.AddRange(Loc.Supported);
            var panel = W.Tile(host, Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Lg, 0));
            for (var i = 0; i < codes.Count; i++)
            {
                var code = codes[i];
                if (i > 0) W.Divider(panel);
                var row = Ui.HStack(panel, Theme.Sm, Ui.Pad(0, Theme.Md), TextAnchor.MiddleLeft, false, "Language_" + (code ?? "system"));
                row.MinSize(null, Theme.MinTarget);
                Ui.Text(row, LanguageName(code), Type.Title, s.LanguageOverride == code ? Theme.Gold : Theme.TextPrimary, TextAlignmentOptions.Left, false).rectTransform.FlexW();
                if (s.LanguageOverride == code) W.Icon(row, "check", 24, Theme.Gold);
                row.MakePressable(() => g.SetLanguage(code));
            }
        });

        // ---- notifications ------------------------------------------------------------------------------

        public static void Notifications(GameController g, Overlays overlays) => Show(overlays, g, Loc.T("settingsSectionNotifications"), (host, s) =>
            SettingsScreen.Toggles(host,
                (Loc.T("notifSocialLabel"), s.NotifSocial, g.ToggleNotifSocial, Loc.T("notifSocialSublabel"), true),
                (Loc.T("notifLeaderboardLabel"), s.NotifLeaderboard, g.ToggleNotifLeaderboard, Loc.T("notifLeaderboardSublabel"), true),
                (Loc.T("notifDailyLabel"), s.NotifDaily, g.ToggleNotifDaily, Loc.T("notifDailySublabel"), true)));

        // ---- privacy and the account's data -------------------------------------------------------------

        public static void Privacy(GameController g, Overlays overlays) => Show(overlays, g, Loc.T("settingsSectionPrivacy"), (host, s) =>
        {
            // The only switch here that changes what leaves the device.
            var viaForm = g.AnalyticsUsesConsentForm;
            SettingsScreen.Toggles(host, (Loc.T("analyticsLabel"), g.AnalyticsCollecting,
                // Where Google's consent form applies the switch opens it, so there is one place to answer for ads and reports.
                viaForm ? (Action)g.Services.Ads.ShowPrivacyOptions : () => g.SetAnalytics(!s.AnalyticsOn),
                Loc.T(viaForm ? "analyticsSublabelForm" : "analyticsSublabel"),
                true));
            Ui.Spacer(host, Theme.Md);
            var rows = new List<(string, string, string, Action)>();
            if (g.Services.Ads.PrivacyOptionsRequired)
                rows.Add((Loc.T("privacyChoicesLabel"), Loc.T("privacyChoicesSublabel"), null, g.Services.Ads.ShowPrivacyOptions));
            if (!string.IsNullOrEmpty(s.HeroUid))
                rows.Add((Loc.T("accountIdLabel"), s.HeroUid, null, () => CopyAccountId(g, s.HeroUid)));
            rows.Add((Loc.T("deleteAccountLabel"), Loc.T("deleteAccountSublabel"), null, () => ConfirmDialog.Show(overlays, Loc.T("deleteAccountTitle"), Loc.T("deleteAccountBody"),
                Loc.T("deleteAccountConfirm"), () => g.DeleteAccountAndData(), null, true)));
            SettingsScreen.Links(host, null, rows.ToArray());
        });

        // The id the deletion-request page asks for when the game cannot be opened: the only thing that identifies this account.
        private static void CopyAccountId(GameController g, string uid)
        {
            g.Services.Platform.SetClipboard(uid);
            g.ShowToast(Loc.T("accountIdCopied"));
        }

        // ---- about --------------------------------------------------------------------------------------

        public static void About(Overlays overlays) => Show(overlays, null, Loc.T("settingsSectionAbout"), (host, _) =>
        {
            SettingsScreen.Links(host, (Loc.T("versionLabel"), Application.version),
                (Loc.T("termsOfServiceLabel"), Loc.T("termsOfServiceSublabel"), null, (Action)(() => LegalPage.Show(overlays, LegalContent.Terms))),
                (Loc.T("privacyPolicyLabel"), Loc.T("privacyPolicySublabel"), null, (Action)(() => LegalPage.Show(overlays, LegalContent.Privacy))));
            Ui.Spacer(host, Theme.Lg);
            Ui.Text(host, Loc.T("aiPortraits"), Type.BodySm, Theme.TextMuted);
        });
    }
}
