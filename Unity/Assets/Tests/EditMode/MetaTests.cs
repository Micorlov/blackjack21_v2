using System;
using System.Linq;
using Blackjack.Game.Services;
using NUnit.Framework;

namespace Blackjack.Core.Tests
{
    public class MetaTests
    {
        private static HandFacts Hand(bool won = false, bool bj = false, bool pot = false, int net = 0, string table = "bronze",
            int streak = 0, bool tournament = false, bool side = false, bool doubled = false) =>
            new HandFacts(won, bj, pot, doubled, false, bj, net, table, streak, tournament, side);

        [Test]
        public void MissionsForADay_areStableAndOnePerBand()
        {
            var a = Missions.ForDay("2026-12-03");
            CollectionAssert.AreEqual(a, Missions.ForDay("2026-12-03"));
            Assert.AreEqual(3, a.Count);
            CollectionAssert.Contains(Missions.Easy, a[0]);
            CollectionAssert.Contains(Missions.Medium, a[1]);
            CollectionAssert.Contains(Missions.Hard, a[2]);
        }

        [Test]
        public void MissionProgress_countsTheRightThing_andStopsAtTheTarget()
        {
            var win5 = Missions.Easy.First(m => m.Id == "win5");
            Assert.AreEqual(1, Missions.Advance(win5, 0, Hand(won: true)));
            Assert.AreEqual(0, Missions.Advance(win5, 0, Hand()));
            Assert.AreEqual(5, Missions.Advance(win5, 5, Hand(won: true)));
            var streak = Missions.Hard.First(m => m.Id == "streak3");
            Assert.AreEqual(2, Missions.Advance(streak, 1, Hand(streak: 2)));
            Assert.AreEqual(2, Missions.Advance(streak, 2, Hand(streak: 0)), "a streak mission keeps its best");
            var net = Missions.Medium.First(m => m.Id == "net1000");
            Assert.AreEqual(300, Missions.Advance(net, 0, Hand(net: 300)));
            Assert.AreEqual(300, Missions.Advance(net, 300, Hand(net: -500)), "losses never take progress back");
        }

        [Test]
        public void ClaimMission_paysOnceAndOnlyWhenDone()
        {
            const string day = "2026-12-03";
            var m = new MetaProgress().ForDay(day);
            Assert.IsNull(MetaEngine.ClaimMission(m, 0, day));
            var target = Missions.ForDay(day)[0].Target;
            m = m with { MissionProgress = new[] { target, 0, 0 } };
            var claimed = MetaEngine.ClaimMission(m, 0, day);
            Assert.IsNotNull(claimed);
            Assert.AreEqual(Missions.ForDay(day)[0].Chips, claimed.Value.chips);
            Assert.AreEqual(1, claimed.Value.meta.MissionsDone);
            Assert.IsNull(MetaEngine.ClaimMission(claimed.Value.meta, 0, day), "a mission pays once");
        }

        [Test]
        public void NewDay_startsMissionsOver()
        {
            var m = new MetaProgress { MissionDay = "2026-12-02", MissionProgress = new[] { 5, 5, 5 }, MissionClaimed = new[] { true, false, false } };
            var next = m.ForDay("2026-12-03");
            CollectionAssert.AreEqual(new[] { 0, 0, 0 }, next.MissionProgress);
            CollectionAssert.AreEqual(new[] { false, false, false }, next.MissionClaimed);
        }

        [Test]
        public void Levels_followTheCurve_andUnlockTables()
        {
            Assert.AreEqual(1, Levels.LevelOf(0));
            Assert.AreEqual(1, Levels.LevelOf(99));
            Assert.AreEqual(2, Levels.LevelOf(100));
            Assert.AreEqual(3, Levels.LevelOf(300));
            Assert.AreEqual(10, Levels.LevelOf(4500));
            Assert.IsTrue(Levels.IsUnlocked("bronze", 1));
            Assert.IsTrue(Levels.IsUnlocked("trio", 1));
            Assert.IsFalse(Levels.IsUnlocked("silver", 2));
            Assert.IsTrue(Levels.IsUnlocked("silver", 3));
            Assert.IsFalse(Levels.IsUnlocked("vip", 5));
            Assert.AreEqual("bronze", TableRecommendation.For(2000, level: 1).Key, "a locked table is never recommended");
            Assert.AreEqual("silver", TableRecommendation.For(2000, level: 3).Key);
        }

