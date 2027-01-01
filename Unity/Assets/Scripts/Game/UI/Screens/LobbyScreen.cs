using System;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The lobby: who you are and your balance, the daily bonus, and the tables.</summary>
    public sealed class LobbyScreen : ScreenView
    {
        private MayaStage _stage;
        private RectTransform _portrait;
        private TextMeshProUGUI _name;
        private CountUpText _balance;
        private RectTransform _avatarHost;
        private Dyn _avatar, _bonus, _reward, _tables, _club;
        private AppState _state;
        private float _nextMinuteCheck;
        private string _bonusLabel = "";

        public LobbyScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.Node("Lobby", parent).Fill();
            var column = Ui.VStack(Root, 0, null, TextAnchor.UpperCenter, true, "LobbyColumn").Fill();
            var top = Ui.Box(column, Theme.NavSurface, 0, "Wallet").rectTransform.Size(null, 56);
            var header = Ui.HStack(top, Theme.Md, Ui.Pad(Theme.Lg, Theme.Sm), TextAnchor.MiddleLeft, false, "Header").Fill();
            _avatarHost = Ui.Node("Avatar", header);
            _avatarHost.Size(40, 40);
            _avatar = new Dyn(_avatarHost);
            _name = Ui.Text(header, "", 17, Theme.TextPrimary, FontKind.SoraBold, TextAlignmentOptions.Left, false);
            _name.Shrink();
            _name.rectTransform.FlexW();
            // The balance is counted in chips, so it wears one, drawn like the ones on the felt.
            W.ChipDisc(header, Theme.ChipYellow, 22);
            var bal = Ui.Text(header, "0", 18, Theme.Gold, FontKind.SoraBold, TextAlignmentOptions.Right, false);
            _balance = CountUpText.Make(bal, 0);

            _portrait = Ui.Node("Welcome", column).Size(null, 192);
            _stage = MayaStage.Build(_portrait, G, false);
            var scroll = W.Scroll(column, Ui.Pad(Theme.Md, Theme.Sm, Theme.Md, Theme.Lg), 0, true, false, out var sr);
            scroll.Flex();
            var content = sr.content;
            _club = new Dyn(Ui.VStack(content, name: "Club"));
            _bonus = new Dyn(Ui.VStack(content, 0, null, TextAnchor.UpperLeft, true, "Bonus"));
            _reward = new Dyn(Ui.VStack(content, 0, null, TextAnchor.UpperLeft, true, "Reward"));
            var title = Ui.HStack(content, Theme.Md, Ui.Pad(Theme.Sm, Theme.Md), TextAnchor.MiddleCenter, false, "Rooms");
            Ui.Box(title, Theme.Gold.WithAlpha(.5f), 0).rectTransform.Size(null, 1).FlexW();
            Ui.Text(title, Loc.Or("sectionTables", "Tables").ToUpperInvariant(), Type.Button, Theme.Gold, TextAlignmentOptions.Center, false);
            Ui.Box(title, Theme.Gold.WithAlpha(.5f), 0).rectTransform.Size(null, 1).FlexW();
            _tables = new Dyn(Ui.VStack(content, Theme.Sm, null, TextAnchor.UpperLeft, true, "Tables"));
        }

        public override void Refresh(AppState s)
        {
            _state = s;
            _name.text = s.DisplayName;
            _balance.SetValue(s.Round.Chips);
            var initial = s.DisplayName.Trim().Length == 0 ? "?" : s.DisplayName.Trim().Substring(0, 1).ToUpperInvariant();
            _avatar.Update($"{initial}|{s.AvatarColor}", host => W.Avatar(host, initial, Theme.AvatarColorOf(s.AvatarColor), 40));

            var now = DateTime.Now;
            var club = G.Club;
            _club.Update($"{club.Day}|{club.Xp}|{club.Daily}|{club.Bank}|{club.BonusValue}|{Loc.Code}",
                h => ClubPage.Lobby(h, G, Overlays));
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

            var here = s.FriendsAreLive ? s.Friends : new Friend[0];
            var recommended = TableRecommendation.For(s.Round.Chips).Key;
            var sig = $"{recommended}|{s.Round.Duel}|{Loc.Code}|" + string.Join(",", TableCatalog.Tables.Select(t => Roster.AtTable(here, t.Key).Count));
            _tables.Update(sig, host =>
            {
                foreach (var table in TableCatalog.Tables)
                    BuildTable(host, table, Roster.AtTable(here, table.Key), table.Key == recommended);
            });
        }

        public override void Tick()
        {
            _stage.Layout(_portrait.rect.width, _portrait.rect.height);
            _stage.CheckLobby(Overlays.Any);
            if (_state == null || Time.unscaledTime < _nextMinuteCheck) return;
            _nextMinuteCheck = Time.unscaledTime + 5f; // short: a rewarded video can finish loading a few seconds after the lobby opens
            Refresh(_state);
        }

        private void BuildReward(RectTransform host, bool ready, int left, string wait)
        {
            Ui.Spacer(host, 12);
            var card = W.Panel(host, Ui.Pad(Theme.Md, Theme.Sm), 0);
            var row = Ui.HStack(card, 12, null, TextAnchor.MiddleLeft, false);
            var col = Ui.VStack(row, 2, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, Loc.T("rewardCardTitle"), 17, Theme.TextPrimary, FontKind.SoraBold, TextAlignmentOptions.Left, false);
            var sub = ready ? Loc.T("rewardCardReady", ("chips", TableCatalog.FormatChips(AdReward.Chips)), ("left", left))
                : left == 0 ? Loc.T("rewardCardTomorrow") : Loc.T("routeReadyIn", ("time", wait));
            Ui.Text(col, sub, 13, Theme.TextMuted, FontKind.Sora, TextAlignmentOptions.TopLeft, true);
            if (ready) W.GoldButton(row, "+" + TableCatalog.FormatChips(AdReward.Chips), G.WatchAdForChips, 12, 18, 15);
        }

        private void BuildBonus(RectTransform host, AppState s, bool ready)
        {
            var now = DateTime.Now;
            var claimDay = DailyBonus.NextStreakDay(s.DailyBonusStreakDay, s.LastDailyBonusClaimAt, now);
            var reward = DailyBonus.RewardForDay(claimDay);
            string sub;
            if (ready)
                sub = s.DailyBonusStreakDay > 0
                    ? Loc.Or("bonusDayOf", "Day {day} of your streak", ("day", claimDay))
                    : Loc.Or("bonusEveryDay", "+{chips} chips, every day", ("chips", TableCatalog.FormatChips(reward)));
            else sub = Loc.Or("bonusNextIn", "Next in {time}", ("time", _bonusLabel));

            var card = W.Panel(host, Ui.Pad(Theme.Md, Theme.Sm), 0);
            var row = Ui.HStack(card, 12, null, TextAnchor.MiddleLeft, false);
            var col = Ui.VStack(row, 2, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, Loc.Or("dailyBonus", "Daily bonus"), 17, Theme.TextPrimary, FontKind.SoraBold, TextAlignmentOptions.Left, false);
            Ui.Text(col, sub, 13, Theme.TextMuted, FontKind.Sora, TextAlignmentOptions.TopLeft, true);
            if (ready)
                W.GoldButton(row, "+" + TableCatalog.FormatChips(reward), () => DailyBonusDialog.Show(G, Overlays), 12, 18, 15);
            else
            {
                var done = Ui.HStack(row, 4, null, TextAnchor.MiddleCenter, false);
                W.Icon(done, "check", 18, Theme.Win);
                Ui.Text(done, Loc.Or("claimed", "Claimed"), 15, Theme.Win, FontKind.SoraSemiBold, TextAlignmentOptions.Left, false);
            }
        }

        private void BuildTable(RectTransform host, TableStake table, System.Collections.Generic.IReadOnlyList<Friend> here, bool recommended)
        {
            var label = Roster.PresenceLabel(here);
            var card = Ui.Card(host, Theme.Panel, Theme.RadiusLg, recommended ? Theme.Gold : Theme.BorderStrong, 1, Ui.Pad(Theme.Md, Theme.Md), 0, true, "Table_" + table.Key);
            var shell = (RectTransform)card.parent;
            var mask = Ui.Box(card, Color.white, Theme.RadiusLg, "CityMask");
            mask.rectTransform.IgnoreLayout().Fill();
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var skyline = Ui.Node("City", mask.transform).Fill().gameObject.AddComponent<VenueImage>();
            skyline.texture = Resources.Load<Texture2D>("Maya/Rooms");
            skyline.material = _stage.PreviewMaterial;
            skyline.uvRect = new Rect(0, .758f - .25f * MayaStage.Venue(table.Key), 1, .234f);
            skyline.raycastTarget = false;
            var row = Ui.HStack(card, Theme.Sm, null, TextAnchor.MiddleLeft, false);
            // Each room is marked by the chip its minimum bet is made of: the colour the player will be stacking there.
            W.ChipDisc(row, Theme.ChipColor(table.Min), 28);
            var col = Ui.VStack(row, 2, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            var title = table.Key switch
            {
                "bronze" => Loc.T("gameBronzeTable"), "silver" => Loc.T("gameSilverTable"), "vip" => Loc.T("gameVipTable"),
                "trio" => Loc.T("gameTrioTable"), "headsup" => Loc.T("gameHeadsUpTable"), _ => table.Name,
            };
            Ui.Text(col, title, Type.Title, Theme.TextPrimary, TextAlignmentOptions.Left, false).Shrink();
            var range = $"${TableCatalog.FormatChips(table.Min)} – ${TableCatalog.FormatChips(table.Max)}";
            // The smaller rooms say what is different about them; the classic ladder needs no note.
            var note = table.Key switch { "trio" => Loc.T("lobbyTrioNote"), "headsup" => Loc.T("lobbyHeadsUpNote"), _ => "" };
            if (table.Key == "headsup")
            {
                var duel = G.Round.Duel;
                note += " · " + Loc.T("duelTarget");
                if (!duel.Finished && duel.You + duel.Maya > 0) note += " · " + TableScreen.DuelLabel(duel);
            }
            if (note.Length > 0) range += " · " + note;
            Ui.Text(col, label.Length == 0 ? range : range + " · " + label, 13, label.Length == 0 ? Theme.TextPrimary : Theme.Gold,
                FontKind.Sora, TextAlignmentOptions.TopLeft, true);

            if (here.Count > 0)
            {
                var faces = Ui.HStack(row, -12, null, TextAnchor.MiddleLeft, false);
                foreach (var f in here.Take(3)) W.Avatar(faces, f.Initial, Theme.Gold, 28);
            }
            var tap = (Action)(() => G.EnterTable(table));
            W.GoldButton(row, Loc.Or("play", "Play"), tap, Theme.Sm, Theme.Lg, Type.Body.Size);
            shell.MakePressable(tap);
            shell.GetComponent<Image>().raycastTarget = true;
        }
    }
}
