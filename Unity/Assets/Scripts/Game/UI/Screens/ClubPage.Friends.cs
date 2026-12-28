using System;
using System.Linq;
using System.Collections.Generic;
using Blackjack.Core;
using UnityEngine;

namespace Blackjack.Game.UI
{
    public static partial class ClubPage
    {
        public static void FriendsLink(Transform host, GameController g, Overlays o, Action done = null) =>
            Button(host, "Play with friends", () => Social(g,o,done), false, "SocialClub");

        static void Social(GameController g, Overlays o, Action done)
        {
            Action<AppState> update = null;
            o.Page((safe,close) =>
            {
                var h = Body(safe,close,"Play with friends");
                if (g.OnlineFeatures) Button(h,"Private table",() => Live(g,o),false,"PrivateTable");
                Button(h,"Five-hand duel",() => Challenge(g,o,new ClubChallenge(5,g.PracticeSeed())),true,"StartDuel");
                Note(h,"Play five hands, then send a code. A friend can play the same openings at any time.");
                Button(h,"Paste challenge",() =>
                {
                    var game = ClubChallenge.Parse(g.Services.Platform.GetClipboard());
                    if (game == null) { g.ShowToast("Copy a BJ5 or BJ1 message first."); return; }
                    Challenge(g,o,game);
                });
                Button(h,"Beat my hand",() => PickReview(g,o),false,"BeatHand");
                var host = new Dyn(Ui.VStack(h,Theme.Md));
                int rev = 0;
                void Draw()
                {
                    if (!safe) return;
                    host.Update((++rev).ToString(), panel =>
                    {
                        var s = g.State;
                        var c = g.Club;
                        Title(panel,"Friends championship");
                        if (g.OnlineFeatures) Note(panel,"Play the weekly cup in Club, then post your ten-hand score here before Monday UTC. Tied leaders share the trophy.");
                        Button(panel,"Weekly cup",() => Play(g,o,ClubMode.Cup,Draw),false,"GroupCup",c.Cup.Length + " / 10");
                        if (!g.OnlineFeatures) return;
                        if (!s.SocialReady || s.GroupCode == null)
                        {
                            Note(panel,"Join a group in Friends or invite someone to start one.");
                            Button(panel,"Invite a friend",g.ShareInviteWhatsApp);
                            return;
                        }
                        Note(panel,"Sharing posts your level, medals, best week and completed cup score to group " + s.GroupCode + ".");
                        Button(panel,"Share my profile",() => g.ShareProfile(Draw));
                        var all = s.FriendsAreLive ? s.Friends.ToList() : new List<Friend>();
                        all.Add(new Friend(s.HeroUid,"You",0,true,0,0) { Level = c.Level, Badges = c.Medals | (c.MayaMedals > 0 ? 256 : 0),
                            Record = c.BestWeek, CupScore = c.SharedScore, CupWeek = c.SharedWeek,
                            PreviousWeek = c.PastWeek, PreviousScore = c.PastScore });
                        int week = g.ClubDay/7;
                        foreach (int period in new[]{week,week-1})
                        {
                            var list = all.Where(f => f.CupWeek == period || f.PreviousWeek == period)
                                .Select(f => (f, score: f.CupWeek == period ? f.CupScore : f.PreviousScore))
                                .OrderByDescending(x => x.score).ToList();
                            if (list.Count == 0) continue;
                            Title(panel,period == week ? "This week" : "Last week");
                            foreach (var item in list)
                            {
                                var top = item.score == list[0].score;
                                Line(panel,item.f.Name,(top ? period == week ? "Leader · " : "Trophy · " : "") + item.score+"/10",top);
                            }
                        }
                        if (!s.FriendsAreLive) { Button(panel,"Invite friends",g.ShareInviteWhatsApp); return; }
                        if (c.SentDay != c.Day) Button(panel,"Give everyone 50 chips",() => g.SendDailyGift(Draw));
                        else Note(panel,"Gift sent. Available again at midnight UTC.");
                        Note(panel,"Free gifts go to the Club bank. Collect today before midnight UTC.");
                        foreach (var friend in all)
                        {
                            var card = W.Panel(panel,Ui.Pad(Theme.Md),Theme.Sm);
                            Title(card,friend.Name);
                            if (friend.Level > 0)
                            {
                                Line(card,L("Level")+" "+friend.Level+" · "+L("Rank"+ClubProgress.TitleAt(friend.Level)), "Best week " + friend.Record);
                                for (int i=0;i<8;i++) if ((friend.Badges & (1<<i)) != 0) Note(card,L("Medal"+i));
                                if ((friend.Badges & 256) != 0) Note(card,"Maya’s challenge medal");
                                int result = friend.CupWeek == week-1 ? friend.CupScore :
                                    friend.PreviousWeek == week-1 ? friend.PreviousScore : -1;
                                if (result >= 0 && all.All(f => (f.CupWeek == week-1 ? f.CupScore : f.PreviousWeek == week-1 ? f.PreviousScore : -1) <= result))
                                    Title(card,"Championship trophy");
                            }
                            if (g.CanCollect(friend)) Button(card,"Collect +50",() => { g.TakeGift(friend); Draw(); },true);
                        }
                    });
                }
                (object, string, bool, bool) Seen(AppState s) => (s.Friends, s.GroupCode, s.SocialReady, s.FriendsAreLive);
                var seen = Seen(g.State);
                update = s => { if (!seen.Equals(Seen(s))) { seen = Seen(s); Draw(); } };
                g.Changed += update;
                Draw();
            }, () => { g.Changed -= update; done?.Invoke(); });
        }

