using System;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;

namespace Blackjack.Game.UI
{
    /// <summary>The Rewards tab, one page each: today's missions with the weekly goal and the tournament, the season's track, and the achievements.</summary>
    public sealed class RewardsScreen : ScreenView
    {
        private static readonly GameEvent MainEvent = GameEvents.ByKey(Tournament.Table.Key);

        private Dyn _body;
        private UnityEngine.UI.ScrollRect _scroll;
        private RewardsTab? _shownTab;

        public RewardsScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.Node("Rewards", parent).Fill();
            var scroll = W.Scroll(Root, Ui.Pad(Theme.Lg, Theme.Md, Theme.Lg, Theme.Xxl), 0, true, false, out _scroll);
            scroll.Fill();
            _body = new Dyn(Ui.VStack(_scroll.content, 0, null, TextAnchor.UpperLeft, true, "Body"));
        }

        public override void Refresh(AppState s)
        {
            var m = G.CurrentMeta();
            var sig = string.Join("|", s.RewardsTab, m.Xp, string.Join(",", m.MissionProgress), string.Join(",", m.MissionClaimed), m.MissionDay,
                m.WeekHands, m.WeekPaid, m.SeasonIndex, m.SeasonPoints, string.Join(",", m.Achievements),
                m.PlaysLeft(MainEvent, Points.DayKeyOf(DateTime.Now)), s.Round.Stats.HandsPlayed, Loc.Code);
            _body.Update(sig, host => BuildBody(host, s, m));
            if (_shownTab == s.RewardsTab) return;
            _shownTab = s.RewardsTab;
            _scroll.content.anchoredPosition = Vector2.zero; // another tab starts at its head
        }

        private void BuildBody(RectTransform host, AppState s, MetaProgress m)
        {
            var (art, title) = s.RewardsTab switch
            {
                RewardsTab.Season => ("season", Loc.T("sectionSeason")),
                RewardsTab.Achievements => ("medal", Loc.T("tabAchievements")),
                _ => ("missions", Loc.T("sectionMissions")),
            };
            TabPills.Row(host,
                (Loc.T("tabMissions"), s.RewardsTab == RewardsTab.Missions, () => G.SetRewardsTab(RewardsTab.Missions)),
                (Loc.T("sectionSeason"), s.RewardsTab == RewardsTab.Season, () => G.SetRewardsTab(RewardsTab.Season)),
                (Loc.T("tabAchievements"), s.RewardsTab == RewardsTab.Achievements, () => G.SetRewardsTab(RewardsTab.Achievements)));
            Ui.Spacer(host, Theme.Lg);
            W.PageHead(host, art, title);
            switch (s.RewardsTab)
            {
                case RewardsTab.Season: SeasonTrack(host, m, DateTime.Now); break;
                case RewardsTab.Achievements: AchievementList(host, s, m); break;
                default: MissionList(host, m); break;
            }
        }

        // ---- missions ---------------------------------------------------------------------------------

