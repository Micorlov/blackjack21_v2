using System;
using System.Collections;
using System.Linq;
using Blackjack.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack.Game.UI
{
    public static partial class ClubPage
    {
        private static void Arcade(GameController g, Overlays o)
        {
            o.Page((safe, close) =>
            {
                var h = Body(safe, close, L("Arcade"));
                Note(h, L("ArcadeNote"));
                for (int i = 0; i < BonusRound.Count; i += 2)
                {
                    var row = Ui.HStack(h, Theme.Sm);
                    for (int j = i; j < i + 2; j++)
                    {
                        var kind = (BonusKind)j;
                        Button(row, L("Game" + j), () => Bonus(g, o, practice: kind), false, "Arcade" + j).FlexW();
                    }
                }
            });
        }

        public static void Bonus(GameController g, Overlays o, Action done = null, BonusKind? practice = null)
        {
            BonusRound NewGame() => practice.HasValue ?
                new BonusRound(practice.Value, 1, new System.Random(g.PracticeSeed())) : g.StartBonus();
            var game = NewGame();
            if (game == null) return;
            o.Page((safe, close) =>
            {
                var h = Body(safe, close, L("Game" + (int)game.Kind));
                Note(h, practice.HasValue ? L("ArcadeNote") : L("SafeNote") + "  " + Prize(game.Profit));
                var dyn = new Dyn(Ui.VStack(h, Theme.Md));
                int revision = 0;
                void Draw()
                {
                    int current = ++revision;
                    dyn.Update(revision.ToString(), host =>
                    {
                        var panel = W.Panel(host, Ui.Pad(Theme.Lg), Theme.Md, Theme.Gold, Theme.FeltDark);
                        Title(panel, L("Rule" + (int)game.Kind));
                        var shown = game.Done;
                        void Pick(int n)
                        {
                            if (revision != current) return;
                            if (practice.HasValue ? game.Choose(n) : g.PickBonus(game, n)) Draw();
                        }
                        void Options(params string[] labels)
                        {
                            if (shown) return;
                            RectTransform row = null;
                            for (int i = 0; i < labels.Length; i++)
                            {
                                if (i % 3 == 0) row = Ui.HStack(host, Theme.Sm);
                                int n = i;
                                var b = Button(row, labels[i], () => Pick(n), i == 0, "Pick" + n).FlexW();
                                b.GetComponent<Pressable>().Interactable = game.First != i;
                            }
                        }
                        RectTransform Cards() => Ui.HStack(panel, Theme.Sm, align: TextAnchor.MiddleCenter);
                        void Card(RectTransform row, int id, bool face)
                        {
                            const float w = Theme.Space48;
                            if (!face) { CardViews.Back(row, w, w * 1.45f, false); return; }
                            var suit = new[] { "♠", "♥", "♣", "♦" }[id / 13];
                            CardViews.Face(row, new PlayingCard(BlackjackRules.Ranks[id % 13], suit), w, w * 1.45f, false, g.State.FourColorDeck);
                        }
                        void Number(string value) => Ui.Text(panel, value, Type.H2, Theme.Gold, TextAlignmentOptions.Center);
                        switch (game.Kind)
                        {
                            case BonusKind.HighCard:
                                Card(Cards(), game.Card(0), true);
                                var picks = Cards();
                                for (int i = 0; i < 3; i++) Card(picks, game.Card(i + 1), shown);
                                Options("1", "2", "3");
                                if (shown) Number("#" + (game.Pick + 1));
                                break;
                            case BonusKind.Color:
                                Card(Cards(), game.Card(0), shown);
                                Options(L("Red"), L("Black"));
                                break;
                            case BonusKind.Higher:
                            case BonusKind.Inside:
                                bool inside = game.Kind == BonusKind.Inside;
                                var row = Cards();
                                Card(row, game.Card(0), true);
                                if (inside) Card(row, game.Card(1), true);
                                Card(row, game.Card(inside ? 2 : 1), shown);
                                Options(L(inside ? "Inside" : "Higher"), L(inside ? "Outside" : "Lower"));
                                break;
                            case BonusKind.Quick21:
                                Line(panel, "Maya", shown ? game.Dealer21.ToString() : "?");
                                var dealer = Cards();
                                Card(dealer, game.Card(3), true);
                                Card(dealer, game.Card(4), shown);
                                if (shown && game.DealerHits) Card(dealer, game.Card(5), true);
                                Line(panel, Loc.T("orderYou"), game.Player21.ToString());
                                var hand = Cards();
                                Card(hand, game.Card(0), true);
                                Card(hand, game.Card(1), true);
                                if (game.Pick == 0) Card(hand, game.Card(2), true);
                                Options(Move('H'), Move('S'));
                                break;
                            case BonusKind.Dice:
                                Line(panel, "Maya", game.Die(2) + " + " + game.Die(3));
                                Line(panel, Loc.T("orderYou"), game.Die(0) + " + " + game.Die(1));
                                Options("#1", "#2", L("Keep"));
                                break;
                            case BonusKind.Memory:
                                for (int start = 0; start < 6; start += 3)
                                {
                                    var tiles = Cards();
                                    for (int i = start; i < start + 3; i++)
                                        Card(tiles, game.Tile(i) * 13 + 12, game.Step == 0 || shown || game.First == i);
                                }
                                if (game.Step == 0) Options(L("Ready"));
                                else Options("1", "2", "3", "4", "5", "6");
                                break;
                            case BonusKind.Safe:
                                if (shown) Number(L("Trap") + " #" + (game.Trap + 1));
                                else Number(game.Step + " / 2");
                                Options("1", "2", "3", "4", "5");
                                break;
                            case BonusKind.Ace:
                                var ace = Cards();
                                for (int i = 0; i < 3; i++)
                                    Card(ace, game.AceCard(i, game.Step == 0), shown || game.Step == 0);
                                if (game.Step == 0) Options(L("Ready"));
                                else
                                {
                                    for (int i = 0; i < BonusRound.Swaps; i++)
                                        Line(panel, L("Swap") + " " + (i + 1), (game.SwapLeft(i) + 1) + " / " + (game.SwapRight(i) + 1));
                                    Options("1", "2", "3");
                                }
                                break;
                            case BonusKind.CountChips:
                                if (game.Step == 0 || shown)
                                    Number(string.Join(" + ", Enumerable.Range(0, 5).Select(i => game.Tile(i))));
                                if (shown) Number("= " + game.Sum);
                                if (game.Step == 0) Options(L("Ready"));
                                else Options(game.Answer(0).ToString(), game.Answer(1).ToString(), game.Answer(2).ToString());
                                break;
                            case BonusKind.Gold:
                                int at = shown ? game.Pick : 0;
                                var track = Ui.HStack(panel, Theme.Xs);
                                var bars = new Image[10];
                                for (int i = 0; i < 10; i++)
                                {
                                    bars[i] = Ui.Box(track, Theme.Border, Theme.Xs);
                                    bars[i].rectTransform.Size(null, Theme.Space48).FlexW();
                                }
                                IEnumerator Sweep()
                                {
                                    var start = Time.unscaledTime;
                                    while (track && track.gameObject.activeInHierarchy && current == revision)
                                    {
                                        if (!shown) at = Mathf.RoundToInt(Mathf.PingPong((Time.unscaledTime - start) * (g.Club.ReducedMotion ? 4 : 8), 9));
                                        for (int i = 0; i < bars.Length; i++)
                                            bars[i].color = i == at ? Color.white : Math.Abs(i - game.Target) <= 1 ? Theme.Gold : Theme.Border;
                                        if (shown) yield break;
                                        yield return null;
                                    }
                                }
                                g.StartCoroutine(Sweep());
                                if (!shown) Button(host, L("Stop"), () => Pick(at), true, "StopGold");
                                break;
                            case BonusKind.Last:
                                Number(game.Remaining.ToString());
                                if (game.Taken > 0) Note(panel, "Maya   −" + game.Taken);
                                if (game.Remaining == 1) Options("1");
                                else Options("1", "2");
                                break;
                        }
                        if (!shown) return;
                        var outcome = game.Tied ? "gamePush" : game.Extra > 0 ? "gameWin" : "gameLose";
                        Title(host, Loc.T(outcome) + (!practice.HasValue && game.Extra > 0 ? "  " + Prize(game.Extra) : ""));
                        if (practice.HasValue) Button(host, Loc.T("duelRematch"), () => { game = NewGame(); Draw(); }, true);
                        Button(host, L("Done"), close, !practice.HasValue);
                    });
                }
                Draw();
            }, done);
        }
    }
}