        [Test]
        public void VipTier_raisesTheDailyBonus()
        {
            Assert.AreEqual(VipTier.Bronze, Levels.TierOf(4));
            Assert.AreEqual(VipTier.Silver, Levels.TierOf(5));
            Assert.AreEqual(VipTier.Diamond, Levels.TierOf(30));
            Assert.AreEqual(100, Levels.BonusPercent(VipTier.Bronze));
            Assert.AreEqual(200, Levels.BonusPercent(VipTier.Diamond));
        }

        [Test]
        public void AfterHand_paysEachLevelOnce_andTheWeeklyGoalOnce()
        {
            var m = new MetaProgress { Xp = 95, WeekKey = "2026-11-30", WeekHands = WeeklyGoal.Hands - 1 };
            var p = MetaEngine.AfterHand(m, Hand(won: true), new StatsSummary(), "2026-12-03", 10, "2026-11-30");
            Assert.AreEqual(2, p.LevelReached);
            Assert.IsTrue(p.WeeklyGoalPaid);
            Assert.AreEqual(Levels.RewardFor(2) + WeeklyGoal.Chips, p.Chips);
            var again = MetaEngine.AfterHand(p.Meta, Hand(), new StatsSummary(), "2026-12-03", 10, "2026-11-30");
            Assert.AreEqual(0, again.LevelReached);
            Assert.IsFalse(again.WeeklyGoalPaid);
            Assert.AreEqual(0, again.Chips);
        }

        [Test]
        public void WeeklyKey_isTheMonday()
        {
            Assert.AreEqual("2026-11-30", WeeklyGoal.KeyOf(new DateTime(2026, 12, 3)));
            Assert.AreEqual("2026-11-30", WeeklyGoal.KeyOf(new DateTime(2026, 11, 30, 0, 5, 0)));
            Assert.AreEqual("2026-11-30", WeeklyGoal.KeyOf(new DateTime(2026, 12, 6, 23, 0, 0)));
        }

        [Test]
        public void Achievements_payOnce()
        {
            var stats = new StatsSummary(HandsPlayed: 10, Blackjacks: 1);
            var (m, chips, ids) = MetaEngine.PayAchievements(new MetaProgress(), stats);
            CollectionAssert.AreEquivalent(new[] { "hands10", "bj1" }, ids);
            Assert.AreEqual(300, chips);
            Assert.AreEqual(0, MetaEngine.PayAchievements(m, stats).chips);
        }

        [Test]
        public void Season_resetsWithANewSeason_andTheLastTierGivesTheGoldBack()
        {
            var m = new MetaProgress { SeasonIndex = 3, SeasonPoints = Season.PointsPerTier * Season.Tiers - 5, SeasonTierPaid = Season.Tiers - 1 };
            var (after, chips, _) = MetaEngine.GainXp(m, 10);
            Assert.AreEqual(Season.RewardFor(Season.Tiers), chips);
            CollectionAssert.Contains(after.OwnedBacks, Season.FinalReward);
            Assert.AreEqual(0, after.ForSeason(4).SeasonPoints);
            Assert.AreEqual(Season.IndexOf(new DateTime(2026, 1, 5)) + 1, Season.IndexOf(new DateTime(2026, 2, 2)));
        }