        static void PickReview(GameController g, Overlays o)
        {
            o.Page((safe,close) =>
            {
                var h = Body(safe,close,"Beat my hand");
                Note(h,"Choose a round to share your first two cards and Maya’s upcard. The other cards are freshly dealt. Compare net returns per 100 chips against the dealer, including doubles and splits.");
                if (g.Round.Reviews.Count == 0) Note(h,"Complete a hand at a city table first.");
                foreach (var review in g.Round.Reviews)
                {
                    var game = ClubChallenge.FromReview(review);
                    var card = W.Panel(h,Ui.Pad(Theme.Md),Theme.Md);
                    Line(card,ReviewPage.Room(review.Table),"#"+review.Number);
                    ReviewPage.Cards(card,"You",review.Frames()[0].Hands[0],g.State.FourColorDeck,false);
                    SendChallenge(g,card,game,game.Target);
                }
            });
        }

        static void SendChallenge(GameController g, Transform h, ClubChallenge game, int score)
        {
            string code = game.Code(score);
            var text = $"Blackjack 21 Big Cards · {game.Display(score)} · {code}"+ "\nCopy this message and open Club → Play with friends → Paste challenge.\n"+InviteLink.PlayStoreUrl;
            Note(h,code);
            Button(h,"WhatsApp",() =>
            {
                if (!g.Services.Platform.OpenUrl("https://wa.me/?text="+Uri.EscapeDataString(text))) Share(g,text);
            },true);
            Button(h,"Copy code",() => { g.Services.Platform.SetClipboard(code); g.ShowToast(L("Copied")); });
        }

        static void Challenge(GameController g, Overlays o, ClubChallenge game)
        {
            o.Page((safe,close) =>
            {
                var h = Body(safe,close,game.Count == 1 ? "Beat my hand" : "Five-hand duel");
                var host = new Dyn(Ui.VStack(h,Theme.Md));
                int n = 0, score = 0, rev = 0;
                string moves = "";
                void Draw() => host.Update((++rev).ToString(), card =>
                {
                    var r = game.Play(n,moves);
                    bool done = r.Phase == RoundPhase.Settlement;
                    int total = game.Count == 1 && done ? ClubChallenge.PerHundred(r.Reviews[0]) :
                        score + (done && r.Stats.Wins > r.Stats.Losses ? 1 : 0);
                    Line(card,$"Hand {n+1} / {game.Count}",game.Count == 1 && !done ? "Play for 100" : game.Display(total));
                    if (game.Target >= 0) Note(card,"Friend’s score "+game.Display(game.Target));
                    Board(g,card,r);
                    if (!done) Actions(card,r,m => { moves += m; Draw(); });
                    else if (n+1 < game.Count)
                        Button(card,L("Next"),() => { n++; moves = ""; score = total; Draw(); },true);
                    else
                    {
                        if (game.Target >= 0) Title(card,total == game.Target ? "Tie" : total > game.Target ? "You win" : "Friend wins");
                        SendChallenge(g,card,game,total);
                    }
                });
                Draw();
            });
        }

        static void Board(GameController g, RectTransform host, RoundState r, int seat = -1)
        {
            bool final = r.Phase == RoundPhase.Settlement;
            var card = W.Panel(host,Ui.Pad(Theme.Md),Theme.Sm,Theme.BorderStrong,Theme.FeltDark);
            ReviewPage.Cards(card,"Maya",r.DealerHand.Take(final ? r.DealerHand.Count : 1).ToArray(),g.State.FourColorDeck,!final);
            for (int i=0;i<r.Hands.Count;i++)
                ReviewPage.Cards(card,"Hand "+(i+1)+(final ? " · "+r.Reviews[0].Results[i] : i == r.ActiveHandIndex ? seat < 0 || seat == i ? " · Your turn" : " · Playing" : ""),
                    r.Hands[i].Cards,g.State.FourColorDeck,false,!final && i == r.ActiveHandIndex);
        }

        static void Actions(Transform host, RoundState r, Action<char> act)
        {
            var row = Ui.HStack(host,Theme.Sm);
            Button(row,Move('S'),() => act('S')).FlexW();
            Button(row,Move('H'),() => act('H'),true).FlexW();
            if (RoundEngine.CanDouble(r)) Button(host,Move('D'),() => act('D'));
            if (RoundEngine.CanSplit(r)) Button(host,Move('P'),() => act('P'));
        }
    }
}
