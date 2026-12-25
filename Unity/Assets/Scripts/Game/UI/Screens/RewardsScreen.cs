using System;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;

namespace Blackjack.Game.UI
{
    /// <summary>
    /// The Rewards tab: level and VIP club, today's missions and the weekly goal, the tournament, the season track,
    /// the store (free chips for a video, card backs) and achievements.
    /// </summary>
    public sealed class RewardsScreen : ScreenView
    {
        private Dyn _body;
        private AppState _state;
        private float _nextCheck;

        public RewardsScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.Node("Rewards", parent).Fill();
            var scroll = W.Scroll(Root, Ui.Pad(20, 20, 20, 24), 0, true, false, out var sr);
            scroll.Fill();
            _body = new Dyn(Ui.VStack(sr.content, 0, null, TextAnchor.UpperLeft, true, "Body"));
        }

        public override void Refresh(AppState s)
        {
            _state = s;
            var m = G.CurrentMeta();
            var now = DateTime.Now;
            var video = G.RewardedOfferAvailable;
            var sig = string.Join("|", m.Xp, string.Join(",", m.MissionProgress), string.Join(",", m.MissionClaimed), m.MissionDay,
                m.WeekHands, m.WeekPaid, m.SeasonIndex, m.SeasonPoints, m.CardBack, string.Join(",", m.OwnedBacks),
                string.Join(",", m.Achievements), m.TournamentsLeft(Points.DayKeyOf(now)), s.Round.Chips, video,
                AdReward.LeftToday(s.AdRewardsToday, s.AdRewardsDayKey, now), s.Round.Stats.HandsPlayed, Loc.Code);
            _body.Update(sig, host => BuildBody(host, s, m));
        }

        public override void Tick()
        {
            // A rewarded video can finish loading while the tab is open; the store row must notice.
            if (_state == null || Time.unscaledTime < _nextCheck) return;
            _nextCheck = Time.unscaledTime + 5f;
            Refresh(_state);
        }

        private void BuildBody(RectTransform host, AppState s, MetaProgress m)
        {
            var now = DateTime.Now;
            W.ScreenTitle(host, Loc.T("navRewards"));
            LevelCard(host, m);
            Ui.Spacer(host, Theme.Xxl);

            W.SectionLabel(host, Loc.T("sectionMissions"));
            var missions = W.Panel(host, Ui.Pad(16), Theme.Md);
            var today = Missions.ForDay(m.MissionDay);
            for (var i = 0; i < today.Count; i++)
            {
                MissionRow(missions, today[i], m.MissionProgress[i], m.MissionClaimed[i], i);
                W.Divider(missions);
            }
            var weekly = Ui.VStack(missions, Theme.Xs, null, TextAnchor.UpperLeft, true, "Weekly");
            var wrow = Ui.HStack(weekly, Theme.Sm, null, TextAnchor.MiddleLeft, false);
            var wt = Ui.Text(wrow, Loc.T("weeklyGoal", ("n", WeeklyGoal.Hands)), Type.Body, Theme.TextPrimary, TextAlignmentOptions.Left, true);
            wt.rectTransform.FlexW();
            Ui.Text(wrow, m.WeekPaid ? Loc.T("claimed") : "+" + TableCatalog.FormatChips(WeeklyGoal.Chips), Type.Numeral(15),
                m.WeekPaid ? Theme.Win : Theme.Gold, TextAlignmentOptions.Right, false);
            Bar(weekly, Mathf.Min(m.WeekHands, WeeklyGoal.Hands) / (float)WeeklyGoal.Hands);
            Ui.Text(weekly, $"{Mathf.Min(m.WeekHands, WeeklyGoal.Hands)} / {WeeklyGoal.Hands}", Type.BodySm, Theme.TextMuted, TextAlignmentOptions.Left, false);
            Ui.Spacer(host, Theme.Xxl);

            TournamentCard(host, m, now);
            Ui.Spacer(host, Theme.Xxl);
            SeasonCard(host, m, now);
            Ui.Spacer(host, Theme.Xxl);
            Store(host, s, m, now);
            Ui.Spacer(host, Theme.Xxl);
            AchievementList(host, s, m);
        }

        // ---- level ------------------------------------------------------------------------------------