        [Test]
        public void CardBacks_ownership()
        {
            var m = new MetaProgress();
            Assert.IsTrue(CardBacks.Owns(m, CardBacks.ById("red"), 1));
            Assert.IsFalse(CardBacks.Owns(m, CardBacks.ById("blue"), 1));
            Assert.IsFalse(CardBacks.Owns(m, CardBacks.ById("emerald"), 9));
            Assert.IsTrue(CardBacks.Owns(m, CardBacks.ById("emerald"), 10));
            Assert.IsFalse(CardBacks.Owns(m, CardBacks.ById("gold"), 50), "the gold back is only a season prize");
            Assert.IsTrue(CardBacks.Owns(m with { OwnedBacks = new[] { "gold" } }, CardBacks.ById("gold"), 1));
        }

        [Test]
        public void BasicStrategy_textbookSpots()
        {
            Advice A(string a, string b, string up, bool dbl = true, bool split = true, bool sur = true) =>
                BasicStrategy.Advise(T.Cards(a, b), T.C(up), dbl, split, sur);
            Assert.AreEqual(Advice.Split, A("8", "8", "10", sur: false));
            Assert.AreEqual(Advice.Split, A("A", "A", "6"));
            Assert.AreEqual(Advice.Stand, A("10", "K", "6"));
            Assert.AreEqual(Advice.Double, A("6", "5", "6"));
            Assert.AreEqual(Advice.Hit, A("6", "5", "A"));
            Assert.AreEqual(Advice.Hit, A("6", "5", "6", dbl: false));
            Assert.AreEqual(Advice.Surrender, A("10", "6", "10"));
            Assert.AreEqual(Advice.Hit, A("10", "6", "10", sur: false));
            Assert.AreEqual(Advice.Stand, A("10", "3", "4"));
            Assert.AreEqual(Advice.Hit, A("10", "2", "2"));
            Assert.AreEqual(Advice.Double, A("A", "7", "5"));
            Assert.AreEqual(Advice.Stand, A("A", "7", "5", dbl: false));
            Assert.AreEqual(Advice.Hit, A("A", "7", "10"));
            Assert.AreEqual(Advice.Hit, A("A", "A", "6", split: false), "two aces that cannot split again just hit");
        }

        [Test]
        public void SideBets_payTables()
        {
            Assert.AreEqual(25, SideBets.PerfectPairs(T.C("8", "♠"), T.C("8", "♠")).pays);
            Assert.AreEqual(12, SideBets.PerfectPairs(T.C("8", "♠"), T.C("8", "♣")).pays);
            Assert.AreEqual(6, SideBets.PerfectPairs(T.C("8", "♠"), T.C("8", "♥")).pays);
            Assert.AreEqual(0, SideBets.PerfectPairs(T.C("8", "♠"), T.C("9", "♠")).pays);
            Assert.AreEqual(100, SideBets.TwentyOnePlusThree(T.C("7", "♥"), T.C("7", "♥"), T.C("7", "♥")).pays);
            Assert.AreEqual(40, SideBets.TwentyOnePlusThree(T.C("5", "♦"), T.C("6", "♦"), T.C("7", "♦")).pays);
            Assert.AreEqual(30, SideBets.TwentyOnePlusThree(T.C("7", "♥"), T.C("7", "♠"), T.C("7", "♦")).pays);
            Assert.AreEqual(10, SideBets.TwentyOnePlusThree(T.C("A", "♥"), T.C("2", "♠"), T.C("3", "♦")).pays, "the ace plays low");
            Assert.AreEqual(10, SideBets.TwentyOnePlusThree(T.C("Q", "♥"), T.C("K", "♠"), T.C("A", "♦")).pays, "and high");
            Assert.AreEqual(0, SideBets.TwentyOnePlusThree(T.C("K", "♥"), T.C("A", "♠"), T.C("2", "♦")).pays, "but never wraps");
            Assert.AreEqual(5, SideBets.TwentyOnePlusThree(T.C("2", "♣"), T.C("9", "♣"), T.C("K", "♣")).pays);
            // Both lose: the two stakes are gone. A coloured pair alone: +12 stakes on one, the other stake lost.
            Assert.AreEqual(-50, SideBets.Settle(T.Cards("2", "9"), T.C("K", "♥"), 25).net);
            Assert.AreEqual(25 * 12 - 25, SideBets.Settle(new[] { T.C("8", "♠"), T.C("8", "♣") }, T.C("K", "♥"), 25).net);
        }

