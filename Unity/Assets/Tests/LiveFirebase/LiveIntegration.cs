#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Blackjack.Core;
using Blackjack.Game.Firebase;
using Blackjack.Game.Services;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class LiveIntegration
{
    [UnityTest]
    public IEnumerator TwoFirebaseClients()
    {
        if (Environment.GetEnvironmentVariable("BJ_MATCH_QA")!="1") Assert.Ignore("Local Firebase emulators required");
        var social=new FirebaseSocialService[2];
        var rooms=new LiveRoom[2];
        var subscriptions=new IDisposable[2];
        var key=Guid.NewGuid().ToString("N").Substring(0,6).ToUpperInvariant();
        IEnumerator Wait(Func<bool> ok,string what)
        {
            var deadline=Time.realtimeSinceStartup+15;
            while(!ok()) { Assert.Less(Time.realtimeSinceStartup,deadline,what); yield return null; }
        }
        IEnumerator Await(Task task)
        {
            yield return Wait(()=>task.IsCompleted,"firebase");
            if (task.IsFaulted) throw task.Exception;
        }
        IEnumerator Send(int i,LiveAction action,char move='-')
        {
            bool? result=null;
            social[i].ChangeRoom(key,rooms[i],action,move,b=>result=b);
            yield return Wait(()=>result.HasValue,action.ToString());
            Assert.IsTrue(result.Value,action.ToString());
        }
        try
        {
            for(int i=0;i<2;i++)
            {
                var app=FirebaseApp.Create(new AppOptions { ProjectId="demo-bj-live", ApiKey="demo-key",AppId="1:12345:android:000111222333" },"qa"+i+key);
                var auth=FirebaseAuth.GetAuth(app);
                auth.UseEmulator("127.0.0.1",9186);
                var db=FirebaseFirestore.GetInstance(app);
                db.Settings.Host="127.0.0.1:8186";
                db.Settings.SslEnabled=false;
                db.Settings.PersistenceEnabled=false;
                yield return Await(auth.SignInAnonymouslyAsync());
                var uid=auth.CurrentUser.UserId;
                var group=db.Collection("groups").Document(key);
                if (i==0) yield return Await(group.SetAsync(new Dictionary<string,object>{{"createdBy",uid},{"createdAt",FieldValue.ServerTimestamp}}));
                yield return Await(group.Collection("players").Document(uid).SetAsync(new Dictionary<string,object>{{"name","Seat"+i}}));
                var client=social[i]=new FirebaseSocialService();
                void Put(string name,object val)=>typeof(FirebaseSocialService).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(client,val);
                Put("_auth",auth);Put("_db",db);Put("_ready",true);
                int n=i;
                bool ready=false;
                subscriptions[i]=client.ListenRoom(key,r=>{rooms[n]=r;ready=true;},()=>{});
                yield return Wait(()=>ready,"initial room listener");
            }
            yield return Send(0,LiveAction.Tournament);
            yield return Wait(()=>rooms[1]!=null,"invite");
            yield return Send(1,LiveAction.Join);
            yield return Wait(()=>rooms[0]?.Seats.Length==2,"join");
            yield return Send(0,LiveAction.Start);
            for(int hand=0;hand<5;hand++)
            {
                yield return Wait(()=>Array.TrueForAll(rooms,r=>r.Started && r.Index==hand),"deal");
                for(int i=0;i<2;i++)
                {
                    var h=rooms[i].Hand(social[i].Uid);
                    yield return Send(i,LiveAction.Move,h.Phase==RoundPhase.Playing?'S':'Z');
                }
                yield return Wait(()=>Array.TrueForAll(rooms,r=>r.AllLocked),"lock");
                yield return Send(1,LiveAction.Advance);
            }
            yield return Wait(()=>Array.TrueForAll(rooms,r=>r.Finished),"results");
            Assert.AreEqual(rooms[0].Score(social[0].Uid),rooms[1].Score(social[1].Uid));
            yield return Send(0,LiveAction.Close);
            yield return Wait(()=>rooms[1]==null && rooms[0]==null,"closed");
            yield return Send(1,LiveAction.Duel);
            yield return Wait(()=>rooms[0]!=null,"duel");
            yield return Send(0,LiveAction.Join);
            yield return Wait(()=>rooms[1]?.Seats.Length==2,"reverse join");
            yield return Send(1,LiveAction.Start);
            yield return Wait(()=>rooms[0].Started && rooms[1].Started,"duel deal");
            // Verify two simultaneous writes through the actual client and SDK.
            int delivered=0;
            for(int i=0;i<2;i++)
            {
                var move=rooms[i].Hand(social[i].Uid).Phase==RoundPhase.Playing?'S':'Z';
                social[i].ChangeRoom(key,rooms[i],LiveAction.Move,move,b=>{if(b) delivered++;});
            }
            yield return Wait(()=>delivered==2 && rooms[0].AllLocked && rooms[1].AllLocked,"duel moves");
            yield return Send(0,LiveAction.Advance);
            yield return Wait(()=>rooms[1].Finished && rooms[0].Finished,"duel result");
            yield return Send(1,LiveAction.Close);
        }
        finally { foreach(var sub in subscriptions) sub?.Dispose(); }
    }
}
#endif
