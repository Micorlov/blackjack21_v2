using System;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The lobby: the coach's photo with the next thing to do over it, the daily bonus and the level as posters, and a card on its own cloth for every room.</summary>
    public sealed class LobbyScreen : ScreenView
    {
        private const float HeroHeight = 430f;
        private const float PosterHeight = 132f;
        private const float FaceSize = 44f;
        private static readonly Color PosterTop = Theme.Hex(0xFFA81D30), PosterFoot = Theme.Hex(0xFF5E0F1B);

        private TextMeshProUGUI _name;
        private CountUpText _balance;
        private RectTransform _avatarHost;
        private Dyn _avatar, _next, _bonus, _reward, _tables, _progress;
        private AppState _state;
        private float _nextMinuteCheck;
        private string _bonusLabel = "";

        public LobbyScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.Node("Lobby", parent).Fill();
            var scroll = W.Scroll(Root, Ui.Pad(0, 0, 0, 24), 0, true, false, out _);
            scroll.Fill();
            var page = scroll.GetComponentInChildren<ScrollRect>().content;
            // The list may show under the status bar, so the photo has no hard edge there.
            scroll.GetComponentInChildren<RectMask2D>().padding = new Vector4(0, 0, 0, -W.PhotoOverhang);

            var hero = Ui.VStack(page, 0, Ui.Pad(20, 12, 20, 16), TextAnchor.UpperLeft, true, "Hero");
            hero.MinSize(null, HeroHeight);
            W.HeroPhoto(hero);
            var header = Ui.HStack(hero, 12, null, TextAnchor.MiddleLeft, false, "Header");
            _avatarHost = Ui.Node("Avatar", header);
            _avatarHost.Size(40, 40);
            _avatar = new Dyn(_avatarHost);
            _name = Ui.Text(header, "", 17, Theme.TextPrimary, FontKind.Bold, TextAlignmentOptions.Left, false);
            _name.Shrink();
            _name.rectTransform.FlexW();
            // The balance is counted in chips, so it wears one, drawn like the ones on the felt.
            W.ChipDisc(header, Theme.ChipYellow, 22);
            var bal = Ui.Text(header, "0", 24, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.Right, false);
            _balance = CountUpText.Make(bal, 0);

            Ui.Spacer(hero, 0, 1);
            _next = new Dyn(Ui.VStack(hero, 0, null, TextAnchor.LowerLeft, true, "Next"));

            var content = Ui.VStack(page, 0, Ui.Pad(20, 0), TextAnchor.UpperLeft, true, "Content");
            var posters = Ui.HStack(content, Theme.Md, null, TextAnchor.UpperLeft, true, "Posters");
            _bonus = new Dyn(Ui.VStack(posters, 0, null, TextAnchor.UpperLeft, true, "Bonus").EqualW());
            _progress = new Dyn(Ui.VStack(posters, 0, null, TextAnchor.UpperLeft, true, "Progress").EqualW());
            _reward = new Dyn(Ui.VStack(content, 0, null, TextAnchor.UpperLeft, true, "Reward"));
            Ui.Spacer(content, 24);
            W.SectionLabel(content, Loc.Or("sectionTables", "Tables"));
            _tables = new Dyn(Ui.VStack(content, Theme.Md, null, TextAnchor.UpperLeft, true, "Tables"));
            Ui.Spacer(content, Theme.Lg);
            Ui.Text(content, Loc.T("aiPortraits"), Type.Caption.WithFont(FontKind.Text), Theme.TextFaint, TextAlignmentOptions.TopLeft);
        }

        public override void Refresh(AppState s)
        {
            _state = s;
            _name.text = s.DisplayName;
            _balance.SetValue(s.Round.Chips);
            var initial = s.DisplayName.Trim().Length == 0 ? "?" : s.DisplayName.Trim().Substring(0, 1).ToUpperInvariant();
            _avatar.Update($"{initial}|{s.AvatarColor}", host => W.Avatar(host, initial, Theme.AvatarColorOf(s.AvatarColor), 40));

            var now = DateTime.Now;
            var ready = DailyBonus.IsReady(s.LastDailyBonusClaimAt, now);
            _bonusLabel = ready ? "" : DailyBonus.CountdownLabel(s.LastDailyBonusClaimAt.Value, now);
            _bonus.Update($"{ready}|{s.DailyBonusStreakDay}|{_bonusLabel}|{Loc.Code}", host => BuildBonus(host, s, ready));

            // Rewarded video: player-initiated, off the table and away from every gameplay button.
            var rewardLeft = AdReward.LeftToday(s.AdRewardsToday, s.AdRewardsDayKey, now);
            var rewardReady = G.RewardedOfferAvailable;
            var rewardWait = s.LastAdRewardAt.HasValue && !AdReward.IsReady(s.LastAdRewardAt, now) ? AdReward.CountdownLabel(s.LastAdRewardAt.Value, now) : "";
            var showReward = rewardReady || (s.LastAdRewardAt.HasValue && (rewardLeft == 0 || rewardWait.Length > 0) && AdReward.PaidToday(s.AdRewardsToday, s.AdRewardsDayKey, now) > 0);
            _reward.Update($"{showReward}|{rewardReady}|{rewardLeft}|{rewardWait}|{Loc.Code}", host =>
            {
                if (showReward) BuildReward(host, rewardReady, rewardLeft, rewardWait);
            });

            var meta = G.CurrentMeta();
            var today = Missions.ForDay(meta.MissionDay);
            var missionsReady = Enumerable.Range(0, today.Count).Count(i => !meta.MissionClaimed[i] && meta.MissionProgress[i] >= today[i].Target);
            _progress.Update($"{meta.Xp}|{missionsReady}|{Loc.Code}", host => BuildProgress(host, meta, missionsReady));

            var here = s.FriendsAreLive ? s.Friends : new Friend[0];
            var level = meta.Level;
            var recommended = TableRecommendation.For(s.Round.Chips, level).Key;
            _next.Update($"{recommended}|{Loc.Code}", host => BuildNext(host, TableCatalog.Tables.First(t => t.Key == recommended)));
            var sig = $"{level}|{Loc.Code}|{string.Join(",", s.Friends.Select(f => f.Id + f.TableKey))}|" + string.Join(",", TableCatalog.Tables.Select(t => Roster.AtTable(here, t.Key).Count));
            _tables.Update(sig, host =>
            {
                foreach (var table in TableCatalog.Tables)
                    BuildTable(host, table, Roster.AtTable(here, table.Key), Roster.TableSeats(s.Friends, table.Key));
            });
        }

        public override void Tick()
        {
            if (_state == null || Time.unscaledTime < _nextMinuteCheck) return;
            _nextMinuteCheck = Time.unscaledTime + 5f; // short: a rewarded video can finish loading a few seconds after the lobby opens
            Refresh(_state);
        }

        private void BuildReward(RectTransform host, bool ready, int left, string wait)
        {
            Ui.Spacer(host, 12);
            var card = W.Panel(host, Ui.Pad(16, 14), 0);
            var row = Ui.HStack(card, 12, null, TextAnchor.MiddleLeft, false);
            var col = Ui.VStack(row, 2, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, Loc.T("rewardCardTitle"), 17, Theme.TextPrimary, FontKind.Bold, TextAlignmentOptions.Left, false);
            var sub = ready ? Loc.T("rewardCardReady", ("chips", TableCatalog.FormatChips(AdReward.Chips)), ("left", left))
                : left == 0 ? Loc.T("rewardCardTomorrow") : Loc.T("routeReadyIn", ("time", wait));
            Ui.Text(col, sub, 13, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.TopLeft, true);
            if (ready) W.LightButton(row, "+" + TableCatalog.FormatChips(AdReward.Chips), G.WatchAdForChips);
        }

        /// <summary>Level, XP to the next one, and how many missions wait to be claimed; the whole poster opens Rewards.</summary>
        private void BuildProgress(RectTransform host, MetaProgress m, int missionsReady)
        {
            var level = m.Level;
            var card = Poster(host, "Level", Theme.DarkButtonTop, Theme.DarkButton, G.GoRewards);
            Ui.Text(card, Loc.T("levelN", ("level", level)), Type.H2, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink();
            Ui.Text(card, missionsReady > 0 ? Loc.T("missionsReady", ("n", missionsReady)) : Loc.T("vip_" + Levels.TierOf(level)),
                Type.BodySm, missionsReady > 0 ? Theme.Gold : Theme.TextMuted, TextAlignmentOptions.TopLeft);
            Ui.Spacer(card, 0, 1);
            var from = Levels.XpToReach(level);
            RewardsScreen.Bar(card, (m.Xp - from) / (float)(Levels.XpToReach(level + 1) - from));
        }

        /// <summary>A tall tile that opens something, lit from above.</summary>
        private static RectTransform Poster(RectTransform host, string name, Color top, Color foot, Action onTap)
        {
            var card = Ui.Card(host, foot, Theme.RadiusXxl, null, 0, Ui.Pad(Theme.Lg), Theme.Xxs, true, name);
            card.gameObject.AddComponent<FaceLight>().Top = top;
            card.MinSize(null, PosterHeight);
            card.MakePressable(onTap);
            card.GetComponent<Image>().raycastTarget = true;
            return card;
        }

        /// <summary>The room that suits the stack, over the photo, with the lobby's one gold button.</summary>
        private void BuildNext(RectTransform host, TableStake table)
        {
            Ui.Text(host, TitleOf(table), 60, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.Left, false).Shrink();
            Ui.Text(host, Facts(table), Type.Body, Theme.TextPrimary, TextAlignmentOptions.TopLeft);
            Ui.Spacer(host, Theme.Md);
            W.GoldButton(host, Loc.T("playNow"), () => G.EnterTable(table));
        }

        private static string TitleOf(TableStake table) => table.Key switch
        {
            "bronze" => Loc.T("gameBronzeTable"), "silver" => Loc.T("gameSilverTable"), "vip" => Loc.T("gameVipTable"),
            "trio" => Loc.T("gameTrioTable"), "headsup" => Loc.T("gameHeadsUpTable"), _ => table.Name,
        };

        /// <summary>The room's limits, and what is different about the smaller rooms; the classic ladder needs no note.</summary>
        private static string Facts(TableStake table)
        {
            var range = $"${TableCatalog.FormatChips(table.Min)} – ${TableCatalog.FormatChips(table.Max)}";
            var note = table.Key switch { "trio" => Loc.T("lobbyTrioNote"), "headsup" => Loc.T("lobbyHeadsUpNote"), _ => "" };
            return note.Length > 0 ? range + " · " + note : range;
        }

        private void BuildBonus(RectTransform host, AppState s, bool ready)
        {
            var now = DateTime.Now;
            var claimDay = DailyBonus.NextStreakDay(s.DailyBonusStreakDay, s.LastDailyBonusClaimAt, now);
            var reward = G.WithVip(DailyBonus.RewardForDay(claimDay));
            string sub;
            if (ready)
                sub = s.DailyBonusStreakDay > 0
                    ? Loc.Or("bonusDayOf", "Day {day} of your streak", ("day", claimDay))
                    : Loc.Or("bonusEveryDay", "+{chips} chips, every day", ("chips", TableCatalog.FormatChips(reward)));
            else sub = Loc.Or("bonusNextIn", "Next in {time}", ("time", _bonusLabel));

            // The poster is lit crimson only while there is something to take.
            var card = Poster(host, "DailyBonus", ready ? PosterTop : Theme.DarkButtonTop, ready ? PosterFoot : Theme.DarkButton, () => DailyBonusDialog.Show(G, Overlays));
            Ui.Text(card, Loc.Or("dailyBonus", "Daily bonus"), Type.H2, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink();
            Ui.Text(card, sub, Type.BodySm, ready ? Theme.LoseOnFelt : Theme.TextMuted, TextAlignmentOptions.TopLeft);
            Ui.Spacer(card, 0, 1);
            if (ready)
            {
                Ui.Text(card, "+" + TableCatalog.FormatChips(reward), Type.H1, Theme.TextPrimary, TextAlignmentOptions.Left, false);
                return;
            }
            var done = Ui.HStack(card, 4, null, TextAnchor.MiddleLeft, false);
            W.Icon(done, "check", 18, Theme.Win);
            Ui.Text(done, Loc.Or("claimed", "Claimed"), 15, Theme.Win, FontKind.Bold, TextAlignmentOptions.Left, false);
        }

        /// <summary>One room on its own cloth: its name and limits, who is at the table, and the way in.</summary>
        private void BuildTable(RectTransform host, TableStake table, System.Collections.Generic.IReadOnlyList<Friend> here,
            System.Collections.Generic.IReadOnlyList<Friend> seats)
        {
            var locked = !Levels.IsUnlocked(table.Key, G.Level);
            var cloth = Theme.ClothOf(table.Key);
            var card = Ui.Card(host, cloth.Dark, Theme.RadiusXxl, null, 0, Ui.Pad(Theme.Lg), Theme.Xs, true, "Table_" + table.Key);
            card.gameObject.AddComponent<FaceLight>().Top = cloth.Mid;
            Ui.Text(card, TitleOf(table), Type.H2, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink();
            var label = locked ? Loc.T("tableOpensAt", ("level", Levels.UnlockLevel(table.Key))) : Roster.PresenceLabel(here);
            Ui.Text(card, label.Length == 0 ? Facts(table) : Facts(table) + " · " + label, Type.BodySm,
                label.Length == 0 ? Theme.TextMutedOnFelt : Theme.GoldOnFelt, TextAlignmentOptions.TopLeft);

            var row = Ui.HStack(card, Theme.Sm, Ui.Pad(0, Theme.Xs, 0, 0), TextAnchor.MiddleLeft, false);
            var faces = Ui.HStack(row, Theme.Xs, null, TextAnchor.MiddleLeft, false, "Faces");
            faces.FlexW();
            if (seats.Count == 0) W.Portrait(faces, Gfx.Dealer, FaceSize, true);
            foreach (var f in seats) W.Face(faces, f, FaceSize, true);
            Action enter = () => G.EnterTable(table);
            // A locked room has no Play button; tapping it says which level opens it.
            if (!locked) W.LightButton(row, Loc.Or("play", "Play"), enter);
            card.MakePressable(enter);
            card.GetComponent<Image>().raycastTarget = true;
        }
    }
}
