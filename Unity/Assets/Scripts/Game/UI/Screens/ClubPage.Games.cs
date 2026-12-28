using System;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game.Services;
using TMPro;
using UnityEngine;

namespace Blackjack.Game.UI
{
    public static partial class ClubPage
    {
        public static string Move(char choice) => Loc.T(choice switch
        {
            'S' => "gameStand", 'P' => "gameSplit", 'D' => "gameDouble", 'R' => "gameSurrender", _ => "gameHit",
        });

        private static void Play(GameController g, Overlays o, ClubMode mode, Action done = null)
        {
            var practice = mode == ClubMode.Practice;
            var cup = mode == ClubMode.Cup;
            var limit = cup ? ClubGames.CupCount : ClubGames.DailyCount;
            var sound = g.Services.Sound as UnitySoundService;
            bool daily = !cup && !practice;
            var name = L(practice ? "Practice" : cup ? "Cup" : "Daily");
            o.Page((safe, close) =>
            {
                var content = Body(safe, close, name);
                if (daily && g.Club.Daily.Length < limit)
                {
                    var who = g.State.SignedIn ? g.State.DisplayName.Split(' ')[0] + ", can" : "Can";
                    Title(content, "Maya’s challenge");
                    Note(content, who + " you beat me three times in five hands?");
                }
                var dyn = new Dyn(Ui.VStack(content, Theme.Md));
                int rev = 0, seed = 0;
                string moves = "";
                var opponents = cup ? ClubGames.Rivals(g.ClubDay) : null;
                int period = cup ? g.ClubDay / 7 : g.ClubDay;
                void Start()
                {
                    var c = g.Club;
                    int count = cup ? c.Cup.Length : c.Daily.Length;
                    if (!practice && count == limit) { Summary(); return; }
                    seed = practice ? g.PracticeSeed() : ClubGames.Seed(c.Day, cup, count);
                    moves = practice ? "" : cup ? c.CupMoves : c.DailyMoves;
                    Deal();
                }
                void Deal()
                {
                    var r = g.PlayClubHand(mode, seed, moves);
                    if (r == null) { close(); return; }
                    var final = r.Phase == RoundPhase.Settlement;
                    var c = g.Club;
                    var scores = cup ? c.Cup : c.Daily;
                    dyn.Update((++rev).ToString(), h =>
                    {
                        if (!practice)
                        {
                            Line(h, L("Wins") + "  " + ClubGames.Score(scores),
                                $"{scores.Length + (final ? 0 : 1)} / {limit}");
                            Progress(h, (float)scores.Length / limit);
                        }
                        var board = W.Panel(h, Ui.Pad(Theme.Lg), Theme.Md, Theme.BorderStrong, Theme.FeltDark);
                        ReviewPage.Cards(board, "Maya", r.DealerHand.Take(final ? r.DealerHand.Count : 1).ToArray(),
                            g.State.FourColorDeck, !final);
                        W.Divider(board);
                        for (int i = 0; i < r.Hands.Count; i++)
                        {
                            var label = r.Hands.Count == 1 ? Loc.T("orderYou") : Loc.T("handNumber", ("n", i + 1));
                            if (r.Hands[i].Doubled) label += " · " + Loc.T("handDoubled");
                            if (r.Hands.Count > 1 && !final && i == r.ActiveHandIndex) label += " · " + Loc.T("gameYourTurn");
                            ReviewPage.Cards(board, label, r.Hands[i].Cards, g.State.FourColorDeck, false, !final && i == r.ActiveHandIndex);
                        }
                        if (final)
                        {
                            Title(h, Loc.T(r.RoundNet > 0 ? "gameWin" : r.RoundNet < 0 ? "gameLose" : "gamePush"));
                            if (!practice) Note(h, Scores(scores));
                            Button(h, !practice && scores.Length == limit ? L("Results") : L("Next"), Start, true, "ClubNext");
                            if (practice) Button(h, Loc.T("reviewTitle"), () => ReviewPage.Replay(o, r.Reviews[0], g.State.FourColorDeck));
                        }
                        else
                        {
                            void Act(char move) { moves += move; Deal(); }
                            var movesRow = Ui.HStack(h, Theme.Sm);
                            Button(movesRow, Move('S'), () => Act('S'), false, "ClubStand").FlexW();
                            Button(movesRow, Move('H'), () => Act('H'), true, "ClubHit").FlexW();
                            if (RoundEngine.CanDouble(r))
                            {
                                var special = Ui.HStack(h, Theme.Sm);
                                Button(special, Move('D'), () => Act('D')).FlexW();
                                if (RoundEngine.CanSplit(r)) Button(special, Move('P'), () => Act('P')).FlexW();
                            }
                            if (practice) Title(h, L("Coach") + " · " + Move(ClubGames.Suggest(r, true)));
                        }
                        Note(h, L(practice ? "PracticeNote" : cup ? "CupNote" : "DailyNote"));
                        if (cup)
                            Line(h, L("BestBot"), opponents.Max() + "/10");
                    });
                }
                void Summary()
                {
                    if ((cup ? g.ClubDay / 7 : g.ClubDay) != period) { close(); return; }
                    var scores = cup ? g.Club.Cup : g.Club.Daily;
                    int score = ClubGames.Score(scores);
                    dyn.Update((++rev).ToString(), h =>
                    {
                        var card = W.Panel(h, Ui.Pad(Theme.Lg), Theme.Md, Theme.Gold, Theme.FeltDark);
                        Title(card, name);
                        if (daily)
                        {
                            MayaLine(safe,card,g,score >= 3 ? "win3" : "mayaKind");
                            Title(card,score >= 3 ? "Challenge medal earned" : "Try again tomorrow");
                            Line(card,"Maya medals",g.Club.MayaMedals.ToString());
                        }
                        Ui.Text(card, $"{score} / {limit}", Type.Display, Theme.Gold, TextAlignmentOptions.Center);
                        Ui.Text(card, Scores(scores), Type.Body, Theme.Ivory, TextAlignmentOptions.Center);
                        if (cup)
                        {
                            string[] names = { "Mia", "Jordan", "Sam", "Priya" };
                            var board = opponents.Append(score).ToList();
                            foreach (int i in Enumerable.Range(0, board.Count).OrderByDescending(i => board[i]))
                                Line(card, i == 4 ? Loc.T("orderYou") : names[i] + " · CPU", board[i] + "/10", i == 4);
                            if (score >= opponents.Max()) Title(h, L("CupWon") + " +250");
                        }
                        var date = new DateTime(2024, 1, 1).AddDays(cup ? period * 7 : period).ToString("yyyy-MM-dd");
                        Note(h, date + " UTC · " + L(cup ? "CupNote" : "DailyNote"));
                        string message = $"Blackjack 21 Big Cards · {name} · {date} UTC · {score}/{limit}\n{Scores(scores)}\n{InviteLink.PlayStoreUrl}";
                        Button(h, L("Challenge"), () => Share(g, message), true);
                        Button(h, L("Share"), () => ShareCard(g, name + " · " + date + " UTC", $"{score} / {limit}", Scores(scores)));
                        Button(h, L("Copy"), () => { g.Services.Platform.SetClipboard(InviteLink.PlayStoreUrl); g.ShowToast(L("Copied")); });
                    });
                }
                if (daily && g.Club.Daily.Length == 0)
                {
                    var intro = W.Panel(content,Ui.Pad(Theme.Md),Theme.Sm);
                    MayaLine(safe,intro,g,"mayaBold");
                    Button(intro,"Play five hands",() =>
                    {
                        intro.parent.gameObject.SetActive(false);
                        if (sound) sound.SilenceVoice();
                        Start();
                    },true,"MayaChallenge");
                }
                else Start();
            }, () => { if (daily && sound) sound.SilenceVoice(); done?.Invoke(); }, report: mode.ToString());
        }

        internal static void ShareCard(GameController g, string title, string score, string detail)
        {
            var message = $"Blackjack 21 Big Cards · {title} · {score}\n{detail}\n{InviteLink.PlayStoreUrl}";
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var helper = new AndroidJavaClass("com.micorlov.blackjack21_v2.extras.ClubShare");
                if (helper.CallStatic<bool>("open", activity, message, title, score, detail)) return;
            }
            catch (Exception e) { Debug.LogWarning("Scorecard unavailable: " + e.Message); }
#endif
            Share(g, message);
        }

        private static void Share(GameController g, string message)
        {
            if (g.Services.Platform.Share(message)) return;
            g.Services.Platform.SetClipboard(message);
            g.ShowToast(L("Copied"));
        }
    }
}
