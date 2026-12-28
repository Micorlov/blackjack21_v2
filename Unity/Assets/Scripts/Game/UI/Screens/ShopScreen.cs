using System;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The shop: every way to more chips (none of them for money) and the card backs chips can buy.</summary>
    public sealed class ShopScreen : ScreenView
    {
        private Dyn _body;
        private AppState _state;
        private float _nextCheck;

        public ShopScreen(GameController g, Overlays o) : base(g, o) { }

        public override void Build(RectTransform parent)
        {
            Root = Ui.Node("Shop", parent).Fill();
            var scroll = W.Scroll(Root, Ui.Pad(Theme.Lg, Theme.Md, Theme.Lg, Theme.Xxl), 0, true, false, out var sr);
            scroll.Fill();
            _body = new Dyn(Ui.VStack(sr.content, 0, null, TextAnchor.UpperLeft, true, "Body"));
        }

        public override void Refresh(AppState s)
        {
            _state = s;
            var m = G.CurrentMeta();
            var now = DateTime.Now;
            var sig = string.Join("|", m.Level, m.CardBack, G.Club.Back, string.Join(",", m.OwnedBacks), s.Round.Chips, G.RewardedOfferAvailable, VideoLine(s, now), BonusLine(s, now), Loc.Code);
            _body.Update(sig, host => BuildBody(host, s, m, now));
        }

        public override void Tick()
        {
            // A rewarded video can finish loading while the tab is open; its row must notice.
            if (_state == null || Time.unscaledTime < _nextCheck) return;
            _nextCheck = Time.unscaledTime + 5f;
            Refresh(_state);
        }

        private void BuildBody(RectTransform host, AppState s, MetaProgress m, DateTime now)
        {
            W.PageHead(host, "shop", Loc.T("sectionStore"));
            // Chips are never sold for money: a short video the player chooses to watch, the daily bonus, or a friend.
            var bonusReady = DailyBonus.IsReady(s.LastDailyBonusClaimAt, now);
            if (G.OnlineFeatures) Offer(host, "video", Loc.T("storeChipsTitle", ("chips", TableCatalog.FormatChips(AdReward.Chips))), VideoLine(s, now),
                Theme.NightTop, Theme.NightFoot, Loc.T("storeWatch"), G.RewardedOfferAvailable, G.WatchAdForChips);
            Offer(host, "gift", Loc.Or("dailyBonus", "Daily bonus"), BonusLine(s, now),
                Theme.RibbonTop, Theme.RibbonFoot, Loc.T("collect"), bonusReady, () => DailyBonusDialog.Show(G, Overlays));
            if (G.OnlineFeatures) Offer(host, "envelope", Loc.Or("routeInvite", "Invite a friend"), Loc.Or("routeInviteDetail", "They join your race, you both get chips"),
                Theme.SeaTop, Theme.SeaFoot, Loc.T("inviteButtonShare"), true, G.ShareInviteSheet);

            Ui.Spacer(host, Theme.Md);
            W.SectionLabel(host, Loc.T("storeBacks"));
            RectTransform line = null;
            var n = 0;
            foreach (var back in CardBacks.All)
            {
                if (n > 0 && n % 3 == 0) Ui.Spacer(host, Theme.Sm);
                if (n++ % 3 == 0) line = Ui.HStack(host, Theme.Sm, null, TextAnchor.UpperCenter, true);
                BackTile(line, back, m);
            }
            for (; n % 3 != 0; n++) Ui.Node("Gap", line).EqualW();
        }

        private string VideoLine(AppState s, DateTime now)
        {
            var left = AdReward.LeftToday(s.AdRewardsToday, s.AdRewardsDayKey, now);
            if (G.RewardedOfferAvailable) return Loc.T("storeChipsReady", ("left", left));
            if (left == 0) return Loc.T("rewardCardTomorrow");
            return s.LastAdRewardAt.HasValue && !AdReward.IsReady(s.LastAdRewardAt, now)
                ? Loc.T("routeReadyIn", ("time", AdReward.CountdownLabel(s.LastAdRewardAt.Value, now)))
                : Loc.T("routeWatchAdNone");
        }

        private string BonusLine(AppState s, DateTime now)
        {
            if (!DailyBonus.IsReady(s.LastDailyBonusClaimAt, now))
                return Loc.Or("bonusNextIn", "Next in {time}", ("time", DailyBonus.CountdownLabel(s.LastDailyBonusClaimAt.Value, now)));
            var day = DailyBonus.NextStreakDay(s.DailyBonusStreakDay, s.LastDailyBonusClaimAt, now);
            return Loc.Or("bonusEveryDay", "+{chips} chips, every day", ("chips", TableCatalog.FormatChips(G.WithVip(DailyBonus.RewardForDay(day)))));
        }

        /// <summary>One way to more chips, in its own colour, with its button.</summary>
        private static void Offer(RectTransform host, string art, string title, string line, Color top, Color foot, string action, bool ready, Action onTap)
        {
            var card = W.Tile(host, top, foot, Ui.Pad(Theme.Md), 0, null, "Offer_" + art);
            var row = Ui.HStack(card, Theme.Md, null, TextAnchor.MiddleLeft, false);
            W.Art(row, art, 68);
            var col = Ui.VStack(row, Theme.Xxs, null, TextAnchor.MiddleLeft, true);
            col.FlexW();
            Ui.Text(col, title, Type.Title, Theme.TextPrimary, TextAlignmentOptions.Left);
            Ui.Text(col, line, Type.BodySm, Theme.TextMutedOnFelt);
            W.GoldButton(row, action, onTap, 14, 16, 15, ready);
            Ui.Spacer(host, Theme.Sm);
        }

        private void BackTile(RectTransform row, CardBackDef back, MetaProgress m)
        {
            var owned = CardBacks.Owns(m, back, m.Level);
            var chosen = m.CardBack == back.Id && G.Club.Back == 0; // a Club back covers the shop's
            var card = W.Tile(row, Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Xs, Theme.Md, Theme.Xs, Theme.Md), Theme.Sm, chosen ? Theme.Gold : (Color?)null, "Back_" + back.Id);
            var tile = (RectTransform)card.parent;
            tile.EqualW().MinSize(0); // equal, however long the price
            var fan = Ui.Node("Fan", card);
            fan.Size(null, 84);
            // Two cards of the pack, fanned.
            for (var i = -1; i <= 1; i += 2)
            {
                var one = RewardsScreen.CardBackPicture(fan, back, 52);
                one.PinCentre(new Vector2(i * 11, 0), new Vector2(52, 75));
                one.localRotation = Quaternion.Euler(0, 0, -i * 8);
            }
            Ui.Text(card, Loc.T("back_" + back.Id), new TextStyle(15, FontKind.Bold), Theme.TextPrimary, TextAlignmentOptions.Center, false).Shrink();
            var canTap = !chosen && (owned || back.Price > 0);
            if (!owned && back.Price > 0) W.ChipAmount(card, TableCatalog.FormatChips(back.Price), null, 15);
            else
            {
                var status = chosen ? Loc.T("backInUse") : owned ? Loc.T("backUse") : back.Level > 1 ? Loc.T("backAtLevel", ("level", back.Level)) : Loc.T("backSeason");
                Ui.Text(card, status, Type.BodySm.WithFont(FontKind.Bold), chosen ? Theme.Win : canTap ? Theme.Gold : Theme.TextMuted, TextAlignmentOptions.Center, false).Shrink().rectTransform.MinSize(null, 20);
            }
            if (!canTap) return;
            tile.MakePressable(() =>
            {
                if (owned) { G.ChooseCardBack(back.Id); return; }
                ConfirmDialog.Show(Overlays, Loc.T("backBuyTitle", ("name", Loc.T("back_" + back.Id))),
                    Loc.T("backBuyBody", ("chips", TableCatalog.FormatChips(back.Price))), Loc.T("backBuy"), () => G.ChooseCardBack(back.Id));
            });
        }
    }
}
