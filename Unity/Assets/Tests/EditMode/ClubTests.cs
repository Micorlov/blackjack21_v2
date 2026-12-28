using System;
using System.Linq;
using Blackjack.Game.Services;
using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    public class ClubTests
    {
        private static RoundState Win() => Settlement.Settle(T.Playing(975, 25, "10", "10"), T.Names);

        [Test]
        public void ClubProgressSavedBeforeNewRoomsKeepsItsWins()
        {
            var json = SavedGameJson.ToJson(new SavedGame { Club = new ClubProgress { Xp = 340, Bank = 75 } });
            var old = System.Text.RegularExpressions.Regex.Replace(json, "\"RoomWins\"\\s*:\\s*\\[[^\\]]*\\]", "\"RoomWins\":[5,4,3,2,1]");
            Assert.AreNotEqual(json, old);
            var club = SavedGameJson.FromJson(old).Club;
            Assert.AreEqual(340, club.Xp);
            Assert.AreEqual(75, club.Bank);
            Assert.AreEqual(TableCatalog.Tables.Length, club.RoomWins.Length);
            CollectionAssert.AreEqual(new[] { 5, 4, 3, 2, 1, 0 }, club.RoomWins.Take(6));
        }

        [Test]
        public void GoalsPassRoomAndStreakPayOnceAndSurviveMidnight()
        {
            var p = new ClubProgress();
            var random = new Random(10);
            for (int i = 0; i < 5; i++) p = p.Earn(Win(), 280, random);
            Assert.AreEqual(3, p.Goals);
            Assert.AreEqual(3, p.SeasonPoints);
            Assert.AreEqual(150, p.Xp);
            Assert.AreEqual(200 + 150 + 25 + 125 + 130, p.Bank);
            var extra = p.Earn(Win(), 280, random);
            Assert.AreEqual(25, extra.LastPrize);
            var next = p.Today(281);
            Assert.AreEqual(0, next.Goals);
            Assert.AreEqual(3, next.SeasonPoints);
            Assert.AreEqual(5, next.WeekWins);
            Assert.AreEqual(0, p.Today(287).WeekWins);
            Assert.AreEqual(0, p.Today(308).SeasonPoints);
            Assert.AreEqual(p.Bank, p.Today(308).Bank);
        }

        [Test]
        public void AllTwelveGamesRotateAndFinishWithoutTouchingTheShoe()
        {
            var random = new Random(17);
            var p = new ClubProgress();
            var offered = new System.Collections.Generic.List<int>();
            for (int i = 0; i < 120 && offered.Count < 24; i++)
            {
                p = p.Earn(Win(), 280, random);
                if (p.BonusValue == 0) continue;
                offered.Add(p.BonusKindId);
                var game = new BonusRound((BonusKind)p.BonusKindId, p.BonusValue, random);
                for (int j = 0; j < 20 && !game.Done; j++)
                {
                    Assert.IsFalse(game.Choose(-1));
                    Assert.IsTrue(game.Choose(game.First == 0 ? 1 : 0), game.Kind.ToString());
                }
                Assert.IsTrue(game.Done);
                Assert.IsFalse(game.Choose(0));
                Assert.That(game.Extra, Is.EqualTo(0).Or.EqualTo(25));
                p = p with { BonusValue = 0 };
            }
            Assert.AreEqual(24, offered.Count);
            Assert.AreEqual(12, offered.Take(12).Distinct().Count());
            Assert.AreEqual(12, offered.Skip(12).Distinct().Count());
            Assert.AreNotEqual(offered[11], offered[12]);
        }

        [Test]
        public void FreeGamesReconstructAndIgnoreHiddenCards()
        {
            for (int i = 0; i < 120; i++)
            {
                int seed = ClubGames.Seed(280 + i / 5, false, i % 5);
                var deal = ClubGames.Play(seed, "");
                CollectionAssert.AreEqual(deal.DealerHand, ClubGames.Play(seed, "").DealerHand);
                if (deal.Phase == RoundPhase.Playing)
                {
                    var other = deal with { DealerHand = new[] { deal.DealerHand[0], T.C("A") } };
                    Assert.AreEqual(ClubGames.Suggest(deal), ClubGames.Suggest(other));
                    Assert.AreEqual(RoundPhase.Settlement, ClubGames.Play(seed, "S").Phase);
                }
                else Assert.AreEqual(RoundPhase.Settlement, deal.Phase);
            }
            CollectionAssert.AreEqual(ClubGames.Rivals(280), ClubGames.Rivals(286));
        }

        [Test]
        public void SaveRoundTripAndNoDuplicatePrizes()
        {
            var rig = new Rig();
            try
            {
                var g = rig.C;
                var before = g.Round;
                g.ChangeClub(p => p with { Bank = 100, Daily = "WW", DailyMoves = "H", Story = 15,
                    Window = 1, BonusValue = 50, BonusKindId = (int)BonusKind.Gold });
                var loaded = SavedGameJson.FromJson(SavedGameJson.ToJson(rig.Store.Saved));
                Assert.AreEqual("WW", loaded.Club.Daily);
                Assert.AreEqual("H", loaded.Club.DailyMoves);
                Assert.AreEqual(15, loaded.Club.Story);
                Assert.AreEqual(1, loaded.Club.Window);
                var game = g.StartBonus();
                Assert.IsNull(g.StartBonus());
                Assert.IsTrue(g.PickBonus(game, game.Target));
                Assert.IsFalse(g.PickBonus(game, game.Target));
                Assert.AreEqual(150, g.Club.Bank);
                Assert.AreSame(before, g.Round);
                g.CollectClub();
                g.CollectClub();
                Assert.AreEqual(before.Chips + 150, g.Round.Chips);
                Assert.AreEqual(0, rig.Store.Saved.Club.Bank);
            }
            finally { rig.Dispose(); }
        }

        [Test]
        public void DailyAndCupCannotScoreTheSameRoundTwice()
        {
            var rig = new Rig();
            try
            {
                var g = rig.C;
                var original = g.Round;
                foreach (bool cup in new[] { false, true })
                {
                    var mode = cup ? ClubMode.Cup : ClubMode.Daily;
                    for (int n = 0; n < (cup ? 10 : 5); n++)
                    {
                        int seed = ClubGames.Seed(g.ClubDay, cup, n);
                        var hand = g.PlayClubHand(mode, seed, "");
                        if (hand.Phase == RoundPhase.Playing) hand = g.PlayClubHand(mode, seed, "S");
                        Assert.AreEqual(RoundPhase.Settlement, hand.Phase);
                        Assert.IsNull(g.PlayClubHand(mode, seed, "S"));
                        Assert.AreEqual(n + 1, (cup ? g.Club.Cup : g.Club.Daily).Length);
                    }
                }
                Assert.AreSame(original, g.Round);
                Assert.AreEqual(0, g.Club.Xp);
                Assert.AreEqual(0, g.Club.Goals);
            }
            finally { rig.Dispose(); }
        }
    }
}