        private void LevelCard(RectTransform host, MetaProgress m)
        {
            var level = m.Level;
            var tier = Levels.TierOf(level);
            var card = W.Panel(host, Ui.Pad(16), Theme.Sm);
            var row = Ui.HStack(card, Theme.Md, null, TextAnchor.MiddleLeft, false);
            W.ChipDisc(row, Theme.Gold, 48, level.ToString());
            var col = Ui.VStack(row, Theme.Xxs, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, Loc.T("levelN", ("level", level)), Type.Title, Theme.TextPrimary, TextAlignmentOptions.Left, false);
            var pct = Levels.BonusPercent(tier) - 100;
            Ui.Text(col, pct > 0 ? Loc.T("vipClub", ("tier", Loc.T("vip_" + tier)), ("pct", pct)) : Loc.T("vipClubBase", ("tier", Loc.T("vip_" + tier))), Type.BodySm,
                Theme.Gold, TextAlignmentOptions.TopLeft, true);
            var from = Levels.XpToReach(level);
            var to = Levels.XpToReach(level + 1);
            Bar(card, (m.Xp - from) / (float)(to - from));
            Ui.Text(card, Loc.T("xpToNext", ("xp", TableCatalog.FormatChips(to - m.Xp)), ("level", level + 1),
                ("chips", TableCatalog.FormatChips(Levels.RewardFor(level + 1)))), Type.BodySm, Theme.TextMuted, TextAlignmentOptions.TopLeft, true);
            if (Levels.NextUnlock(level) is { } next)
                Ui.Text(card, Loc.T("nextUnlock", ("what", Loc.T("unlock_" + next.what)), ("level", next.level)), Type.BodySm,
                    Theme.TextMuted, TextAlignmentOptions.TopLeft, true);
        }

        // ---- missions ---------------------------------------------------------------------------------

        private void MissionRow(RectTransform parent, MissionDef def, int progress, bool claimed, int index)
        {
            var col = Ui.VStack(parent, Theme.Xs, null, TextAnchor.UpperLeft, true, "Mission");
            var row = Ui.HStack(col, Theme.Sm, null, TextAnchor.MiddleLeft, false);
            var text = Ui.Text(row, GameController.MissionText(def), Type.Body, claimed ? Theme.TextMuted : Theme.TextPrimary, TextAlignmentOptions.Left, true);
            text.rectTransform.FlexW();
            var done = progress >= def.Target;
            if (claimed)
            {
                W.Icon(row, "check", 20, Theme.Win);
                return;
            }
            if (done) W.GoldButton(row, "+" + TableCatalog.FormatChips(def.Chips), () => G.ClaimMission(index), 12, 18, 15);
            else Ui.Text(row, "+" + TableCatalog.FormatChips(def.Chips), Type.Numeral(15), Theme.Gold, TextAlignmentOptions.Right, false);
            Bar(col, progress / (float)def.Target);
            Ui.Text(col, $"{TableCatalog.FormatChips(progress)} / {TableCatalog.FormatChips(def.Target)}", Type.BodySm, Theme.TextMuted,
                TextAlignmentOptions.Left, false);
        }

        // ---- tournament -------------------------------------------------------------------------------

        private void TournamentCard(RectTransform host, MetaProgress m, DateTime now)
        {
            W.SectionLabel(host, Loc.T("sectionTournament"));
            var left = m.TournamentsLeft(Points.DayKeyOf(now));
            var card = W.Panel(host, Ui.Pad(16), Theme.Sm);
            Ui.Text(card, Loc.T("tournamentTitle"), Type.Title, Theme.TextPrimary, TextAlignmentOptions.Left, false);
            Ui.Text(card, Loc.T("tournamentBody", ("hands", Tournament.Hands), ("stack", TableCatalog.FormatChips(Tournament.Stack))),
                Type.BodySm, Theme.TextMuted, TextAlignmentOptions.TopLeft, true);
            Ui.Text(card, Loc.T("tournamentPrizes", ("first", TableCatalog.FormatChips(Tournament.Prizes[0])),
                    ("second", TableCatalog.FormatChips(Tournament.Prizes[1])), ("third", TableCatalog.FormatChips(Tournament.Prizes[2]))),
                Type.BodySm, Theme.Gold, TextAlignmentOptions.TopLeft, true);
            Ui.Spacer(card, Theme.Xs);
            if (left > 0) W.GoldButton(card, Loc.T("tournamentPlay", ("left", left)), G.StartTournament, 14, 0, 17);
            else Ui.Text(card, Loc.T("tournamentTomorrow"), Type.Body, Theme.TextMuted, TextAlignmentOptions.Center, true);
        }

        // ---- season -----------------------------------------------------------------------------------

