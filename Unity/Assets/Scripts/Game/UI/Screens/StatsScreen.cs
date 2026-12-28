using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The player's profile: level and club, session and all-time numbers, and the last ten hands as dots.</summary>
    public sealed class StatsScreen : ScreenView
    {
        private Dyn _body;

        public StatsScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.Node("Stats", parent).Fill();
            var scroll = W.Scroll(Root, Ui.Pad(Theme.Lg, Theme.Md, Theme.Lg, Theme.Xxl), 0, true, false, out var sr);
            scroll.Fill();
            _body = new Dyn(Ui.VStack(sr.content, 0, null, TextAnchor.UpperLeft, true, "Body"));
        }

        public override void Refresh(AppState s)
        {
            var r = s.Round;
            var sig = $"{s.StatsTab}|{r.Duel}|{r.Reviews.Count}|{s.FourColorDeck}|{s.Meta.Xp}|{s.DisplayName}|{s.AvatarColor}|{r.Stats}|{r.Session}|{string.Join("", r.History.Select(h => (int)h))}|{Loc.Code}";
            _body.Update(sig, host => Build(host, s));
        }

        private void Build(RectTransform host, AppState s)
        {
            var r = s.Round;
            Profile(host, s);
            Ui.Spacer(host, Theme.Lg);
            TabPills.Row(host,
                (Loc.Or("statsRecent", "Recent"), s.StatsTab == StatsTab.Recent, () => G.SetStatsTab(StatsTab.Recent)),
                (Loc.Or("statsAllTime", "All time"), s.StatsTab == StatsTab.AllTime, () => G.SetStatsTab(StatsTab.AllTime)));
            Ui.Spacer(host, 16);

            if (s.StatsTab == StatsTab.Recent)
            {
                var row = Ui.HStack(host, 12, null, TextAnchor.UpperLeft, true);
                Tile(row, "play", r.Session.Hands.ToString(), Loc.Or("statHandsSession", "Hands this session")).EqualW();
                Tile(row, "trophy", r.Session.Wins.ToString(), Loc.Or("statWinsSession", "Wins this session")).EqualW();
                Ui.Spacer(host, 12);
                var net = (r.Session.Net >= 0 ? "+$" : "−$") + TableCatalog.FormatChips(System.Math.Abs(r.Session.Net));
                Tile(host, "pile5", net, Loc.Or("statNetSession", "Net chips this session"), r.Session.Net >= 0 ? Theme.Win : Theme.Lose);
                Ui.Spacer(host, 20);
            }
            else
            {
                var row1 = Ui.HStack(host, 12, null, TextAnchor.UpperLeft, true);
                Tile(row1, "play", r.Stats.HandsPlayed.ToString(), Loc.Or("statHandsPlayed", "Hands played")).EqualW();
                Tile(row1, "stats", WinRate(r.Stats), Loc.Or("statWinRate", "Win rate")).EqualW();
                Ui.Spacer(host, 12);
                var row2 = Ui.HStack(host, 12, null, TextAnchor.UpperLeft, true);
                Tile(row2, "medal", r.Stats.Blackjacks.ToString(), Loc.Or("statBlackjacks", "Blackjacks")).EqualW();
                Tile(row2, "season", r.Stats.CurrentStreak.ToString(), Loc.Or("statCurrentStreak", "Current streak")).EqualW();
                Ui.Spacer(host, 12);
                Tile(host, "crown", r.Stats.BestStreak.ToString(), Loc.Or("statBestStreak", "Best streak"));
                Ui.Spacer(host, 20);
            }

            if (r.Duel.Played > 0)
            {
                Tile(host, "trophy", $"{r.Duel.Won} / {r.Duel.Played}", Loc.T("duelStats"));
                Ui.Spacer(host, Theme.Md);
            }
            W.WoodButton(host, Loc.T("reviewTitle"), () => ReviewPage.Show(Overlays, r.Reviews, s.FourColorDeck)).name = "ReviewHistory";
            Ui.Spacer(host, Theme.Lg);
            W.SectionLabel(host, Loc.Or("statLast10", "Last 10 hands"));
            var panel = W.Tile(host, Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Lg), Theme.Md);
            var recent = r.History.Skip(System.Math.Max(0, r.History.Count - 10)).ToList();
            if (recent.Count == 0)
            {
                Ui.Text(panel, Loc.Or("statEmpty", "Play a hand to see your streak here."), 15, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.TopLeft, true, 0, 15);
                return;
            }
            // Ten dots must fit a 360 dp phone, or the row widens the whole page past the screen edge.
            var dots = Ui.HStack(panel, Theme.Xs, null, TextAnchor.MiddleLeft, false);
            foreach (var h in recent) HistoryDot(dots, h, 24, 15);
            var legend = Ui.HStack(panel, Theme.Lg, null, TextAnchor.MiddleLeft, false);
            foreach (var result in new[] { RoundResult.Win, RoundResult.Loss, RoundResult.Push })
            {
                var item = Ui.HStack(legend, Theme.Xs, null, TextAnchor.MiddleLeft, false);
                HistoryDot(item, result, 16, 11);
                Ui.Text(item, Label(result), 12, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.Left, false);
            }
        }

        /// <summary>Who is playing: the avatar with its level, the club and its perk, and the way to the next level.</summary>
        private static void Profile(RectTransform host, AppState s)
        {
            var m = s.Meta;
            var level = m.Level;
            var tier = Levels.TierOf(level);
            var card = W.Tile(host, Theme.RibbonTop, Theme.RibbonFoot, Ui.Pad(Theme.Lg), Theme.Sm, Theme.Gold, "Profile");
            var row = Ui.HStack(card, Theme.Lg, Ui.Pad(0, 0, 0, Theme.Xs), TextAnchor.MiddleLeft, false);
            TopBar.LevelAvatar(row, s, 76);
            var col = Ui.VStack(row, Theme.Xxs, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, s.DisplayName, Type.H2, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink();
            var pct = Levels.BonusPercent(tier) - 100;
            Ui.Text(col, pct > 0 ? Loc.T("vipClub", ("tier", Loc.T("vip_" + tier)), ("pct", pct)) : Loc.T("vipClubBase", ("tier", Loc.T("vip_" + tier))),
                Type.BodySm, Theme.GoldOnFelt);
            W.Art(row, "crown", 48);
            var from = Levels.XpToReach(level);
            var to = Levels.XpToReach(level + 1);
            W.Bar(card, TopBar.LevelShare(m), $"{TableCatalog.FormatChips(m.Xp - from)} / {TableCatalog.FormatChips(to - from)} XP");
            Ui.Text(card, Loc.T("xpToNext", ("xp", TableCatalog.FormatChips(to - m.Xp)), ("level", level + 1), ("chips", TableCatalog.FormatChips(Levels.RewardFor(level + 1)))),
                Type.BodySm, Theme.TextPrimary);
            if (Levels.NextUnlock(level) is { } next)
                Ui.Text(card, Loc.T("nextUnlock", ("what", Loc.T("unlock_" + next.what)), ("level", next.level)), Type.BodySm, Theme.TextPrimary);
        }

        private static string WinRate(StatsSummary stats) =>
            stats.HandsPlayed <= 0 ? "0%" : Mathf.RoundToInt(stats.Wins / (float)stats.HandsPlayed * 100f) + "%";

        private static string Label(RoundResult r) => r switch
        {
            RoundResult.Win => Loc.Or("resultWin", "Win"), RoundResult.Loss => Loc.Or("resultLoss", "Loss"), _ => Loc.Or("resultPush", "Push"),
        };

        private static void HistoryDot(RectTransform parent, RoundResult r, float size, float icon)
        {
            var (color, name, ink) = r switch
            {
                RoundResult.Win => (Theme.Win, "check", Theme.GoldInk),
                RoundResult.Loss => (Theme.Lose, "close", Theme.TextPrimary),
                _ => (Theme.Push, "remove", Theme.GoldInk),
            };
            var dot = W.Dot(parent, size, color);
            var ic = W.Icon(dot.transform, name, icon, ink);
            ic.rectTransform.IgnoreLayout();
            ic.rectTransform.PinCentre(Vector2.zero, new Vector2(icon, icon));
        }

        private static RectTransform Tile(RectTransform parent, string art, string value, string label, Color? valueColor = null)
        {
            var tile = W.Tile(parent, Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Md), 0, null, "Stat");
            tile.MinSize(null, 92); // two lines of label fit, so a pair of tiles is always the same height
            tile.GetComponent<UnityEngine.UI.VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;
            var row = Ui.HStack(tile, Theme.Sm, null, TextAnchor.MiddleLeft, false);
            W.Art(row, art, 52);
            var col = Ui.VStack(row, 0, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, value, Type.H2, valueColor ?? Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink();
            Ui.Text(col, label, Type.BodySm, Theme.TextMuted);
            return (RectTransform)tile.parent;
        }
    }
}