        [Test]
        public void Tournament_seatResults_andPlaces()
        {
            var dealer = T.Cards("10", "8");
            Assert.AreEqual(100, Tournament.SeatNet(new NpcSeat(100, T.Cards("10", "9")), dealer));
            Assert.AreEqual(-100, Tournament.SeatNet(new NpcSeat(100, T.Cards("10", "7")), dealer));
            Assert.AreEqual(0, Tournament.SeatNet(new NpcSeat(100, T.Cards("10", "8")), dealer));
            Assert.AreEqual(150, Tournament.SeatNet(new NpcSeat(100, T.Cards("A", "K")), dealer));
            Assert.AreEqual(-100, Tournament.SeatNet(new NpcSeat(100, T.Cards("10", "6", "9")), dealer));
            Assert.AreEqual(1, Tournament.Place(1000, new[] { 1000, 900, 800, 0 }), "a tie goes to the player");
            Assert.AreEqual(3, Tournament.Place(900, new[] { 1200, 1000, 800, 0 }));
            var e = GameEvents.ByKey("tournament");
            var run = GameEvents.Start(e, 5000);
            Assert.AreEqual(2000, GameEvents.ResultOf(e, run, 1000).Prize);
            Assert.AreEqual(0, GameEvents.ResultOf(e, run, 10).Prize, "fourth or lower is not paid");
            Assert.IsFalse(GameEvents.IsOver(e, run, 1000));
            Assert.IsTrue(GameEvents.IsOver(e, run with { HandsLeft = 0 }, 1000));
            Assert.IsTrue(GameEvents.IsOver(e, run, 10), "a stack below the minimum is out");
        }

        [Test]
        public void SaveBlob_roundTripsTheMetaRecord()
        {
            var meta = new MetaProgress
            {
                Xp = 1234, LevelPaid = 4, MissionDay = "2026-12-03", MissionProgress = new[] { 1, 2, 3 }, MissionClaimed = new[] { true, false, true },
                MissionsDone = 7, Pots = 3, SideBetWins = 2, TournamentsPlayed = 5, TournamentsWon = 1, Achievements = new[] { "hands10" },
                SeasonIndex = 11, SeasonPoints = 400, SeasonTierPaid = 2, CardBack = "blue", OwnedBacks = new[] { "blue" }, SideBetsOn = true,
                TournamentDay = "2026-12-03", TournamentsToday = 2, Tournament = new TournamentRun(4, 9000, new[] { 1000, 800, 1200, 0 }, "sprint") { Wins = 2 },
                EventsToday = new[] { "duel", "duel" },
                WeekKey = "2026-11-30", WeekHands = 42, WeekPaid = false,
            };
            var back = SavedGameJson.FromJson(SavedGameJson.ToJson(new SavedGame { Meta = meta })).Meta;
            Assert.AreEqual(meta.Xp, back.Xp);
            CollectionAssert.AreEqual(meta.MissionProgress, back.MissionProgress);
            CollectionAssert.AreEqual(meta.MissionClaimed, back.MissionClaimed);
            Assert.AreEqual("blue", back.CardBack);
            Assert.AreEqual(9000, back.Tournament.BankrollAside);
            CollectionAssert.AreEqual(meta.Tournament.BotStacks, back.Tournament.BotStacks);
            Assert.AreEqual(("sprint", 2), (back.Tournament.EventKey, back.Tournament.Wins));
            CollectionAssert.AreEqual(meta.EventsToday, back.EventsToday);
            Assert.AreEqual(42, back.WeekHands);
            Assert.IsTrue(back.SideBetsOn);
            Assert.IsNull(SavedGameJson.FromJson(SavedGameJson.ToJson(new SavedGame())).Meta, "an old save has no meta block");
        }
    }
}