        private static void SeasonCard(RectTransform host, MetaProgress m, DateTime now)
        {
            W.SectionLabel(host, Loc.T("sectionSeason"));
            var card = W.Panel(host, Ui.Pad(16), Theme.Sm);
            var tier = Season.TierOf(m.SeasonPoints);
            var days = Math.Max(1, (int)Math.Ceiling((Season.EndsAt(m.SeasonIndex) - now).TotalDays));
            var head = Ui.HStack(card, Theme.Sm, null, TextAnchor.MiddleLeft, false);
            var t = Ui.Text(head, Loc.T("seasonTier", ("tier", tier), ("tiers", Season.Tiers)), Type.Title, Theme.TextPrimary, TextAlignmentOptions.Left, false);
            t.rectTransform.FlexW();
            Ui.Text(head, Loc.T("seasonEnds", ("days", days)), Type.BodySm, Theme.TextMuted, TextAlignmentOptions.Right, false);
            if (tier >= Season.Tiers)
            {
                Bar(card, 1f);
                Ui.Text(card, Loc.T("seasonDone"), Type.BodySm, Theme.Gold, TextAlignmentOptions.TopLeft, true);
                return;
            }
            Bar(card, (m.SeasonPoints - tier * Season.PointsPerTier) / (float)Season.PointsPerTier);
            var next = tier + 1;
            Ui.Text(card, next == Season.Tiers
                    ? Loc.T("seasonNextFinal", ("chips", TableCatalog.FormatChips(Season.RewardFor(next))))
                    : Loc.T("seasonNext", ("tier", next), ("chips", TableCatalog.FormatChips(Season.RewardFor(next)))),
                Type.BodySm, Theme.TextMuted, TextAlignmentOptions.TopLeft, true);
        }

        // ---- store ------------------------------------------------------------------------------------

        private void Store(RectTransform host, AppState s, MetaProgress m, DateTime now)
        {
            W.SectionLabel(host, Loc.T("sectionStore"));
            // Chips are never sold for money: the only way to buy them is a short video the player chooses to watch.
            var chips = W.Panel(host, Ui.Pad(16), Theme.Sm);
            var row = Ui.HStack(chips, Theme.Md, null, TextAnchor.MiddleLeft, false);
            W.ChipDisc(row, Theme.ChipYellow, 40);
            var col = Ui.VStack(row, Theme.Xxs, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, Loc.T("storeChipsTitle", ("chips", TableCatalog.FormatChips(AdReward.Chips))), Type.Title, Theme.TextPrimary, TextAlignmentOptions.Left, true);
            var left = AdReward.LeftToday(s.AdRewardsToday, s.AdRewardsDayKey, now);
            var ready = G.RewardedOfferAvailable;
            var wait = s.LastAdRewardAt.HasValue && !AdReward.IsReady(s.LastAdRewardAt, now) ? AdReward.CountdownLabel(s.LastAdRewardAt.Value, now) : "";
            var sub = ready ? Loc.T("storeChipsReady", ("left", left))
                : left == 0 ? Loc.T("rewardCardTomorrow")
                : wait.Length > 0 ? Loc.T("routeReadyIn", ("time", wait))
                : Loc.T("routeWatchAdNone");
            Ui.Text(col, sub, Type.BodySm, Theme.TextMuted, TextAlignmentOptions.TopLeft, true);
            W.GoldButton(row, Loc.T("storeWatch"), G.WatchAdForChips, 12, 18, 15, ready);

            Ui.Spacer(host, Theme.Md);
            var backs = W.Panel(host, Ui.Pad(16), Theme.Md);
            Ui.Text(backs, Loc.T("storeBacks"), Type.Title, Theme.TextPrimary, TextAlignmentOptions.Left, false);
            var level = m.Level;
            var grid = Ui.VStack(backs, Theme.Md, null, TextAnchor.UpperLeft, true);
            RectTransform line = null;
            var n = 0;
            foreach (var back in CardBacks.All)
            {
                if (n++ % 3 == 0) line = Ui.HStack(grid, Theme.Md, null, TextAnchor.UpperCenter, true);
                BackTile(line, back, m, level);
            }
            for (; n % 3 != 0; n++) Ui.Spacer(line, 0, 1);
        }

