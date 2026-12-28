using System.Collections.Generic;
using System;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// The settings on one short page: the account, the switches a player reaches for, and a row into each longer list
    /// (<see cref="SettingsPages"/>: language, notifications, privacy, about).
    /// </summary>
    public sealed class SettingsScreen : ScreenView
    {
        private const string VideoPokerUrl =
            "https://play.google.com/store/apps/details?id=com.micorlov.videopoker&referrer=utm_source%3Dblackjack21";
        private const string MoreGamesUrl = "https://play.google.com/store/apps/developer?id=Orlov+Games";

        private Dyn _body;

        public SettingsScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.VStack(parent, 0, null, TextAnchor.UpperLeft, true, "Settings").Fill();
            SettingsPages.Head(Root, Loc.T("settingsTitle"), G.GoLobby);
            var scroll = W.Scroll(Root, Ui.Pad(Theme.Lg, Theme.Xs, Theme.Lg, Theme.Xxl), 0, true, false, out var sr);
            scroll.Flex();
            _body = new Dyn(Ui.VStack(sr.content, 0, null, TextAnchor.UpperLeft, true, "Body"));
        }

        public override void Refresh(AppState s)
        {
            var sig = $"{s.SignedIn}|{s.DisplayName}|{s.AvatarColor}|{s.Meta.Level}|{s.LanguageOverride}|{s.HapticsOn}{s.SoundOn}{s.VoiceOn}{s.Club.Coach}{s.FourColorDeck}{s.TurnTimerOn}{s.Round.ComebackOn}|{Loc.Code}";
            _body.Update(sig, host => Build(host, s));
        }

        private void Build(RectTransform host, AppState s)
        {
            Account(host, s);
            Ui.Spacer(host, Theme.Md);

            Toggles(host,
                (Loc.T("soundEffectsLabel"), s.SoundOn, G.ToggleSound, null, true),
                (Loc.T("voiceCalloutsLabel"), s.VoiceOn, G.ToggleVoice, s.SoundOn ? null : Loc.T("voiceCalloutsDisabledReason"), s.SoundOn),
                (Loc.T("hapticsLabel"), s.HapticsOn, G.ToggleHaptics, null, true),
                (Loc.T("clubCoach"), s.Club.Coach, () => G.ChangeClub(c => c with { Coach = !c.Coach }), Loc.T("clubCoachNote"), true),
                (Loc.T("fourColorDeck"), s.FourColorDeck, G.ToggleFourColorDeck, Loc.T("fourColorHint"), true),
                (Loc.T("turnTimerLabel"), s.TurnTimerOn, G.ToggleTurnTimer, Loc.T("turnTimerSublabel"), true),
                (Loc.T("comebackLabel"), s.Round.ComebackOn, G.ToggleComeback, Loc.T("comebackSublabel"), true));
            Ui.Spacer(host, Theme.Md);

            var rows = new List<(string, string, string, Action)>
            {
                (Loc.T("settingsSectionLanguage"), SettingsPages.LanguageName(s.LanguageOverride), null, (Action)(() => SettingsPages.Language(G, Overlays))),
                (Loc.T("settingsSectionNotifications"), null, null, (Action)(() => SettingsPages.Notifications(G, Overlays))),
                (Loc.T("settingsSectionPrivacy"), null, null, (Action)(() => SettingsPages.Privacy(G, Overlays))),
                (Loc.T("howToPlayLabel"), null, null, (Action)(() => HowToPlaySheet.Show(Overlays))),
                (Loc.T("replayTutorialLabel"), Loc.T("replayTutorialSublabel", ("count", Tutorial.Rounds)), null, (Action)G.RestartTutorial),
                (Loc.T("settingsSectionAbout"), null, null, (Action)(() => SettingsPages.About(Overlays))),
            };
            // Nothing to notify about or report without the online services.
            if (!G.OnlineFeatures) rows.RemoveAll(r => r.Item1 == Loc.T("settingsSectionNotifications") || r.Item1 == Loc.T("settingsSectionPrivacy"));
            Links(host, null, rows.ToArray());
            Ui.Spacer(host, Theme.Md);

#if !UNITY_IOS // Google Play links: these games have no App Store page.
            Links(host, null,
                (Loc.T("moreGamesVideoPokerLabel"), Loc.T("moreGamesVideoPokerSublabel"), "style", (Action)OpenVideoPoker),
                (Loc.T("moreGamesLabel"), Loc.T("moreGamesSublabel"), "style", (Action)OpenMoreGames));
#endif
        }

        private void OpenMoreGames()
        {
            if (!G.Services.Platform.OpenUrl(MoreGamesUrl)) G.ShowToast(Loc.T("moreGamesOpenFailed"));
        }

        private void OpenVideoPoker()
        {
            if (!G.Services.Platform.OpenUrl(VideoPokerUrl)) G.ShowToast(Loc.T("moreGamesOpenFailed"));
        }

        private void Account(RectTransform host, AppState s)
        {
            var panel = W.Tile(host, Theme.RibbonTop, Theme.RibbonFoot, Ui.Pad(Theme.Lg), Theme.Md, Theme.Gold, "Account");
            var row = Ui.HStack(panel, Theme.Md, null, TextAnchor.MiddleLeft, false);
            TopBar.LevelAvatar(row, s, 60);
            Ui.Text(row, s.DisplayName, Type.H2, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink().rectTransform.FlexW();
            // Signing out drops a signed-in player back to guest and leaves the live group: confirm first.
            if (s.SignedIn)
                W.LightButton(row, Loc.T("signOut"), () => ConfirmDialog.Show(Overlays, Loc.T("signOutConfirmTitle"), Loc.T("signOutConfirmMessage"), Loc.T("signOut"), G.SignOutUser, null, true));
            else if (G.OnlineFeatures) W.GoldButton(panel, Loc.T("signIn"), G.SignInGoogle);
            Ui.Text(panel, Loc.T("settingsSectionAvatarColor"), Type.BodySm, Theme.TextPrimary);
            AvatarColors(panel, s);
        }

        private void AvatarColors(RectTransform host, AppState s)
        {
            // Flexible gaps instead of a fixed 12: six 48-unit targets plus fixed gaps were wider than a 400-unit-wide phone.
            var row = Ui.HStack(host, 0, null, TextAnchor.MiddleLeft, false);
            var selected = Theme.AvatarColorOf(s.AvatarColor);
            foreach (var color in Theme.AvatarSwatches)
            {
                var c = color;
                if (row.childCount > 0) Ui.Spacer(row, 0, 1);
                var isSelected = Mathf.Approximately(c.r, selected.r) && Mathf.Approximately(c.g, selected.g) && Mathf.Approximately(c.b, selected.b);
                var ring = W.Dot(row, Theme.MinTarget, isSelected ? Theme.TextPrimary : Color.clear);
                var swatch = W.Dot(ring.transform, Theme.MinTarget - (isSelected ? 6 : 0), c);
                swatch.rectTransform.IgnoreLayout();
                swatch.rectTransform.PinCentre(Vector2.zero, new Vector2(Theme.MinTarget - (isSelected ? 6 : 0), Theme.MinTarget - (isSelected ? 6 : 0)));
                ring.rectTransform.MakePressable(() => G.SelectAvatarColor(Theme.ToArgb(c)));
                ring.raycastTarget = true;
            }
        }

        internal static void Toggles(RectTransform host, params (string label, bool on, Action toggle, string sub, bool enabled)[] rows)
        {
            var panel = W.Tile(host, Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Lg, 0));
            for (var i = 0; i < rows.Length; i++)
            {
                var r = rows[i];
                var row = Ui.HStack(panel, 12, Ui.Pad(0, 13), TextAnchor.MiddleLeft, false);
                var col = Ui.VStack(row, 2, null, TextAnchor.MiddleLeft, true);
                col.FlexW();
                Ui.Text(col, r.label, 17, Theme.TextPrimary, FontKind.Bold, TextAlignmentOptions.TopLeft, true);
                if (r.sub != null) Ui.Text(col, r.sub, 13, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.TopLeft, true, 0, 6);
                W.Switch(row, r.on, null, r.enabled);
                // The whole row is the switch's target: a 52x30 knob alone is too small to hit.
                row.MinSize(null, Theme.MinTarget);
                // Pressable adds its own clear hit image; adding an Image first would leave a white one behind.
                row.MakePressable(r.toggle).Interactable = r.enabled;
                // Dimming the whole row, so a disabled switch does not keep its gold and read as live.
                if (!r.enabled) row.Ensure<CanvasGroup>().alpha = 0.45f;
                if (i < rows.Length - 1) W.Divider(panel);
            }
        }

        internal static void Links(RectTransform host, (string label, string value)? info,
            params (string label, string sub, string icon, Action tap)[] rows)
        {
            var panel = W.Tile(host, Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Lg, 0));
            for (var i = 0; i < rows.Length; i++)
            {
                var r = rows[i];
                var row = Ui.HStack(panel, 12, Ui.Pad(0, 13), TextAnchor.MiddleLeft, false);
                row.MinSize(null, Theme.MinTarget);
                if (r.icon != null) W.Icon(row, r.icon, 22, Theme.Gold);
                var col = Ui.VStack(row, 2, null, TextAnchor.MiddleLeft, true);
                col.FlexW();
                Ui.Text(col, r.label, 17, Theme.TextPrimary, FontKind.Bold, TextAlignmentOptions.TopLeft, true);
                if (r.sub != null) Ui.Text(col, r.sub, 13, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.TopLeft, true, 0, 6);
                W.Icon(row, Loc.IsRtl ? "chevron_left" : "chevron_right", 22, Theme.TextFaint);
                row.MakePressable(r.tap);
                row.Ensure<FlatImage>();
                if (i < rows.Length - 1 || info.HasValue) W.Divider(panel);
            }
            if (info.HasValue)
            {
                var row = Ui.HStack(panel, 12, Ui.Pad(0, 13), TextAnchor.MiddleLeft, false);
                Ui.Text(row, info.Value.label, 17, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.Left, false).rectTransform.FlexW();
                Ui.Text(row, info.Value.value, 16, Theme.TextPrimary, FontKind.Text, TextAlignmentOptions.Right, false);
            }
        }
    }
}
