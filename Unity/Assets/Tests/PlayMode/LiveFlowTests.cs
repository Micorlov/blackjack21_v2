using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game;
using Blackjack.Game.Services;
using Blackjack.Game.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine.TestTools;

namespace Blackjack.PlayTests
{
    public class LiveFlowTests
    {
        sealed class Feed : ILiveRooms, IDisposable
        {
            public Action<LiveRoom> Receive;
            public bool Stopped;
            public LiveRoom Match;
            public IDisposable ListenRoom(string code, Action<LiveRoom> receive, Action unavailable)
            {
                Assert.AreEqual("ABC234",code);
                Receive=receive;
                receive(null);
                return this;
            }
            public void Dispose() => Stopped=true;
            public void ChangeRoom(string code, LiveRoom room, LiveAction action, char move, Action<bool> done)
            {
                switch (action)
                {
                    case LiveAction.Tournament:
                        Match = new LiveRoom { Created=DateTime.UtcNow,Since=DateTime.UtcNow,Hands=5,Seats=new[]{"a"} };
                        while (Match.Hand("a").Phase != RoundPhase.Playing) Match.Created=Match.Created.AddMilliseconds(1);
                        break;
                    case LiveAction.Start: Match.Started=true; break;
                    case LiveAction.Move:
                        Match.Moves["a"] = Match.Append("a",move);
                        foreach (var id in Match.Seats.Skip(1)) Match.Moves[id]=Match.Append(id,move);
                        break;
                    case LiveAction.Advance:
                        Match.Past.Add(Match.Moves);
                        Match.Moves=new Dictionary<string,string>();
                        break;
                    default: Assert.Fail(action.ToString()); break;
                }
                Receive(Match);
                done(true);
            }
        }

        [UnityTest]
        public IEnumerator CreateStartPlayAndDisconnect()
        {
            var feed = new Feed();
            var run = ScenarioRun.Start(new Scenario("live",()=>new AppState
            {
                Screen=AppScreen.Friends, HeroUid="a", SocialReady=true, FriendsAreLive=true,GroupCode="ABC234",
                Friends=new[]{new Friend("b","Ben",1000,true,0,0), new Friend("c","Lily",1000,true,0,0),new Friend("d","Mia",1000,true,0,0)}
            },(g,o)=>ClubPage.LiveRoomPage(g,o,feed)),1080,2400,3);
            var root = run.Stage.Root;
            void Tap(string id) => root.GetComponentsInChildren<Pressable>().Single(p=>p.name==id).OnPointerClick(null);
            IEnumerator Shot(string name) => Shots.Capture(run.Stage,"live-"+name,5,.2f);
            try
            {
                int chips=run.Controller.Round.Chips;
                yield return Shot("menu");
                Tap("NewCup");
                feed.Match.Seats=new[]{"a","b","c","d"};
                feed.Receive(feed.Match);
                yield return Shot("lobby");
                Tap("StartRoom");
                yield return Shot("table");
                for(int i=0;i<5;i++)
                {
                    Tap(feed.Match.Hand("a").Phase==RoundPhase.Playing ? "LiveS" : "ReadyLive");
                    yield return null;
                    if (i==0) yield return Shot("locked");
                    Tap("NextLive");
                    yield return null;
                }
                yield return Shot("results");
                Assert.AreEqual(chips,run.Controller.Round.Chips);
                Assert.IsTrue(feed.Match.Finished);
                Assert.IsTrue(root.GetComponentsInChildren<TMP_Text>().Any(t=>t.text.Contains("Winner")));
                run.Controller.HandleBack();
                yield return null;
                Assert.IsTrue(feed.Stopped);
            }
            finally {run.Stop();}
        }
    }
}
