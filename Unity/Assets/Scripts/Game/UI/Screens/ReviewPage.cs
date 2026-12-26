using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    /// <summary>Two stacked pages keep the filter and scroll position while reviewing a round.</summary>
    public static class ReviewPage
    {
        internal static string Room(string key) => Loc.T(key switch
        {
            "bronze" => "gameBronzeTable", "silver" => "gameSilverTable", "vip" => "gameVipTable",
            "trio" => "gameTrioTable", _ => "gameHeadsUpTable",
        });

        private static string Amount(long n) => (n < 0 ? "−$" : n > 0 ? "+$" : "$") + TableCatalog.FormatChips(Math.Abs(n));
        private static Color Ink(long n) => n < 0 ? Theme.LoseLight : n > 0 ? Theme.Win : Theme.Ivory;

        private static RectTransform Page(RectTransform safe, string title, Action close)
        {
            var page = Ui.VStack(safe, Theme.Md, Ui.Pad(Theme.Lg, Theme.Md)).Fill();
            var header = Ui.HStack(page, Theme.Md);
            W.CircleIconButton(header, "chevron_left", close, iconColor: Theme.Gold);
            Ui.Text(header, title, Type.H2, Theme.Ivory).rectTransform.FlexW();
            return page;
        }

        public static void Show(Overlays overlays, IReadOnlyList<RoundReview> reviews, bool fourColor)
        {
            overlays.Page((safe, close) =>
            {
                var page = Page(safe, Loc.T("reviewTitle"), close);
                if (reviews.Count == 0)
                {
                    EmptyState.Build(page, "replay", Loc.T("reviewTitle"), Loc.T("reviewEmpty"));
                    return;
                }
                var filters = new Dyn(Ui.VStack(page));
                W.Scroll(page, Ui.Pad(0), 0, true, false, out var scroll).FlexH();
                var body = new Dyn(Ui.VStack(scroll.content, Theme.Sm));
                void Filter(int sign)
                {
                    filters.Update(sign.ToString(), h => TabPills.Row(h,
                        (Loc.T("reviewAll"), sign == 0, () => Filter(0)),
                        (Loc.T("reviewGain"), sign == 1, () => Filter(1)),
                        (Loc.T("reviewLoss"), sign == -1, () => Filter(-1))));
                    body.Update(sign.ToString(), h =>
                    {
                        var rows = reviews.Where(r => sign == 0 || Math.Sign(r.Net) == sign).ToList();
                        if (rows.Count == 0)
                        {
                            Ui.Text(h, Loc.T("reviewNoMatch"), Type.Body, Theme.TextMuted, TextAlignmentOptions.Center);
                            return;
                        }
                        var total = rows.Sum(r => (long)r.Net);
                        var summary = Ui.HStack(h, Theme.Sm, Ui.Pad(Theme.Sm, Theme.Md));
                        Ui.Text(summary, Loc.T("reviewNet"), Type.Body, Theme.TextMuted).rectTransform.FlexW();
                        Ui.Text(summary, Amount(total), Type.Numeral(Type.H2.Size), Ink(total));
                        if (rows.Count >= 3) Chart(h, rows);
                        foreach (var r in rows) Entry(h, r, () => Replay(overlays, r, fourColor));
                    });
                    scroll.StopMovement();
                    scroll.content.anchoredPosition = Vector2.zero;
                }
                Filter(0);
            });
        }

        // Zero stays centered. Direction conveys gain/loss even without color.
        private static void Chart(RectTransform parent, List<RoundReview> newestFirst)
        {
            var chart = W.Panel(parent, Ui.Pad(Theme.Md), Theme.Sm);
            var plot = Ui.Node("NetByRound", chart).Size(null, Theme.Space48 * 2);
            var axis = Ui.Box(plot, Theme.BorderStrong, 0).rectTransform;
            axis.anchorMin = new Vector2(0, .5f);
            axis.anchorMax = new Vector2(1, .5f);
            axis.sizeDelta = new Vector2(0, 1);
            var peak = Math.Max(1, newestFirst.Max(r => Math.Abs((long)r.Net)));
            for (int i = 0; i < newestFirst.Count; i++)
            {
                var net = newestFirst[newestFirst.Count - 1 - i].Net;
                var x = (i + .5f) / newestFirst.Count;
                var bar = Ui.Box(plot, Ink(net), Theme.Xxs, "Net").rectTransform;
                bar.anchorMin = bar.anchorMax = new Vector2(Loc.IsRtl ? 1 - x : x, .5f);
                bar.pivot = new Vector2(.5f, net == 0 ? .5f : net > 0 ? 0 : 1);
                bar.sizeDelta = new Vector2(Theme.Sm, Mathf.Max(Theme.Xxs, Mathf.Abs((float)net) / peak * Theme.Space48));
            }
            var captions = Ui.HStack(chart);
            Ui.Text(captions, Loc.T("reviewOldest"), Type.Caption, Theme.TextMuted).rectTransform.FlexW();
            Ui.Text(captions, Loc.T("reviewNewest"), Type.Caption, Theme.TextMuted);
        }

        private static void Entry(RectTransform parent, RoundReview r, Action open)
        {
            var panel = W.Panel(parent, Ui.Pad(Theme.Md));
            var row = Ui.HStack(panel, Theme.Sm);
            W.Icon(row, "replay", Theme.Xl, Theme.Gold);
            var text = Ui.VStack(row, Theme.Xs).FlexW();
            Ui.Text(text, Room(r.Table), Type.Title, Theme.Ivory);
            Ui.Text(text, $"#{r.Number}  ·  {Loc.T("gameBet")} ${TableCatalog.FormatChips(r.Stake)}", Type.BodySm, Theme.TextMuted);
            Ui.Text(row, Amount(r.Net), Type.Numeral(Type.Title.Size), Ink(r.Net));
            var outer = (RectTransform)panel.parent;
            outer.name = "ReviewEntry";
            outer.MakePressable(open);
            outer.GetComponent<Image>().raycastTarget = true;
        }

        public static void Replay(Overlays overlays, RoundReview review, bool fourColor)
        {
            var frames = review.Frames();
            overlays.Page((safe, close) =>
            {
                var page = Page(safe, $"{Room(review.Table)}  #{review.Number}", close);
                var controls = new Dyn(Ui.VStack(page, Theme.Sm));
                W.Scroll(page, Ui.Pad(0), 0, true, false, out var scroll).FlexH();
                var table = new Dyn(Ui.VStack(scroll.content, Theme.Md));
                void Go(int index)
                {
                    var frame = frames[index];
                    controls.Update(index.ToString(), host =>
                    {
                        var row = Ui.HStack(host, Theme.Sm);
                        W.CircleIconButton(row, "chevron_left",
                            () => Go(index - 1), iconColor: Theme.Gold, ring: Theme.BorderStrong)
                            .GetComponent<Pressable>().Interactable = index > 0;
                        var step = Ui.VStack(row, Theme.Xs).FlexW();
                        var label = Loc.T(frame.Step switch
                        {
                            ReviewStep.Insurance => "gameInsure", ReviewStep.Split => "gameSplit",
                            ReviewStep.Hit => "gameHit", ReviewStep.Double => "gameDouble",
                            ReviewStep.Surrender => "gameSurrender", ReviewStep.Stand => "gameStand",
                            ReviewStep.Dealer => "gameDealer", ReviewStep.Result => "gameRoundResult", _ => "gameDeal",
                        });
                        Ui.Text(step, label, Type.Title, Theme.Gold, TextAlignmentOptions.Center);
                        Ui.Text(step, $"{index + 1} / {frames.Count}", Type.Caption, Theme.TextMuted, TextAlignmentOptions.Center);
                        var end = index == frames.Count - 1;
                        W.CircleIconButton(row, end ? "replay" : "chevron_right", () => Go(end ? 0 : index + 1),
                            iconColor: Theme.Gold, ring: Theme.Gold).name = "ReviewNext";
                        var progress = Ui.HStack(host, Theme.Xs);
                        for (int i = 0; i < frames.Count; i++)
                            Ui.Box(progress, i <= index ? Theme.Gold : Theme.Border, Theme.Xxs).rectTransform.Size(null, Theme.Xs).FlexW();
                    });
                    table.Update(index.ToString(), host => DrawFrame(host, review, frame, fourColor));
                    scroll.StopMovement();
                    scroll.content.anchoredPosition = Vector2.zero;
                }
                Go(0);
            });
        }

        private static void DrawFrame(RectTransform host, RoundReview review, ReviewFrame frame, bool fourColor)
        {
            var final = frame.Step == ReviewStep.Result;
            var board = W.Panel(host, Ui.Pad(Theme.Lg), Theme.Md, Theme.BorderStrong, Theme.FeltDark);
            Cards(board, "Maya", frame.Dealer, fourColor, frame.Dealer.Count == 1);
            W.Divider(board, Theme.Ivory.WithAlpha(.25f));
            for (int i = 0; i < frame.Hands.Count; i++)
            {
                var name = frame.Hands.Count == 1 ? Loc.T("orderYou") : Loc.T("handNumber", ("n", i + 1));
                if (final)
                {
                    var hand = review.Hands[i];
                    var result = hand.Status == HandStatus.Surrendered ? "handSurrendered" :
                        BlackjackRules.HandValue(hand.Cards) > 21 ? "handBust" :
                        review.Results[i] == RoundResult.Push ? "handPush" :
                        review.Results[i] == RoundResult.Loss ? "handLost" :
                        hand.Cards.Count == 2 && BlackjackRules.HandValue(hand.Cards) == 21 ? "handBlackjack" : "handYouWin";
                    var outcome = Loc.T(result);
                    name = frame.Hands.Count == 1 ? char.ToUpperInvariant(outcome[0]) + outcome.Substring(1) :
                        name + " · " + outcome;
                    if (hand.Doubled) name += " · " + Loc.T("handDoubled");
                }
                var active = frame.Hands.Count > 1 && frame.ActiveHand == i &&
                    (frame.Step == ReviewStep.Hit || frame.Step == ReviewStep.Stand || frame.Step == ReviewStep.Double);
                Cards(board, name, frame.Hands[i], fourColor, false, active);
            }
            if (!final) return;
            var bill = W.Panel(host, Ui.Pad(Theme.Lg), Theme.Sm);
            void Line(string key, string value, Color ink)
            {
                var row = Ui.HStack(bill, Theme.Sm);
                Ui.Text(row, Loc.T(key), Type.Body, Theme.TextMuted).rectTransform.FlexW();
                Ui.Text(row, value, Type.Numeral(Type.Title.Size), ink);
            }
            Line("gameYouBet", "$" + TableCatalog.FormatChips(review.Stake), Theme.Ivory);
            if (review.Side != SideGame.None) Ui.Text(bill, SideWager.Label(review.Side) + "   " + Amount(review.SideReturn - SideWager.Cost), Type.Body, Theme.Gold);
            if (review.Insurance > 0) Line("reviewInsurance", "$" + TableCatalog.FormatChips(review.Insurance), Theme.Ivory);
            if (review.Sweep > 0) Line("gameSweepPot", Amount(review.Sweep), Theme.Gold);
            W.Divider(bill);
            Line("gameRoundResult", Amount(review.Net), Ink(review.Net));
            var game = host.GetComponentInParent<AppRoot>()?.Controller;
            if (game != null)
            {
                var totals = string.Join(" / ", review.Hands.Select(h => BlackjackRules.HandValue(h.Cards)));
                var detail = $"{Loc.T("orderYou")} {totals}   ·   Maya {BlackjackRules.HandValue(review.Dealer)}";
                W.SeatButton(host, Loc.T("clubShare"), null, W.Finish.Felt,
                    () => ClubPage.ShareCard(game, $"{Room(review.Table)}  #{review.Number}", Amount(review.Net), detail),
                    height: W.SeatButtonShort, name: "ShareRound");
            }
        }

        internal static void Cards(RectTransform board, string name, IReadOnlyList<PlayingCard> cards,
            bool fourColor, bool hidden, bool active = false)
        {
            var line = Ui.HStack(board, Theme.Sm);
            Ui.Text(line, name, Type.Title, active ? Theme.Gold : Theme.Ivory).rectTransform.FlexW();
            var total = BlackjackRules.HandValue(cards);
            Ui.Text(line, total.ToString(), Type.Numeral(Type.H2.Size), total > 21 ? Theme.LoseLight : Theme.Gold);
            RectTransform row = null;
            for (int i = 0; i < cards.Count; i++)
            {
                if (i % 5 == 0) row = Ui.HStack(board, Theme.Xs);
                CardViews.Face(row, cards[i], Theme.Space48, Theme.Space48 * 1.45f, false, fourColor);
            }
            if (hidden) CardViews.Back(row, Theme.Space48, Theme.Space48 * 1.45f, false);
        }
    }
}
