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
        private static string R(string key) => Loc.T("live" + key);
        public static void LiveLink(Transform parent, GameController g, Overlays o) =>
            Button(parent, R("Title"), () => LiveRoomPage(g,o,g.Services.Social as ILiveRooms),
                true, "LiveMatches", R("Duel") + "  ·  " + R("Cup"));

        public static void LiveRoomPage(GameController g, Overlays o, ILiveRooms network)
        {
            IDisposable listener = null;
            TimerHandle clock = null;
            bool open = true;
            int attempt = 0;
            o.Page((safe,close) =>
            {
                var content = Body(safe,close,R("Title"));
                var uid = g.State.HeroUid;
                var group = g.State.GroupCode;
                if (network == null || !g.State.SocialReady || string.IsNullOrEmpty(uid) || string.IsNullOrEmpty(group))
                {
                    Note(content,R("Group"));
                    if (network != null && g.State.SocialReady && !string.IsNullOrEmpty(uid))
                        Button(content,Loc.T("gameInvite"),() => { close(); g.ShareInviteSheet(); },true);
                    Button(content,Loc.T("navFriends"),close);
                    return;
                }
                var view = new Dyn(Ui.VStack(content,Theme.Md));
                int version = 0;
                bool busy = false;
                LiveRoom room = null;
                bool Here() => open && safe && g.State.HeroUid == uid && g.State.SocialReady && g.State.GroupCode == group;
                string Name(string id) => id == uid ? Loc.T("orderYou") :
                    g.State.Friends.FirstOrDefault(f => f.Id == id)?.FirstName ?? "#" + (Array.IndexOf(room.Seats,id)+1);
                string Points(int n) => n > 0 ? "+" + n : n.ToString();
                void Connect()
                {
                    int current = ++attempt;
                    listener?.Dispose();
                    clock?.Cancel();
                    busy = false;
                    view.Update((++version).ToString(), h => Note(h,R("Connect")));
                    listener = network.ListenRoom(group, fresh =>
                    {
                        if (current != attempt || !Here()) return;
                        room = fresh;
                        Draw();
                    }, () =>
                    {
                        if (current != attempt || !Here()) return;
                        clock?.Cancel();
                        view.Update((++version).ToString(), h =>
                        {
                            Note(h,R("Offline"));
                            Button(h,R("Retry"),Connect,true);
                        });
                    });
                }
                void Draw()
                {
                    clock?.Cancel();
                    int revision = ++version;
                    var snapshot = room;
                    void Send(LiveAction action, char choice = '-')
                    {
                        if (!Here() || busy || revision != version) return;
                        busy = true;
                        int current = attempt;
                        network.ChangeRoom(group,snapshot,action,choice,ok =>
                        {
                            if (current != attempt || !Here()) return;
                            busy = false;
                            if (!ok && revision == version) { g.ShowToast(R("Refresh")); Connect(); }
                        });
                    }
                    view.Update(revision.ToString(),h =>
                    {
                        var expired = room != null && DateTime.UtcNow >= room.Since.AddMinutes(LiveRoom.LobbyMinutes);
                        bool seated = room != null && room.Seats.Contains(uid);
                        bool host = room != null && room.Seats[0] == uid;
                        void New()
                        {
                            Button(h,R("Cup"),() => Send(LiveAction.Tournament),true,"NewCup",R("Five"));
                            Button(h,R("Duel"),() => Send(LiveAction.Duel),false,"NewDuel",R("One"));
                            Note(h,R("Rules"));
                        }
                        if (room == null || expired && !room.Finished)
                        {
                            Line(h,R("Code"),group);
                            if (expired) Note(h,R("Expired"));
                            New();
                            return;
                        }
                        string title = R(room.Hands == 1 ? "Duel" : "Cup");
                        var panel = W.Panel(h,Ui.Pad(Theme.Md),Theme.Sm,Theme.Gold,Theme.FeltDark);
                        Line(panel,title,room.Started ? $"{Math.Min(room.Hands,room.Index+1)} / {room.Hands}" : group,true);
                        if (room.Finished)
                        {
                            var ranked = room.Seats.Select(id => (id, score:room.Score(id))).OrderByDescending(x => x.score).ToList();
                            Title(panel,R("Top") + " · " + string.Join(" & ",ranked.Where(x => x.score==ranked[0].score).Select(x=>Name(x.id))));
                            foreach (var player in ranked) Line(panel,Name(player.id),Points(player.score),player.score==ranked[0].score);
                            if (seated || expired) New();
                            if (host) Button(h,R("Close"),() => Send(LiveAction.Close));
                            for (int i = 0; i < room.Hands; i++)
                            {
                                var result = W.Panel(h,Ui.Pad(Theme.Sm),Theme.Xs);
                                Title(result,Loc.T("handNumber",("n",i+1)));
                                foreach (var id in room.Seats)
                                {
                                    var hand = room.Replay(i,id);
                                    Line(result,Name(id),hand == null ? "−100" : Points(hand.RoundNet),id==uid);
                                    if (hand != null)
                                    {
                                        var review = hand.Reviews[0];
                                        Button(result,Loc.T("reviewTitle"),() => ReviewPage.Replay(o,review,g.State.FourColorDeck));
                                    }
                                }
                            }
                            return;
                        }
                        var timer = Ui.Text(panel,"",Type.Title,Theme.Gold,TextAlignmentOptions.Center);
                        var until = room.Deadline;
                        bool over = DateTime.UtcNow >= until;
                        void Tick()
                        {
                            if (revision != version || !Here() || !timer) return;
                            int seconds = Math.Max(0,(int)Math.Ceiling((until-DateTime.UtcNow).TotalSeconds));
                            timer.text = $"{seconds/60:00}:{seconds%60:00}";
                            if ((!over && seconds == 0) || DateTime.UtcNow >= room.Since.AddMinutes(LiveRoom.LobbyMinutes))
                            { Draw(); return; }
                            clock = g.After(.5,Tick);
                        }
                        clock = g.After(.01,Tick);

                        if (!room.Started)
                        {
                            foreach (var id in room.Seats) Line(panel,Name(id),id == room.Seats[0] ? R("Host") : R("Ready"),true);
                            if (host && room.Seats.Length >= 2)
                                Button(h,R("Start"),() => Send(LiveAction.Start),true,"StartRoom");
                            if (!seated && !room.Full)
                                Button(h,R("Join"),() => Send(LiveAction.Join),true,"JoinRoom");
                            if (!room.Full)
                            {
                                Note(h,R("Invite"));
                                Button(h,Loc.T("inviteButtonShare"),g.ShareInviteSheet);
                            }
                            else if (!host) Note(h,R("Wait"));
                            Note(h,R("Rules"));
                            if (seated) Button(h,R(host ? "Close" : "Leave"),() => Send(host ? LiveAction.Close : LiveAction.Leave));
                            return;
                        }

                        if (seated)
                        {
                            var hand = room.Hand(uid);
                            var reveal = room.AllLocked || over;
                            ReviewPage.Cards(panel,"Maya",hand.DealerHand.Take(reveal ? hand.DealerHand.Count : 1).ToArray(),
                                g.State.FourColorDeck,!reveal);
                            W.Divider(panel);
                            for (int n = 0; n < hand.Hands.Count; n++)
                                ReviewPage.Cards(panel,hand.Hands.Count > 1 ? Loc.T("handNumber",("n",n+1)) : Name(uid),
                                    hand.Hands[n].Cards,g.State.FourColorDeck,false,!room.Locked(uid) && hand.ActiveHandIndex == n);
                            if (reveal)
                            {
                                int net = room.Replay(room.Index,uid)?.RoundNet ?? -100;
                                Line(panel,Loc.T("gameRoundResult"),Points(net),net > 0);
                                Button(h,L(room.Index+1 == room.Hands ? "Results" : "Next"),() => Send(LiveAction.Advance),true,"NextLive");
                            }
                            else if (room.Locked(uid)) Note(h,R("Waiting"));
                            else if (hand.Phase == RoundPhase.Settlement)
                                Button(h,R("Ready"),() => Send(LiveAction.Move,'Z'),true,"ReadyLive");
                            else
                            {
                                void ActionRow(char a, char b)
                                {
                                    if (!LiveRoom.Legal(hand,a) && !LiveRoom.Legal(hand,b)) return;
                                    var row = Ui.HStack(h,Theme.Sm);
                                    foreach (char m in new[]{a,b})
                                        if (LiveRoom.Legal(hand,m))
                                            Button(row,Move(m),() => Send(LiveAction.Move,m),m=='H',"Live"+m).FlexW();
                                }
                                ActionRow('S','H');
                                ActionRow('D','P');
                            }
                        }
                        else Note(h,R("Watch"));
                        var standings = W.Panel(h,Ui.Pad(Theme.Md),Theme.Sm);
                        int CurrentScore(string player) => room.Score(player) +
                            (room.AllLocked || over ? room.Replay(room.Index,player)?.RoundNet ?? -100 : 0);
                        foreach (var id in room.Seats.OrderByDescending(CurrentScore))
                        {
                            string status = room.Locked(id) ? R("Ready") : R("Playing") + " · " + room.Run(id).Length;
                            Line(standings,Name(id) + "   " + Points(CurrentScore(id)),status,room.Locked(id));
                        }
                        Note(h,R("Rules"));
                    });
                }
                Connect();
            }, () => { open = false; clock?.Cancel(); listener?.Dispose(); });
        }
    }
}
