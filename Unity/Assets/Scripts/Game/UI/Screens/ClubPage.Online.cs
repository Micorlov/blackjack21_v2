using System;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game.Services;
using UnityEngine;

namespace Blackjack.Game.UI
{
    public static partial class ClubPage
    {
        const float NoAnswerSeconds = 20f;

        static void Cloud(GameController g,Overlays o,Action done)
        {
            o.Page((safe,close) =>
            {
                var h = Body(safe,close,"Cloud save");
                if (!g.State.SignedIn || !g.State.SocialReady || !(g.Services.Social is IClubNetwork network))
                {
                    Note(h,"Sign in with Google in Settings, then come back to save or restore your progress.");
                    return;
                }
                var uid = g.State.HeroUid;
                Note(h,"One manual backup for "+g.State.DisplayName+". Includes chips, stats, the last 20 rounds, streaks and Club progress. Device permissions stay here.");
                var host = new Dyn(Ui.VStack(h,Theme.Md));
                int rev = 0;
                bool Ready() => safe && g.State.HeroUid == uid && g.State.SocialReady && g.State.SignedIn;
                void Read()
                {
                    host.Update((++rev).ToString(),panel => Note(panel,"Checking your backup…"));
                    network.ReadClub((json,at) =>
                    {
                        if (!Ready()) return;
                        host.Update((++rev).ToString(),panel =>
                        {
                            if (json == null)
                            {
                                Note(panel,"Could not reach cloud storage.");
                                Button(panel,"Retry",Read);
                                return;
                            }
                            var saved = SavedGameJson.FromJson(json);
                            Line(panel,"This device",TableCatalog.FormatChips(g.Round.Chips));
                            if (saved != null)
                            {
                                Note(panel,at.ToLocalTime().ToString("g"));
                                Line(panel,"Cloud chips",TableCatalog.FormatChips(saved.Chips));
                                Line(panel,"Hands played",saved.Stats.HandsPlayed.ToString());
                                Button(panel,"Restore backup",() => Confirm("Replace progress on this device?",() =>
                                {
                                    if (Ready() && g.RestoreClub(saved,uid)) { g.ShowToast("Progress restored"); close(); }
                                    else g.ShowToast("Restore failed");
                                }));
                            }
                            else Note(panel,json.Length == 0 ? "No backup yet." : "Unreadable backup.");
                            Button(panel,"Save to cloud",() => Confirm("Replace the cloud copy with this device’s progress?",() =>
                            {
                                if (!Ready()) return;
                                host.Update((++rev).ToString(),p => Note(p,"Saving…"));
                                bool answered = false;
                                // Offline, a write waits for the network and never answers.
                                g.After(NoAnswerSeconds,() =>
                                {
                                    if (answered || !Ready()) return;
                                    g.ShowToast("No answer yet. Check your connection.");
                                    Read();
                                });
                                network.SaveClub(g.ClubBackup(),ok =>
                                {
                                    answered = true;
                                    if (!Ready()) return;
                                    g.ShowToast(ok ? "Backup saved" : "Backup failed");
                                    Read();
                                });
                            }),true);
                        });
                    });
                }
                void Confirm(string message,Action action) => host.Update((++rev).ToString(),panel =>
                {
                    Title(panel,message);
                    Button(panel,"Confirm",action,true);
                    Button(panel,"Cancel",Read);
                });
                Read();
            },done);
        }

        static void Live(GameController g,Overlays o)
        {
            IDisposable subscription = null;
            o.Page((safe,close) =>
            {
                var h = Body(safe,close,"Private table");
                var uid = g.State.HeroUid;
                var group = g.State.GroupCode;
                if (!g.State.SocialReady || uid == null || group == null || !g.State.FriendsAreLive ||
                    !(g.Services.Social is IClubNetwork network))
                {
                    Note(h,"Connect and join a group with a friend first.");
                    return;
                }
                var host = new Dyn(Ui.VStack(h,Theme.Md));
                bool waiting = false;
                int rev = 0, sent = 0;
                LiveMatch[] matches = Array.Empty<LiveMatch>();
                bool Ready() => safe && g.State.SocialReady && g.State.HeroUid == uid && g.State.GroupCode == group;
                void Complete(bool ok)
                {
                    waiting = false;
                    if (!Ready()) return;
                    if (!ok) g.ShowToast("Table unavailable. Please try again.");
                    Draw();
                }
                // Offline, a write never answers: free the buttons again.
                void Wait()
                {
                    waiting = true;
                    int mine = ++sent;
                    g.After(NoAnswerSeconds,() => { if (waiting && mine == sent) Complete(false); });
                }
                void Send(LiveMatch match,char move)
                {
                    if (waiting || !Ready()) return;
                    Wait();
                    network.Act(match,move,Complete);
                }
                void Draw() => host.Update((++rev).ToString(),panel =>
                {
                    Note(panel,"Two friends, one dealer. The host plays first. Each hand lasts up to 30 minutes and uses practice chips.");
                    foreach (var match in matches)
                    {
                        bool first = match.Host == uid;
                        string peer = first ? match.Guest : match.Host;
                        var friend = g.State.Friends.FirstOrDefault(f => f.Id == peer);
                        if (friend == null) continue;
                        var card = W.Panel(panel,Ui.Pad(Theme.Sm),Theme.Sm);
                        Title(card,first ? "You & "+friend.FirstName : friend.FirstName+" & you");
                        if (!match.Joined)
                        {
                            if (first) Note(card,"Waiting for your friend to open Private table.");
                            else Button(card,"Join hand",() => Send(match,'J'),true);
                        }
                        else
                        {
                            var r = SharedTable.Play(match.Seed,new[]{match.A,match.B});
                            int seat = first ? 0 : 1;
                            Note(card,"You play hand "+(seat+1));
                            Board(g,card,r,seat);
                            if (r.Phase == RoundPhase.Settlement)
                                Title(card,"Your result · "+r.Reviews[0].Results[seat]);
                            else if (r.ActiveHandIndex == seat) Actions(card,r,m => Send(match,m));
                            else Note(card,friend.FirstName+" is playing…");
                        }
                        Button(card,"Close table for both",() => Send(match,'X'));
                    }
                    if (matches.Any(m => m.Host == uid)) return;
                    foreach (var friend in g.State.Friends)
                    {
                        Button(panel,"Invite "+friend.FirstName,() =>
                        {
                            if (!Ready() || waiting) return;
                            Wait();
                            network.OpenTable(group,friend.Id,g.PracticeSeed(),Complete);
                        },false,"InviteSeat",friend.Online ? "Online" : "Away");
                    }
                });
                Draw();
                subscription = network.WatchTables(list => { if (Ready()) { matches = list; Draw(); } });
            }, () => subscription?.Dispose());
        }
    }
}
