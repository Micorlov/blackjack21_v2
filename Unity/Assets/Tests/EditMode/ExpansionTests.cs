using System;
using System.Linq;
using Blackjack.Game.Services;
using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    public class ExpansionTests
    {
        static PlayingCard Card(string rank, string suit = "♠") => new PlayingCard(rank,suit);

        [Test]
        public void SideOddsIncludeStakeAndRespectAceAtBothEnds()
        {
            var a = Card("A");
            Assert.AreEqual(650, SideWager.Return(SideGame.Pairs,a,a,a));
            Assert.AreEqual(325, SideWager.Return(SideGame.Pairs,a,Card("A","♣"),a));
            Assert.AreEqual(175, SideWager.Return(SideGame.Pairs,a,Card("A","♥"),a));
            Assert.AreEqual(0, SideWager.Return(SideGame.Pairs,a,Card("K"),a));
            Assert.AreEqual(2525,SideWager.Return(SideGame.Three,a,a,a));
            Assert.AreEqual(1025,SideWager.Return(SideGame.Three,a,Card("2"),Card("3")));
            Assert.AreEqual(1025,SideWager.Return(SideGame.Three,Card("Q"),Card("K"),a));
            Assert.AreEqual(150,SideWager.Return(SideGame.Three,Card("2"),Card("K"),a));
            Assert.AreEqual(775,SideWager.Return(SideGame.Three,a,a,Card("A","♥")));
            Assert.AreEqual(275,SideWager.Return(SideGame.Three,a,Card("2","♥"),Card("3")));
        }

        [Test]
        public void SideWagerSurvivesSplitAndSaveAndIsClearedForTheNextRound()
        {
            var rng = new Random(10);
            var a = Card("8");
            var shoe = new Shoe(rng,Shoe.Build(6,rng).Concat(new[]{Card("3"),Card("2"),Card("10"),Card("7"),a,a}));
            var r = new RoundState { Stake = TableCatalog.ByKey("headsup"), Bet = 100, Side = SideGame.Pairs, ComebackOn = false };
            Assert.IsFalse(RoundEngine.CanDeal(r with { Chips = 124 }));
            Assert.AreEqual(975,RoundEngine.BetAllIn(r).State.Bet);
            r = RoundEngine.Deal(r,shoe,Array.Empty<string>());
            Assert.AreEqual(875,r.Chips);
            r = RoundEngine.Split(r,shoe);
            r = RoundEngine.Stand(RoundEngine.Stand(r));
            r = RoundEngine.RunToSettlement(r,shoe,Array.Empty<string>());
            Assert.AreEqual(425,r.RoundNet);
            Assert.AreEqual(1425,r.Chips);
            Assert.AreEqual(-200,r.RoundHandNet);
            var saved = SavedGameJson.FromJson(SavedGameJson.ToJson(new SavedGame { Reviews = r.Reviews }));
            var review = saved.Reviews.Single();
            Assert.AreEqual(225,review.Stake);
            Assert.AreEqual(650,review.SideReturn);
            Assert.AreEqual(SideGame.None,RoundEngine.NextHand(r,rng).Side);
            Assert.AreEqual(3,Academy.Explain(review).Count());
            Assert.AreEqual('P',Academy.Explain(review).First().Guide);
            var game = ClubChallenge.FromReview(review);
            var copy = ClubChallenge.Parse("Play "+game.Code(game.Target)+" today");
            var other = copy.Play(0,"");
            CollectionAssert.AreEqual(new[]{a,a},other.Hands[0].Cards);
            Assert.AreEqual(Card("7"),other.DealerHand[0]);
        }

        [Test]
        public void ReservationCanBeClearedBeforeABetAndCannotOverdrawInsurance()
        {
            var rig = new Rig();
            rig.C.EnterTable(TableCatalog.ByKey("bronze"));
            rig.C.ChooseSide(SideGame.Pairs);
            Assert.AreEqual(25,rig.Round.SideCost);
            rig.C.ClearBet();
            Assert.AreEqual(0,rig.Round.SideCost);
            var r = new RoundState { Chips = 0, InsuranceBet = 12, Phase = RoundPhase.Insurance };
            Assert.AreSame(r,RoundEngine.TakeInsurance(r,Array.Empty<string>()));
        }

        [Test]
        public void FiveDealsRoundTripAndRejectInvalidClipboardData()
        {
            var game = new ClubChallenge(5,654321);
            var copy = ClubChallenge.Parse(game.Code(3));
            Assert.AreEqual(3,copy.Target);
            for (int i=0;i<5;i++)
            {
                var r = game.Play(i,"S");
                var other = copy.Play(i,"S");
                CollectionAssert.AreEqual(r.DealerHand,other.DealerHand);
                CollectionAssert.AreEqual(r.Hands[0].Cards,other.Hands[0].Cards);
            }
            foreach (var invalid in new[]{"BJ1-999999-1","BJ5-234-6","BJ1-1-17","BJ5-9999999999-0",null})
                Assert.IsNull(ClubChallenge.Parse(invalid));
        }

        [Test]
        public void MultiHandHandlesNaturalsAndSharesOneDealer()
        {
            for (int i=0;i<500;i++)
            {
                var seats = new[]{"S","DH","S"};
                var r = SharedTable.Play(i,seats,1,true);
                Assert.AreEqual(3,r.Stats.HandsPlayed);
                Assert.AreEqual(RoundPhase.Settlement,r.Phase);
                Assert.AreEqual(r.RoundNet+1000,r.Chips);
                var cards = r.Hands.SelectMany(h => h.Cards).Concat(r.DealerHand).ToList();
                Assert.AreEqual(cards.Count,cards.Distinct().Count());
                CollectionAssert.AreEqual(r.DealerHand,SharedTable.Play(i,seats,1,true).DealerHand);
            }
        }

        [Test]
        public void Soft17RuleOnlyChangesDealerDraws()
        {
            Shoe Stack() => new Shoe(new Random(),Shoe.Build(1,new Random()).Concat(new[]{
                Card("2"),Card("6"),Card("A"),Card("9"),Card("10")}));
            Assert.AreEqual(2,ClubGames.Play(Stack(),"S").DealerHand.Count);
            Assert.AreEqual(3,ClubGames.Play(Stack(),"S",true).DealerHand.Count);
        }

        [Test]
        public void EliminationCutsOnceAndStops()
        {
            for (int i=0;i<40;i++)
            {
                var cup = new Knockout(i);
                for (int n=0;n<7;n++) cup.Finish("S");
                Assert.That(cup.Out,Is.InRange(0,3));
                Assert.AreEqual(cup.Out==0 ? 3 : 6,cup.Round);
            }
        }

        [Test]
        public void ProgressAndRewardsSurviveSaveWithoutRepeatCredit()
        {
            var c = new ClubProgress { Xp=4900, Back=14 };
            var r = new RoundState { RoundNet = 50, Stake=TableCatalog.ByKey("bronze"), Hands = new[]{new Hand(new[]{Card("K"),Card("Q")})} };
            for (int i=0;i<12;i++) c = c.Earn(r,123,new Random(i));
            Assert.AreEqual(10,c.Stamps[0]);
            Assert.AreNotEqual(0L,c.Album & ClubProgress.Mark(Card("K")));
            var saved = SavedGameJson.FromJson(SavedGameJson.ToJson(new SavedGame { Club = c.ClaimVip(6) }));
            Assert.AreEqual(14,saved.Club.Back);
            Assert.AreEqual(c.Bank+350,saved.Club.ClaimVip(6).Bank);
            var g = new Rig().C;
            var friend = new Friend("peer","Alice",0,true,0,0) { Gift=g.ClubDay.ToString() };
            g.Set(s => s with { HeroUid="me",SignedIn=true,SocialReady=true, FriendsAreLive=true,Friends=new[]{friend} });
            g.TakeGift(friend);
            g.TakeGift(friend);
            Assert.AreEqual(50,g.Club.Bank);
            var json = g.ClubBackup();
            Assert.IsFalse(json.Contains("peer"));
            Assert.IsFalse(g.RestoreClub(saved,"another"));
            Assert.IsTrue(g.RestoreClub(saved,"me"));
            Assert.IsFalse(g.CanCollect(friend));
        }
    }
}