        private void MissionList(RectTransform host, MetaProgress m)
        {
            var today = Missions.ForDay(m.MissionDay);
            for (var i = 0; i < today.Count; i++)
            {
                var index = i;
                var def = today[i];
                Goal(host, ArtOf(def.Kind), GameController.MissionText(def), m.MissionProgress[i], def.Target, def.Chips, m.MissionClaimed[i], () => G.ClaimMission(index));
                Ui.Spacer(host, Theme.Sm);
            }
            // The weekly goal pays by itself, so it has no Collect.
            Goal(host, "pile7", Loc.T("weeklyGoal", ("n", WeeklyGoal.Hands)), Mathf.Min(m.WeekHands, WeeklyGoal.Hands), WeeklyGoal.Hands, WeeklyGoal.Chips, m.WeekPaid, null);
            Ui.Spacer(host, Theme.Lg);

            var card = W.Tile(host, Theme.NightTop, Theme.NightFoot, Ui.Pad(Theme.Md), 0, Theme.Gold, "Tournament");
            var row = Ui.HStack(card, Theme.Md, null, TextAnchor.MiddleLeft, false);
            W.Art(row, "trophy", 72);
            var col = Ui.VStack(row, Theme.Xs, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, Loc.T("tournamentTitle"), Type.H2, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink();
            var left = m.PlaysLeft(MainEvent, Points.DayKeyOf(DateTime.Now));
            Ui.Text(col, left > 0 ? Loc.T("tournamentPrizes", ("first", TableCatalog.FormatChips(Tournament.Prizes[0])),
                    ("second", TableCatalog.FormatChips(Tournament.Prizes[1])), ("third", TableCatalog.FormatChips(Tournament.Prizes[2])))
                : Loc.T("tournamentTomorrow"), Type.BodySm, Theme.GoldOnFelt, TextAlignmentOptions.TopLeft);
            W.Icon(row, Loc.IsRtl ? "chevron_left" : "chevron_right", 24, Theme.TextPrimary);
            ((RectTransform)card.parent).MakePressable(() => EventDialog.Show(G, Overlays, MainEvent));
        }

        private static string ArtOf(MissionKind kind) => kind switch
        {
            MissionKind.WinHands or MissionKind.WinStreak => "medal",
            MissionKind.TakePot or MissionKind.NetWin => "pile5",
            MissionKind.Double or MissionKind.Split => "pile2",
            MissionKind.SideBetWin => "coin",
            MissionKind.TournamentHands => "trophy",
            _ => "play",
        };

        /// <summary>One goal: its picture, what to do, how far along, and the chips: waiting, ready to collect, or banked.</summary>
        private static void Goal(RectTransform host, string art, string text, int progress, int target, int chips, bool claimed, Action collect)
        {
            var ready = !claimed && collect != null && progress >= target;
            var card = W.Tile(host, ready ? Theme.RibbonTop : Theme.TileTop, ready ? Theme.RibbonFoot : Theme.TileFoot, Ui.Pad(Theme.Md), 0, ready ? Theme.Gold : (Color?)null, "Goal");
            var row = Ui.HStack(card, Theme.Md, null, TextAnchor.MiddleLeft, false);
            W.Art(row, art, 56);
            var col = Ui.VStack(row, Theme.Sm, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, text, new TextStyle(15, FontKind.Bold), Theme.TextPrimary, TextAlignmentOptions.Left);
            W.Bar(col, claimed ? 1f : progress / (float)target, $"{TableCatalog.FormatChips(claimed ? target : progress)} / {TableCatalog.FormatChips(target)}", 0, claimed || progress >= target);
            var side = Ui.VStack(row, Theme.Xs, null, TextAnchor.MiddleCenter, false, "Reward");
            side.MinSize(84, null);
            if (claimed)
            {
                var tick = W.Dot(side, 32, Theme.PlayBottom);
                W.Icon(tick.transform, "check", 22, Theme.TextPrimary).rectTransform.PinCentre(Vector2.zero, new Vector2(22, 22));
                return;
            }
            W.ChipAmount(side, "+" + TableCatalog.FormatChips(chips), ready ? Theme.TextPrimary : Theme.Gold);
            if (ready) W.GoldButton(side, Loc.T("collect"), collect, 12, 14, 15).gameObject.AddComponent<Idle>().Breathe = 0.04f;
        }

        // ---- season -----------------------------------------------------------------------------------

        private static void SeasonTrack(RectTransform host, MetaProgress m, DateTime now)
        {
            var tier = Season.TierOf(m.SeasonPoints);
            var days = Math.Max(1, (int)Math.Ceiling((Season.EndsAt(m.SeasonIndex) - now).TotalDays));
            var card = W.Tile(host, Theme.NightTop, Theme.NightFoot, Ui.Pad(Theme.Lg), Theme.Sm, Theme.Gold, "SeasonHead");
            var head = Ui.HStack(card, Theme.Sm, null, TextAnchor.MiddleLeft, false);
            Ui.Text(head, Loc.T("seasonTier", ("tier", tier), ("tiers", Season.Tiers)), Type.H2, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink().rectTransform.FlexW();
            Ui.Text(head, Loc.T("seasonEnds", ("days", days)), Type.BodySm, Theme.TextMutedOnFelt, TextAlignmentOptions.Right, false);
            var full = tier >= Season.Tiers;
            var into = m.SeasonPoints - tier * Season.PointsPerTier;
            W.Bar(card, full ? 1f : into / (float)Season.PointsPerTier, full ? null : $"{into} / {Season.PointsPerTier}", 20, full);
            if (full) Ui.Text(card, Loc.T("seasonDone"), Type.BodySm, Theme.GoldOnFelt);
            Ui.Spacer(host, Theme.Md);

            // From the next prize on; what is already banked follows underneath.
            for (var t = tier + 1; t <= Season.Tiers; t++) TierRow(host, t, t == tier + 1, false);
            for (var t = tier; t >= 1; t--) TierRow(host, t, false, true);
        }

        private static void TierRow(RectTransform host, int tier, bool next, bool banked)
        {
            var last = tier == Season.Tiers;
            var card = W.Tile(host, next || last ? Theme.PageLit : Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Md, Theme.Sm), 0, next ? Theme.Gold : (Color?)null, "Tier");
            var row = Ui.HStack(card, Theme.Md, null, TextAnchor.MiddleLeft, false);
            var number = W.Dot(row, 34, banked ? Theme.PlayBottom : next ? Theme.Gold : Theme.DarkButtonTop);
            Ui.Text(number.transform, tier.ToString(), new TextStyle(15, FontKind.Bold), next ? Theme.GoldInk : Theme.TextPrimary, TextAlignmentOptions.Center, false).rectTransform.Fill();
            W.Art(row, "pile" + Mathf.Clamp(1 + tier * 6 / Season.Tiers, 1, 7), 48);
            var text = Ui.VStack(row, 0, null, TextAnchor.MiddleLeft, true);
            text.FlexW();
            Ui.Text(text, "+" + TableCatalog.FormatChips(Season.RewardFor(tier)), Type.Numeral(24), banked ? Theme.TextMuted : Theme.Gold, TextAlignmentOptions.Left, false);
            if (last)
            {
                Ui.Text(text, Loc.T("back_" + Season.FinalReward) + " · " + Loc.T("storeBacks"), Type.BodySm, Theme.TextPrimary, TextAlignmentOptions.Left);
                CardBackPicture(row, CardBacks.ById(Season.FinalReward), 40);
            }
            if (banked) W.Icon(row, "check", 24, Theme.Win);
            Ui.Spacer(host, Theme.Sm);
        }

        public static RectTransform CardBackPicture(RectTransform parent, CardBackDef back, float width)
        {
            var img = Ui.Box(parent, Color.white, 0, "CardBack");
            img.sprite = Gfx.CardBack(Theme.Hex(back.Argb));
            img.type = UnityEngine.UI.Image.Type.Simple;
            return img.rectTransform.Size(width, width * 1.44f);
        }

        // ---- achievements -----------------------------------------------------------------------------

        private static void AchievementList(RectTransform host, AppState s, MetaProgress m)
        {
            W.Bar(host, m.Achievements.Count / (float)Achievements.All.Length, $"{m.Achievements.Count} / {Achievements.All.Length}");
            Ui.Spacer(host, Theme.Md);
            // The nearest to done first, and the earned ones after them.
            var ordered = Achievements.All
                .OrderBy(a => m.Achievements.Contains(a.Id))
                .ThenByDescending(a => Mathf.Min(1f, Achievements.Value(a.Stat, s.Round.Stats, m) / (float)a.Target));
            foreach (var a in ordered)
            {
                var done = m.Achievements.Contains(a.Id);
                var value = Mathf.Min(Achievements.Value(a.Stat, s.Round.Stats, m), a.Target);
                var card = W.Tile(host, done ? Theme.PageLit : Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Md, Theme.Sm), 0, done ? Theme.GoldDark : (Color?)null, "Achievement");
                var row = Ui.HStack(card, Theme.Md, null, TextAnchor.MiddleLeft, false);
                var medal = W.Art(row, "medal", 48);
                if (!done) medal.color = new Color(0.38f, 0.36f, 0.4f);
                var col = Ui.VStack(row, Theme.Xs, null, TextAnchor.MiddleLeft, true);
                col.FlexW();
                Ui.Text(col, Loc.T("ach_" + a.Id), new TextStyle(15, FontKind.Bold), Theme.TextPrimary, TextAlignmentOptions.Left);
                if (done) Ui.Text(col, Loc.T("achDone"), Type.BodySm, Theme.Win, TextAlignmentOptions.Left, false);
                else W.Bar(col, value / (float)a.Target, $"{TableCatalog.FormatChips(value)} / {TableCatalog.FormatChips(a.Target)}");
                W.ChipAmount(row, "+" + TableCatalog.FormatChips(a.Chips), done ? Theme.TextMuted : Theme.Gold);
                Ui.Spacer(host, Theme.Sm);
            }
        }
    }
}
