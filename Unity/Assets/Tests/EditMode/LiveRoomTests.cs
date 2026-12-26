using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    public sealed class LiveRoomTests
    {
        private static LiveRoom Table(int salt = 0) => new LiveRoom
        {
            Seats = new[] { "a","b","c","d" }, Hands = 5, Started = true,
            Created = new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc).AddMilliseconds(salt)
        };

        [Test]
        public void SameCardsIndependentMovesAndScores()
        {
            var r = Table();
            int net = 0;
            for (int i = 0; i < r.Hands; i++)
            {
                var hand = r.Hand("a");
                CollectionAssert.AreEqual(hand.ActiveHand.Cards,r.Hand("d").ActiveHand.Cards);
                foreach (string id in r.Seats)
                {
                    var action = hand.Phase == RoundPhase.Playing ? 'S' : 'Z';
                    r.Moves[id] = r.Append(id,action);
                    Assert.IsTrue(r.Locked(id));
                    Assert.IsNull(r.Append(id,'H'));
                }
                Assert.IsTrue(r.AllLocked);
                net += r.Hand("a").RoundNet;
                r.Past.Add(r.Moves);
                r.Moves = new Dictionary<string,string>();
                Assert.AreEqual(net,r.Score("a"));
                Assert.AreEqual(net,r.Score("d"));
            }
            Assert.IsTrue(r.Finished);
            Assert.IsNull(r.Append("a",'S'));
        }

        [Test]
        public void ForfeitInvalidMissingOrUnfinishedPlays()
        {
            var r = Table();
            Assert.IsNull(r.Append("spectator",'H'));
            r.Past.Add(new Dictionary<string,string> { ["a"]="HH",["b"]="SSZ",["c"]="DZHZ" });
            foreach (var id in r.Seats) Assert.AreEqual(-100,r.Score(id));
        }

        [Test]
        public void NaturalAndSplitReplayAfterReconnection()
        {
            bool natural = false, split = false;
            for (int i = 0; i < 2000 && !(natural && split); i++)
            {
                var r = Table(i);
                var hand = r.Hand("a");
                if (!natural && hand.Phase == RoundPhase.Settlement)
                {
                    Assert.AreEqual("Z",r.Append("a",'Z'));
                    natural = true;
                }
                if (!split && LiveRoom.Legal(hand,'P'))
                {
                    r.Moves["a"] = r.Append("a",'P');
                    var fresh = Table(i);
                    fresh.Moves = new Dictionary<string,string>(r.Moves);
                    for (int j=0;j<2 && !fresh.Locked("a");j++) fresh.Moves["a"] = fresh.Append("a",'S');
                    Assert.IsTrue(fresh.Locked("a"));
                    fresh.Past.Add(fresh.Moves);
                    Assert.AreEqual(2,fresh.Replay(0,"a").Hands.Count);
                    split = true;
                }
            }
            Assert.IsTrue(natural && split);
        }
    }
}