        private void BackTile(RectTransform row, CardBackDef back, MetaProgress m, int level)
        {
            var owned = CardBacks.Owns(m, back, level);
            var chosen = m.CardBack == back.Id;
            var tile = Ui.VStack(row, Theme.Xs, Ui.Pad(Theme.Xs), TextAnchor.UpperCenter, false, "Back_" + back.Id);
            tile.FlexW();
            var sample = Ui.Node("Sample", tile);
            sample.Size(54, 78);
            var img = Ui.Box(sample, Color.white, 0, "Img");
            img.sprite = Gfx.CardBack(Theme.Hex(back.Argb));
            img.rectTransform.Fill();
            if (chosen)
            {
                var ring = Ui.Box(sample, Theme.Gold, 0, "Chosen");
                Ui.StyleRing(ring, Theme.Gold, Theme.RadiusSm, 3);
                ring.rectTransform.Fill(-4, -4, -4, -4);
                ring.rectTransform.IgnoreLayout();
            }
            Ui.Text(tile, Loc.T("back_" + back.Id), Type.BodySm, Theme.TextPrimary, TextAlignmentOptions.Center, false);
            string status;
            if (chosen) status = Loc.T("backInUse");
            else if (owned) status = Loc.T("backUse");
            else if (back.Price > 0) status = "$" + TableCatalog.FormatChips(back.Price);
            else if (back.Level > 1) status = Loc.T("backAtLevel", ("level", back.Level));
            else status = Loc.T("backSeason");
            var canTap = !chosen && (owned || back.Price > 0);
            Ui.Text(tile, status, Type.Caption, chosen ? Theme.Win : canTap ? Theme.Gold : Theme.TextMuted, TextAlignmentOptions.Center, false);
            tile.MinSize(Theme.MinTarget, Theme.MinTarget);
            if (!canTap) return;
            tile.MakePressable(() =>
            {
                if (owned) { G.ChooseCardBack(back.Id); return; }
                ConfirmDialog.Show(Overlays, Loc.T("backBuyTitle", ("name", Loc.T("back_" + back.Id))),
                    Loc.T("backBuyBody", ("chips", TableCatalog.FormatChips(back.Price))), Loc.T("backBuy"), () => G.ChooseCardBack(back.Id));
            });
            // The whole tile is the target: a clear image on the tile itself catches the tap without taking layout space.
            var hit = tile.Ensure<UnityEngine.UI.Image>();
            if (hit.sprite == null) hit.color = Color.clear;
            hit.raycastTarget = true;
        }

        // ---- achievements -----------------------------------------------------------------------------

        private static void AchievementList(RectTransform host, AppState s, MetaProgress m)
        {
            W.SectionLabel(host, Loc.T("sectionAchievements", ("done", m.Achievements.Count), ("total", Achievements.All.Length)));
            var panel = W.Panel(host, Ui.Pad(16), Theme.Sm);
            // Earned ones first, then the nearest to done.
            var ordered = Achievements.All
                .OrderByDescending(a => m.Achievements.Contains(a.Id))
                .ThenByDescending(a => Mathf.Min(1f, Achievements.Value(a.Stat, s.Round.Stats, m) / (float)a.Target));
            var first = true;
            foreach (var a in ordered)
            {
                if (!first) W.Divider(panel);
                first = false;
                var done = m.Achievements.Contains(a.Id);
                var value = Mathf.Min(Achievements.Value(a.Stat, s.Round.Stats, m), a.Target);
                var row = Ui.HStack(panel, Theme.Md, Ui.Pad(0, Theme.Xs), TextAnchor.MiddleLeft, false);
                var dot = W.Dot(row, 28, done ? Theme.Gold : Theme.Border);
                if (done)
                {
                    var tick = W.Icon(dot.transform, "check", 16, Theme.GoldInk);
                    tick.rectTransform.IgnoreLayout();
                    tick.rectTransform.PinCentre(Vector2.zero, new Vector2(16, 16));
                }
                var col = Ui.VStack(row, Theme.Xxs, null, TextAnchor.MiddleLeft, true);
                col.FlexW();
                Ui.Text(col, Loc.T("ach_" + a.Id), Type.Body, done ? Theme.TextPrimary : Theme.TextMuted, TextAlignmentOptions.Left, true);
                Ui.Text(col, done ? Loc.T("achDone") : $"{TableCatalog.FormatChips(value)} / {TableCatalog.FormatChips(a.Target)}",
                    Type.BodySm, Theme.TextMuted, TextAlignmentOptions.Left, false);
                Ui.Text(row, "+" + TableCatalog.FormatChips(a.Chips), Type.Numeral(15), done ? Theme.TextMuted : Theme.Gold, TextAlignmentOptions.Right, false);
            }
        }

        // ---- shared -----------------------------------------------------------------------------------

        /// <summary>A thin gold progress bar, 0..1.</summary>
        public static void Bar(RectTransform parent, float fraction)
        {
            var track = Ui.Box(parent, Color.black.WithAlpha(0.45f), Theme.RadiusSm, "Bar");
            track.rectTransform.Size(null, 8);
            var fill = Ui.Box(track.transform, Theme.Gold, Theme.RadiusSm, "Fill");
            fill.rectTransform.IgnoreLayout();
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(fraction), 1);
            fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
        }
    }
}
