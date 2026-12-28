using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>Your group code and invite buttons, joining a group, and the live leaderboard once real friends are in.</summary>
    public sealed class FriendsScreen : ScreenView
    {
        private Dyn _body;
        private TMP_InputField _codeField;
        private string _lastSignature;

        public FriendsScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.Node("Friends", parent).Fill();
            var scroll = W.Scroll(Root, Ui.Pad(Theme.Lg, Theme.Md, Theme.Lg, Theme.Xxl), 0, true, false, out var sr);
            scroll.Fill();
            _body = new Dyn(Ui.VStack(sr.content, 0, null, TextAnchor.UpperLeft, true, "Body"));
        }

        public override void Refresh(AppState s)
        {
            // The code field keeps its own text while typing: only rebuild when something else changes.
            var own = $"{s.GroupCode}|{s.FriendsAreLive}|{s.LeaderboardPeriod}|{s.Round.Chips}|{s.HeroDailyPoints}|{s.HeroHourlyPoints}|{s.JoinedViaLink}|{Loc.Code}|";
            var sig = own + string.Join(",", s.Friends.Select(f => $"{f.Id}{f.Chips}{f.HourlyScore}{f.DailyScore}{f.Online}"));
            // A friend's new score would rebuild the field under the player's fingers; it can wait until they are done typing.
            if (sig != _lastSignature && _codeField != null && _codeField.isFocused && _lastSignature.StartsWith(own)) return;
            if (sig != _lastSignature)
            {
                _lastSignature = sig;
                _body.Invalidate();
            }
            _body.Update(sig, host => Build(host, s));
            // An external change (cleared after a join, pasted from the clipboard) is pushed into the field.
            if (_codeField != null && _codeField.text != s.FriendCodeInput) _codeField.SetTextWithoutNotify(s.FriendCodeInput);
        }

        private void Build(RectTransform host, AppState s)
        {
            W.PageHead(host, "friends", Loc.Or("navFriends", "Friends"));
            ClubPage.LiveLink(host, G, Overlays);
            Ui.Spacer(host, Theme.Sm);
            ClubPage.FriendsLink(host, G, Overlays);
            Ui.Spacer(host, Theme.Md);

            var panel = W.Tile(host, Theme.SeaTop, Theme.SeaFoot, Ui.Pad(Theme.Lg), 0, Theme.Gold, "Group");
            var top = Ui.HStack(panel, Theme.Md, null, TextAnchor.MiddleLeft, false);
            W.Art(top, "envelope", 72);
            var words = Ui.VStack(top, Theme.Xxs, null, TextAnchor.MiddleLeft, true);
            words.FlexW();
            Ui.Text(words, Loc.Or("friendsYourGroup", "Your friends group"), Type.Title, Theme.TextPrimary);
            if (s.GroupCode != null) Ui.Text(words, s.GroupCode, new TextStyle(36, FontKind.Display, 4f), Theme.GoldOnFelt, TextAlignmentOptions.Left, false);
            Ui.Text(words, s.GroupCode == null ? Loc.T("inviteSubtitle")
                    : Loc.Or("friendsLiveHint", "Friends who tap this link (or enter the code) appear live below."),
                Type.BodySm, Theme.TextMutedOnFelt);
            Ui.Spacer(panel, 14);
            W.GoldButton(panel, Loc.T("inviteButtonWhatsApp"), G.ShareInviteWhatsApp);
            Ui.Spacer(panel, 8);
            var row = Ui.HStack(panel, 8, null, TextAnchor.MiddleCenter, true);
            W.WoodButton(row, Loc.T("inviteButtonShare"), G.ShareInviteSheet, 12, 15).FlexW();
            W.WoodButton(row, Loc.T("inviteCopyLink"), G.CopyInviteLink, 12, 15).FlexW();

            Ui.Spacer(host, 14);
            W.SectionLabel(host, Loc.Or("friendsJoinGroup", "Join a friends group"));
            var join = W.Tile(host, Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Md), 0);
            var jrow = Ui.HStack(join, 8, null, TextAnchor.MiddleLeft, false);
            _codeField = W.Input(jrow, Loc.Or("groupCode", "Group code"), s.FriendCodeInput, 17, G.OnFriendCodeInput, InviteLink.CodeLength);
            ((RectTransform)_codeField.transform).FlexW();
            W.WoodButton(jrow, Loc.Or("join", "Join"), G.JoinGroupByCode, 15, 17, null, true).MinSize(Theme.MinTarget * 2, Theme.MinTarget);

            // The seeded practice bots are opponents, not people, so they are never listed as friends.
            if (s.FriendsAreLive)
            {
                Ui.Spacer(host, 14);
                W.SectionLabel(host, Loc.Or("leaderboard", "Leaderboard"));
                TabPills.Row(host,
                    (Loc.Or("lbHourly", "Hourly"), s.LeaderboardPeriod == LeaderboardPeriod.Hourly, () => G.SetLeaderboardPeriod(LeaderboardPeriod.Hourly)),
                    (Loc.Or("lbDaily", "Daily"), s.LeaderboardPeriod == LeaderboardPeriod.Daily, () => G.SetLeaderboardPeriod(LeaderboardPeriod.Daily)),
                    (Loc.Or("statsAllTime", "All time"), s.LeaderboardPeriod == LeaderboardPeriod.AllTime, () => G.SetLeaderboardPeriod(LeaderboardPeriod.AllTime)));
                Ui.Spacer(host, Theme.Md);
                foreach (var e in Leaderboard.Build(s)) LeaderboardRow(host, e);
                Ui.Spacer(host, 14);
                W.SectionLabel(host, Loc.Or("navFriends", "Friends"));
                var friends = DividedPanel(host);
                foreach (var f in s.Friends) FriendRow(friends, f);
            }
            else
            {
                Ui.Spacer(host, 14);
                W.SectionLabel(host, Loc.Or("navFriends", "Friends"));
                EmptyState.Build(host, "friends", Loc.Or("friendsEmptyTitle", "No friends in your group yet"),
                    Loc.Or("friendsEmptyBody", "The players at your table are practice opponents. Invite someone with your code and this fills with their real scores."),
                    Loc.T("inviteButtonWhatsApp"), G.ShareInviteWhatsApp);
            }

            if (s.JoinedViaLink && Application.platform != RuntimePlatform.Android)
            {
                Ui.Spacer(host, 12);
                var banner = Ui.Card(host, Theme.Gold.WithAlpha(0.08f), Theme.RadiusMd, Theme.Gold.WithAlpha(0.3f), 1, Ui.Pad(14, 10), 0, true, "Install");
                var brow = Ui.HStack(banner, 8, null, TextAnchor.MiddleLeft, false);
                Ui.Text(brow, Loc.T("webInstallBanner"), 13, Theme.Gold, FontKind.Text, TextAlignmentOptions.TopLeft, true).rectTransform.FlexW();
                W.TextLink(brow, Loc.T("webInstallButton"), () => G.Services.Platform.OpenUrl(InviteLink.PlayStoreUrl));
            }
        }

        private static RectTransform DividedPanel(RectTransform host) => W.Tile(host, Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Lg, 0));

        /// <summary>A place on the board: its medal, the player, the score. The player's own row is the crimson one.</summary>
        private static void LeaderboardRow(RectTransform host, LeaderboardEntry e)
        {
            var card = W.Tile(host, e.IsSelf ? Theme.RibbonTop : Theme.TileTop, e.IsSelf ? Theme.RibbonFoot : Theme.TileFoot, Ui.Pad(Theme.Md, Theme.Sm), 0, e.IsSelf ? Theme.Gold : (Color?)null, "Place");
            var row = Ui.HStack(card, Theme.Md, null, TextAnchor.MiddleLeft, false);
            row.MinSize(null, 40);
            if (e.Rank == 1) W.Art(row, "crown", 36);
            else
            {
                var medal = W.Dot(Ui.HStack(row, 0, Ui.Pad(Theme.Xxs), TextAnchor.MiddleCenter, false), 32, e.MedalColor);
                Ui.Text(medal.transform, e.Rank.ToString(), new TextStyle(15, FontKind.Bold), e.Rank <= 3 ? Theme.GoldInk : Theme.TextPrimary, TextAlignmentOptions.Center, false).rectTransform.Fill();
            }
            Ui.Text(row, e.Name, Type.Title, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink().rectTransform.FlexW();
            W.ChipAmount(row, e.ScoreLabel, Theme.GoldOnFelt);
            Ui.Spacer(host, Theme.Xs);
        }

        private void FriendRow(RectTransform panel, Friend f)
        {
            if (panel.childCount > 0) W.Divider(panel);
            var row = Ui.HStack(panel, 12, Ui.Pad(0, 15), TextAnchor.MiddleLeft, false);
            var face = Ui.Node("Face", row);
            face.Size(Theme.MinTarget, Theme.MinTarget);
            W.Face(face, f, Theme.MinTarget, true).Fill();
            if (f.Online)
            {
                var dot = W.Dot(face, 13, Theme.Panel);
                dot.rectTransform.IgnoreLayout();
                dot.rectTransform.Pin(new Vector2(1, 0), new Vector2(1, 0), new Vector2(2, -2), new Vector2(13, 13));
                var inner = W.Dot(dot.transform, 9, Theme.Win);
                inner.rectTransform.IgnoreLayout();
                inner.rectTransform.PinCentre(Vector2.zero, new Vector2(9, 9));
            }
            var col = Ui.VStack(row, 0, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, f.Name, 17, Theme.TextPrimary, FontKind.Bold, TextAlignmentOptions.Left, false);
            var today = (f.DailyScore >= 0 ? "+" : "-") + "$" + TableCatalog.FormatChips(System.Math.Abs(f.DailyScore));
            Ui.Text(col, $"${TableCatalog.FormatChips(f.Chips)} · {today} {Loc.Or("today", "today")}", 15, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.Left, false);
        }
    }

    public sealed record LeaderboardEntry(int Rank, string Name, string ScoreLabel, Color MedalColor, Color NameColor, bool IsSelf);

    /// <summary>The ranked list for the chosen period, with the hero's own row inserted by score.</summary>
    public static class Leaderboard
    {
        public static List<LeaderboardEntry> Build(AppState s)
        {
            int ScoreFor(int chips, int daily, int hourly) => s.LeaderboardPeriod switch
            {
                LeaderboardPeriod.Hourly => hourly, LeaderboardPeriod.Daily => daily, _ => chips,
            };
            string Fmt(int n) => s.LeaderboardPeriod == LeaderboardPeriod.AllTime
                ? "$" + TableCatalog.FormatChips(n)
                : (n >= 0 ? "+$" : "-$") + TableCatalog.FormatChips(System.Math.Abs(n));

            var now = System.DateTime.Now;
            var self = ScoreFor(s.Round.Chips,
                Points.Rolled(s.HeroDailyPoints, s.HeroDayKey, Points.DayKeyOf(now)),
                Points.Rolled(s.HeroHourlyPoints, s.HeroHourKey, Points.HourKeyOf(now)));

            var sources = s.Friends.Select(f => (name: f.Name, score: ScoreFor(f.Chips, f.DailyScore, f.HourlyScore), isSelf: false)).ToList();
            sources.Add((s.DisplayName, self, true));
            // A stable sort keeps ties in roster order, like the Flutter list sort.
            var ordered = sources.Select((x, i) => (x, i)).OrderByDescending(t => t.x.score).ThenBy(t => t.i).Select(t => t.x).ToList();
            return ordered.Select((e, i) => new LeaderboardEntry(i + 1, e.isSelf ? Loc.T("you") : e.name, Fmt(e.score),
                i < 3 ? Theme.Medal(i + 1) : Theme.Border, e.isSelf ? Theme.Gold : Theme.TextPrimary, e.isSelf)).ToList();
        }
    }
}
