using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>The modal surfaces: daily bonus, out of chips, how to play, confirm, and the coach card.</summary>
    public static class DailyBonusDialog
    {
        public static void Show(GameController g, Overlays overlays)
        {
            var s = g.State;
            var now = DateTime.Now;
            var ready = DailyBonus.IsReady(s.LastDailyBonusClaimAt, now);
            var day = DailyBonus.NextStreakDay(s.DailyBonusStreakDay, s.LastDailyBonusClaimAt, now);
            var reward = g.WithVip(DailyBonus.RewardForDay(day));

            overlays.Dialog((card, close) =>
            {
                var col = Ui.VStack(card, 0, null, TextAnchor.UpperCenter, true, "Bonus");
                W.Prize(col, "gift", 108);
                var amount = Ui.Text(col, "", 48, Theme.Gold, FontKind.Display, TextAlignmentOptions.Center, false);
                CountUpText.Make(amount, 0, "", true).SetValue(reward);
                Ui.Text(col, day > 1
                        ? Loc.Or("bonusKeepGoing", "Day {day} of your streak — keep it going", ("day", day))
                        : Loc.Or("bonusStartStreak", "Come back tomorrow to start a streak"),
                    Type.Body, Theme.TextMutedOnFelt, TextAlignmentOptions.Center);
                Ui.Spacer(col, Theme.Lg);

                // Four days, then two and the last one, twice as wide: its pile is the week's prize.
                var first = Ui.HStack(col, Theme.Sm, null, TextAnchor.MiddleCenter, true);
                for (var d = 1; d <= 4; d++) DayCell(first, g, d, day);
                Ui.Spacer(col, Theme.Sm);
                var second = Ui.HStack(col, Theme.Sm, null, TextAnchor.MiddleCenter, true);
                for (var d = 5; d <= DailyBonus.StreakDays; d++) DayCell(second, g, d, day);
                Ui.Spacer(col, Theme.Xl);
                if (ready) W.GoldButton(col, Loc.Or("bonusClaim", "Claim {chips} chips", ("chips", reward)), () => { g.ClaimDailyBonus(); close(); }, 18, 0, 20);
                else W.WoodButton(col, Loc.Or("bonusNextIn", "Next in {time}", ("time", DailyBonus.CountdownLabel(s.LastDailyBonusClaimAt.Value, now))), close, 18, 17);
            }, Loc.Or("dailyBonus", "Daily bonus"), report: "DailyBonus");
        }

        private static void DayCell(RectTransform row, GameController g, int day, int claimDay)
        {
            var banked = day < claimDay;
            var current = day == claimDay;
            var last = day == DailyBonus.StreakDays;
            var cell = W.Tile(row, current ? Theme.RibbonTop : Theme.TileTop, current ? Theme.RibbonFoot : Theme.TileFoot, Ui.Pad(Theme.Xxs, Theme.Sm), Theme.Xxs,
                current ? Theme.Gold : (Color?)null, "Day" + day);
            var outer = ((RectTransform)cell.parent).EqualW();
            // Two columns and the gap between them.
            if (last) { outer.FlexW(2f); outer.Ensure<LayoutElement>().preferredWidth = Theme.Sm; }
            Ui.Text(cell, Loc.T("dayN", ("n", day)), Type.Caption, current ? Theme.TextPrimary : Theme.TextMuted, TextAlignmentOptions.Center, false).Shrink();
            var pile = Ui.Node("Pile", cell);
            pile.Size(null, 46);
            W.Art(pile, "pile" + day, 46).rectTransform.PinCentre(Vector2.zero, new Vector2(46, 46));
            Ui.Text(cell, "+" + TableCatalog.FormatChips(g.WithVip(DailyBonus.RewardForDay(day))), Type.Numeral(15), current ? Theme.TextPrimary : Theme.Gold, TextAlignmentOptions.Center, false).Shrink();
            if (!banked) return;
            var tick = W.Dot(pile, 28, Theme.PlayBottom);
            tick.rectTransform.PinCentre(Vector2.zero, new Vector2(28, 28));
            W.Icon(tick.transform, "check", 20, Theme.TextPrimary).rectTransform.PinCentre(Vector2.zero, new Vector2(20, 20));
        }
    }

    /// <summary>What an event is, what it pays, and the way in.</summary>
    public static class EventDialog
    {
        public static void Show(GameController g, Overlays overlays, GameEvent e)
        {
            var left = g.CurrentMeta().PlaysLeft(e, Points.DayKeyOf(DateTime.Now));
            overlays.Dialog((card, close) =>
            {
                var col = Ui.VStack(card, 0, null, TextAnchor.UpperCenter, true, "Tournament");
                W.Prize(col, "trophy", 116);
                Ui.Spacer(col, Theme.Sm);
                Ui.Text(col, Loc.T(e.IsTournament ? "tournamentBody" : "eventBody_" + e.Key, ("hands", e.Hands),
                        ("stack", TableCatalog.FormatChips(e.Stack)), ("target", TableCatalog.FormatChips(e.Target))),
                    Type.Body, Theme.TextMutedOnFelt, TextAlignmentOptions.Center);
                Ui.Spacer(col, Theme.Lg);
                var podium = Ui.HStack(col, Theme.Sm, null, TextAnchor.LowerCenter, true, "Podium");
                if (e.IsTournament)
                {
                    Step(podium, e, 2, 84, false);
                    Step(podium, e, 1, 108, true);
                    Step(podium, e, 3, 68, false);
                }
                // One prize stands alone; a streak's climb with the hands won.
                else for (var i = 1; i <= e.Prizes.Length; i++) Step(podium, e, i, 68 + 8 * i, i == e.Prizes.Length);
                Ui.Spacer(col, Theme.Xl);
                if (left > 0) W.PlayButton(col, Loc.T("tournamentPlay", ("left", left)), null, () => { close(); g.StartEvent(e); }, 24);
                else W.WoodButton(col, Loc.T("tournamentTomorrow"), close, 15, 15);
            }, LobbyScreen.TitleOf(e.Table), report: "EventIntro");
        }

        private static void Step(RectTransform row, GameEvent e, int place, float height, bool top)
        {
            var metal = Theme.Medal(top ? 1 : e.IsTournament ? place : 2);
            var step = W.Tile(row, top ? Theme.RibbonTop : Theme.TileTop, top ? Theme.RibbonFoot : Theme.TileFoot, Ui.Pad(Theme.Xs, Theme.Sm), Theme.Xs, metal, "Place" + place);
            var outer = ((RectTransform)step.parent).EqualW();
            outer.MinSize(null, height);
            step.MinSize(null, height - 3f);
            step.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
            var medal = Ui.HStack(step, 0, null, TextAnchor.MiddleCenter, false);
            var disc = W.Dot(medal, 28, metal);
            Ui.Text(disc.transform, place.ToString(), new TextStyle(15, FontKind.Bold), Theme.GoldInk, TextAlignmentOptions.Center, false).rectTransform.Fill();
            Ui.Text(step, "+" + TableCatalog.FormatChips(e.Prizes[place - 1]), Type.Numeral(20), Theme.TextPrimary, TextAlignmentOptions.Center, false).Shrink();
        }
    }

    public static class OutOfChipsSheet
    {
        private sealed record Route(string Icon, string Title, string Detail, bool Ready, string Action, Action OnTap);

        public static void Show(GameController g, Overlays overlays)
        {
            var s = g.State;
            var now = DateTime.Now;
            var bonusReady = DailyBonus.IsReady(s.LastDailyBonusClaimAt, now);
            var rebuyReady = Core.Rebuy.IsReady(s.LastRebuyAt, now);
            var adCooled = AdReward.IsAvailable(s.LastAdRewardAt, s.AdRewardsToday, s.AdRewardsDayKey, now);
            g.Services.Analytics.LogEvent(Services.AnalyticsEvent.OutOfChips);
            if (g.RewardedOfferAvailable)
            {
                RewardedOfferSheet.Show(g, overlays);
                return;
            }

            var routes = new List<Route>
            {
                new Route("coin", Loc.Or("routeRebuy", "Table rebuy"),
                    rebuyReady ? Loc.Or("routeRebuyReady", "Tops your stack back up to {chips}", ("chips", TableCatalog.FormatChips(Core.Rebuy.Chips)))
                               : Loc.Or("routeReadyIn", "Ready in {time}", ("time", Core.Rebuy.CountdownLabel(s.LastRebuyAt.Value, now))),
                    rebuyReady, RewardedOfferSheet.FreeAction, g.Rebuy),
                new Route("video", Loc.Or("routeWatchAd", "Watch a video"),
                    !adCooled ? (AdReward.LeftToday(s.AdRewardsToday, s.AdRewardsDayKey, now) == 0 ? Loc.T("rewardCardTomorrow")
                        : Loc.Or("routeReadyIn", "Ready in {time}", ("time", AdReward.CountdownLabel(s.LastAdRewardAt.Value, now))))
                    : Loc.Or("routeWatchAdNone", "No video right now, try again soon"),
                    false, null, null),
                new Route("gift", Loc.Or("dailyBonus", "Daily bonus"),
                    bonusReady ? Loc.Or("routeBonusReady", "Waiting for you in the lobby")
                               : Loc.Or("routeNextIn", "Next in {time}", ("time", DailyBonus.CountdownLabel(s.LastDailyBonusClaimAt.Value, now))),
                    bonusReady, Loc.Or("routeClaimBonus", "Claim the daily bonus"), g.GoLobby),
                new Route("envelope", Loc.Or("routeInvite", "Invite a friend"),
                    Loc.Or("routeInviteDetail", "They join your race, you both get chips"), true,
                    Loc.Or("routeInviteAction", "Invite on WhatsApp"), g.ShareInviteWhatsApp),
            };
            // No ads or invites without the online services (the iOS build).
            if (!g.OnlineFeatures) routes.RemoveAll(r => r.Icon == "video" || r.Icon == "envelope");
            // Exactly one gold button, and only when something is available right now.
            var first = routes.FirstOrDefault(r => r.Ready);

            overlays.Sheet((sheet, close) =>
            {
                var col = Ui.VStack(sheet, 0, Ui.Pad(0, 6, 0, 0), TextAnchor.UpperCenter, true, "OutOfChips");
                if (routes.Count == 1) W.Prize(col, routes[0].Icon, 96);
                Ui.Text(col, Loc.Or("outOfChips", "Out of chips"), 36, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.Center, false);
                Ui.Spacer(col, 4);
                if (routes.Count > 1)
                    Ui.Text(col, Loc.Or("outOfChipsHint", "Here is every way to get back to the table."), 13, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.Center, true);
                Ui.Spacer(col, Theme.Lg);
                foreach (var route in routes)
                {
                    var tile = W.Tile(col, Theme.TileTop, Theme.TileFoot, Ui.Pad(Theme.Md, Theme.Sm), 0, null, "Route");
                    var row = Ui.HStack(tile, Theme.Md, null, TextAnchor.MiddleLeft, false);
                    var icon = W.Art(row, route.Icon, 44);
                    if (!route.Ready) icon.color = new Color(1f, 1f, 1f, 0.4f);
                    var text = Ui.VStack(row, 0, null, TextAnchor.MiddleLeft, true);
                    text.FlexW();
                    Ui.Text(text, route.Title, 15, route.Ready ? Theme.TextPrimary : Theme.TextMuted, FontKind.Bold, TextAlignmentOptions.Left, false);
                    Ui.Text(text, route.Detail, 13, Theme.TextMutedOnFelt, FontKind.Text, TextAlignmentOptions.TopLeft, true);
                    Ui.Spacer(col, Theme.Sm);
                }
                Ui.Spacer(col, Theme.Xs);
                if (first != null) W.GoldButton(col, first.Action, () => { close(); first.OnTap(); }, 16, 0, 17);
                else W.WoodButton(col, Loc.Or("backToLobby", "Back to the lobby"), () => { close(); g.ExitTable(); });
            }, report: "OutOfChips");
        }
    }

    /// <summary>The player-chosen "watch a video for chips" offer shown when the stack runs low. Dismissible; nothing plays unless tapped.</summary>
    public static class RewardedOfferSheet
    {
        public static string RebuyAction => Loc.T("videoRebuy", ("chips", TableCatalog.FormatChips(Core.Rebuy.Chips)));
        public static string FreeAction => Loc.T("freeRebuy", ("chips", TableCatalog.FormatChips(Core.Rebuy.Chips)));

        public static void Show(GameController g, Overlays overlays)
        {
            var rebuy = g.NeedsTableRebuy;
            var chips = TableCatalog.FormatChips(rebuy ? Core.Rebuy.Chips : AdReward.Chips);
            overlays.Sheet((sheet, close) =>
            {
                var col = Ui.VStack(sheet, 0, Ui.Pad(0, 6, 0, 0), TextAnchor.UpperCenter, true, "RewardedOffer");
                W.Prize(col, "video", 96);
                Ui.Spacer(col, Theme.Sm);
                Ui.Text(col, Loc.T("rewardOfferTitle"), 36, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.Center, false);
                Ui.Spacer(col, 4);
                Ui.Text(col, Loc.T(rebuy ? "videoRebuyBody" : "rewardOfferBody", ("chips", chips)), 15, Theme.TextMutedOnFelt, FontKind.Text, TextAlignmentOptions.Center, true);
                Ui.Spacer(col, Theme.Lg);
                W.GoldButton(col, rebuy ? RebuyAction : Loc.T("rewardWatchAction", ("chips", chips)), () =>
                {
                    close();
                    if (rebuy) g.WatchAdForRebuy(); else g.WatchAdForChips();
                }, 16, 0, 17);
                if (rebuy && Core.Rebuy.IsReady(g.State.LastRebuyAt, DateTime.Now))
                {
                    Ui.Spacer(col, Theme.Sm);
                    W.WoodButton(col, FreeAction, () => { close(); g.Rebuy(); });
                }
                Ui.Spacer(col, Theme.Sm);
                W.WoodButton(col, Loc.T("rewardNoThanks"), close);
            }, report: "RewardedOffer");
        }
    }

    /// <summary>How an event ended: the place, the goal or the streak, and the prize, or that it was left early.</summary>
    public static class EventResultDialog
    {
        private static string LineOf(EventResult r)
        {
            if (r.Place == 0) return Loc.T("tournamentLeft");
            return r.Event.Goal switch
            {
                EventGoal.ReachTarget => Loc.T(r.Place == 1 ? "eventReached" : "eventMissed", ("target", TableCatalog.FormatChips(r.Event.Target))),
                EventGoal.WinStreak => Loc.T("eventStreakDone", ("wins", r.Wins), ("target", r.Event.Target)),
                _ => Loc.T("tournamentPlace", ("place", r.Place), ("of", r.Event.Table.Opponents + 1)),
            };
        }

        public static void Show(Overlays overlays, EventResult result)
        {
            var prize = result.Prize;
            overlays.Dialog((card, close) =>
            {
                var col = Ui.VStack(card, 0, null, TextAnchor.UpperCenter, true, "TournamentResult");
                W.Prize(col, prize > 0 ? "trophy" : "medal", 108, prize > 0 ? (Color?)null : Color.white.WithAlpha(0.12f));
                Ui.Spacer(col, Theme.Sm);
                Ui.Text(col, LineOf(result), Type.Body, Theme.TextMutedOnFelt, TextAlignmentOptions.Center, true);
                if (prize > 0)
                {
                    Ui.Spacer(col, Theme.Sm);
                    Ui.Text(col, "+" + TableCatalog.FormatChips(prize), Type.Numeral(48), Theme.Gold, TextAlignmentOptions.Center, false);
                }
                Ui.Spacer(col, Theme.Lg);
                W.GoldButton(col, Loc.T("tournamentOk"), close, 16, 0, 17);
            }, LobbyScreen.TitleOf(result.Event.Table), report: "EventResult");
        }
    }

    public static class HowToPlaySheet
    {
        public static void Show(Overlays overlays)
        {
            overlays.Sheet((sheet, close) =>
            {
                var head = Ui.HStack(sheet, 0, Ui.Pad(4, 2, 0, 6), TextAnchor.MiddleLeft, false);
                var title = Ui.Text(head, Loc.T("howToPlayLabel"), 36, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.Left, false);
                title.rectTransform.FlexW();
                W.IconButton(head, "close", close);

                var scrollRoot = W.Scroll(sheet, Ui.Pad(4, 4, 4, 28), 18, true, false, out var scrollRect);
                scrollRoot.Size(null, 560);
                var content = scrollRect.content;
                foreach (var section in Guide.Sections)
                {
                    var block = Ui.VStack(content, 7, null, TextAnchor.UpperLeft, true);
                    Ui.Text(block, Loc.Joined(section.TitleKeys).ToUpperInvariant(), 12, Theme.Gold, FontKind.Bold, TextAlignmentOptions.Left, true, 1.2f);
                    foreach (var key in section.BodyKeys)
                        Ui.Text(block, Loc.T(key), 15, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.TopLeft, true, 0, 14);
                }
            }, 0.9f, report: "HowToPlay");
        }
    }

    public static class ConfirmDialog
    {
        public static void Show(Overlays overlays, string title, string message, string confirmLabel, Action onConfirm,
            string cancelLabel = null, bool destructive = false)
        {
            overlays.Dialog((card, close) =>
            {
                var col = Ui.VStack(card, Theme.Md, null, TextAnchor.UpperLeft, true, "Confirm");
                Ui.Text(col, title, 28, Theme.TextPrimary, FontKind.Display, TextAlignmentOptions.TopLeft, true);
                Ui.Text(col, message, 15, Theme.TextMutedOnFelt, FontKind.Text, TextAlignmentOptions.TopLeft, true, 0, 14);
                var row = Ui.HStack(col, Theme.Sm, Ui.Pad(0, Theme.Sm, 0, 0), TextAnchor.MiddleCenter, true);
                W.SeatButton(row, cancelLabel ?? Loc.Or("cancel", "Cancel"), null, W.Finish.Wood, close, true, W.SeatButtonShort).EqualW();
                W.SeatButton(row, confirmLabel, null, destructive ? W.Finish.Loss : W.Finish.Gold, () => { close(); onConfirm(); }, true, W.SeatButtonShort).EqualW();
            }, report: "Confirm");
        }
    }

    /// <summary>The coached first hands' card, shown above the active panel until the tutorial is done or skipped.</summary>
    public static class CoachCard
    {
        /// <param name="onSheet">
        /// True when the result sheet draws the lesson on its own surface. The card's own translucent
        /// background is dropped there: a second card above the sheet floats over the felt, and the seat
        /// nameplates and the hero's cards read through it.
        /// </param>
        public static void Build(RectTransform host, AppState s, GameController g, Overlays overlays, bool onSheet = false)
        {
            var r = s.Round;
            var tip = Tutorial.Active(s.TutorialDismissed, s.Screen == AppScreen.Table, s.TutorialRoundsSeen, r.Phase,
                r.MessageType == MessageType.Push, r.Stake);
            if (tip == null) return;
            // At the result the sheet carries the lesson; the panel above it stays empty.
            if (!onSheet && r.Phase == RoundPhase.Settlement) return;

            var minimum = "$" + TableCatalog.FormatChips(r.Stake?.Min ?? TableCatalog.ChipDenoms[0]);
            var body = tip.UsesMinimum ? Loc.T(tip.BodyKey, ("min", minimum)) : Loc.T(tip.BodyKey);
            var lesson = s.TutorialRoundsSeen;

            var card = onSheet
                ? Ui.VStack(host, 0, Ui.Pad(0, Theme.Sm, 0, 0), TextAnchor.UpperLeft, true, "Coach")
                : Ui.Card(host, Theme.Panel, Theme.RadiusLg, Color.white.WithAlpha(0.08f), 1, Ui.Pad(Theme.Md, Theme.Sm), 0, true, "Coach");
            // One row carries the lesson's title, its progress dots and the two links, so the coached hands keep the felt
            // (and its cards) as large as the room allows; the dots say which of the three hands this is.
            var head = Ui.HStack(card, 8, null, TextAnchor.MiddleLeft, false);
            var left = Ui.HStack(head, 8, null, TextAnchor.MiddleLeft, false);
            left.FlexW();
            var titleCol = Ui.VStack(left, 0, null, TextAnchor.MiddleLeft, true, "Title");
            titleCol.FlexW();
            Ui.Text(titleCol, Loc.Joined(tip.TitleKeys), 15, Theme.TextPrimary, FontKind.Bold, TextAlignmentOptions.Left, true);
            var dots = Ui.HStack(left, 4, null, TextAnchor.MiddleLeft, false, "Progress");
            for (var i = 0; i < Tutorial.Rounds; i++) W.Dot(dots, 6, i <= lesson ? Theme.Gold : Theme.Border);
            Link(head, Loc.T("coachRules"), () => HowToPlaySheet.Show(overlays), Theme.Gold);
            Link(head, Loc.T("coachSkip"), g.SkipTutorial, Theme.TextMuted);
            Ui.Text(card, body, 13, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.TopLeft, true, 0, 6);
            if (!onSheet) Ui.Spacer(host, 8);
        }

        /// <summary>A small text link with a full 48x48 hit area around it.</summary>
        private static void Link(RectTransform parent, string label, Action onTap, Color color)
        {
            var box = Ui.VStack(parent, 0, Ui.Pad(Theme.Sm, 0), TextAnchor.MiddleCenter, false, "Link");
            box.MinSize(Theme.MinTarget, Theme.MinTarget);
            Ui.Text(box, label, Type.Caption.WithFont(FontKind.Bold), color, TextAlignmentOptions.Center, false);
            box.MakePressable(onTap);
        }
    }

    public static class TabPills
    {
        public static void Row(Transform parent, params (string label, bool active, Action onTap)[] items)
        {
            // One dark trough; the open tab is a gold key standing in it.
            var bar = Ui.Card(parent, Theme.BarTrack, Theme.RadiusLg, Theme.TileTop, 1.5f, Ui.Pad(Theme.Xxs), 0, true, "Tabs");
            var row = Ui.HStack(bar, Theme.Xxs, null, TextAnchor.MiddleCenter, true, "Row");
            foreach (var item in items)
            {
                var key = Ui.Card(row, item.active ? Theme.GoldBottom : Color.clear, Theme.RadiusMd, null, 0, Ui.Pad(Theme.Xs, 0), 0, true, "Tab");
                if (item.active) key.gameObject.AddComponent<FaceLight>().Top = Theme.GoldTop;
                key.EqualW();
                key.MinSize(null, Theme.MinTarget);
                var stack = key.GetComponent<VerticalLayoutGroup>();
                stack.childAlignment = TextAnchor.MiddleCenter;
                stack.childForceExpandWidth = true;
                Ui.Text(key, item.label, new TextStyle(15, FontKind.Bold), item.active ? Theme.GoldInk : Theme.TextMuted, TextAlignmentOptions.Center, false).Shrink();
                key.MakePressable(item.onTap);
                key.GetComponent<Image>().raycastTarget = true;
            }
        }
    }

    public static class EmptyState
    {
        public static void Build(Transform parent, string art, string title, string message, string actionLabel = null,
            Action onAction = null, bool linkStyle = false)
        {
            var card = W.Panel(parent, Ui.Pad(Theme.Lg, Theme.Xxl), Theme.Md);
            card.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
            W.Art(Ui.HStack(card, 0, null, TextAnchor.MiddleCenter, false), art, 84);
            Ui.Text(card, title, 17, Theme.TextPrimary, FontKind.Bold, TextAlignmentOptions.Center, true);
            Ui.Text(card, message, 13, Theme.TextMuted, FontKind.Text, TextAlignmentOptions.Center, true, 0, 6);
            if (actionLabel != null && onAction != null)
            {
                if (linkStyle) W.TextLink(card, actionLabel, onAction, Theme.Gold, 15);
                else W.GoldButton(card, actionLabel, onAction, Theme.Lg, 0, 16);
            }
        }
    }
}
