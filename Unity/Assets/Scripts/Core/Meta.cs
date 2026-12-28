using System;
using System.Collections.Generic;
using System.Linq;

namespace Blackjack.Core
{
    /// <summary>What one settled hand did, in the terms missions, XP and achievements count.</summary>
    public sealed record HandFacts(
        bool Won,
        bool Blackjack,
        bool TookPot,
        bool Doubled,
        bool Split,
        bool Made21,
        int Net,
        string TableKey,
        int WinStreak,
        bool Tournament,
        bool SideBetWon)
    {
        public static HandFacts From(RoundState prev, RoundState next, bool tournament, bool sideBetWon) => new HandFacts(
            Won: next.MessageType == MessageType.Win,
            Blackjack: next.Stats.Blackjacks > prev.Stats.Blackjacks,
            TookPot: next.SweepInfo != null && next.SweepInfo.HeroTook,
            Doubled: next.Hands.Any(h => h.Doubled),
            Split: next.Hands.Count > 1,
            Made21: next.Hands.Any(h => h.Status != HandStatus.Surrendered && BlackjackRules.HandValue(h.Cards) == 21),
            Net: next.RoundNet,
            TableKey: next.Stake?.Key ?? "",
            WinStreak: next.Stats.CurrentStreak,
            Tournament: tournament,
            SideBetWon: sideBetWon);
    }

    // ---- daily missions -------------------------------------------------------------------------------

    public enum MissionKind { PlayHands, WinHands, Blackjack, TakePot, Double, Split, Make21, WinStreak, NetWin, SideBetWin, HighTable, TournamentHands }

    /// <summary>One mission: its text key in the locale files, what it counts, how far, and what it pays.</summary>
    public sealed record MissionDef(string Id, MissionKind Kind, int Target, int Chips);

    public static class Missions
    {
        public const int PerDay = 3;
        public const int Xp = 40;

        // Three bands, one mission drawn from each a day, so every day has an easy, a medium and a harder goal.
        public static readonly MissionDef[] Easy =
        {
            new MissionDef("play10", MissionKind.PlayHands, 10, 200),
            new MissionDef("win5", MissionKind.WinHands, 5, 250),
            new MissionDef("double2", MissionKind.Double, 2, 200),
            new MissionDef("make21x2", MissionKind.Make21, 2, 250),
        };

        public static readonly MissionDef[] Medium =
        {
            new MissionDef("play25", MissionKind.PlayHands, 25, 400),
            new MissionDef("pot1", MissionKind.TakePot, 1, 400),
            new MissionDef("split1", MissionKind.Split, 1, 350),
            new MissionDef("net1000", MissionKind.NetWin, 1000, 400),
            new MissionDef("tourney5", MissionKind.TournamentHands, 5, 400),
        };

        public static readonly MissionDef[] Hard =
        {
            new MissionDef("bj1", MissionKind.Blackjack, 1, 500),
            new MissionDef("streak3", MissionKind.WinStreak, 3, 600),
            new MissionDef("high10", MissionKind.HighTable, 10, 600),
            new MissionDef("side1", MissionKind.SideBetWin, 1, 600),
            new MissionDef("pot3", MissionKind.TakePot, 3, 700),
        };

        /// <summary>Today's three, the same on every launch for a given local date, with no list to store.</summary>
        public static IReadOnlyList<MissionDef> ForDay(string dayKey)
        {
            var h = StableHash(dayKey);
            return new[] { Easy[h % Easy.Length], Medium[(h / 7) % Medium.Length], Hard[(h / 49) % Hard.Length] };
        }

        /// <summary>The mission's new progress after a hand, capped at the target.</summary>
        public static int Advance(MissionDef m, int progress, HandFacts f)
        {
            var next = m.Kind switch
            {
                MissionKind.PlayHands => progress + 1,
                MissionKind.WinHands => progress + (f.Won ? 1 : 0),
                MissionKind.Blackjack => progress + (f.Blackjack ? 1 : 0),
                MissionKind.TakePot => progress + (f.TookPot ? 1 : 0),
                MissionKind.Double => progress + (f.Doubled ? 1 : 0),
                MissionKind.Split => progress + (f.Split ? 1 : 0),
                MissionKind.Make21 => progress + (f.Made21 ? 1 : 0),
                MissionKind.WinStreak => Math.Max(progress, f.WinStreak),
                MissionKind.NetWin => progress + Math.Max(0, f.Net),
                MissionKind.SideBetWin => progress + (f.SideBetWon ? 1 : 0),
                MissionKind.HighTable => progress + (Levels.UnlockLevel(f.TableKey) >= Levels.UnlockLevel("silver") ? 1 : 0),
                MissionKind.TournamentHands => progress + (f.Tournament ? 1 : 0),
                _ => progress,
            };
            return Math.Min(next, m.Target);
        }

        /// <summary>FNV-1a: string.GetHashCode is randomised per process, which would reshuffle the day's missions on every launch.</summary>
        public static int StableHash(string s)
        {
            unchecked
            {
                uint h = 2166136261;
                foreach (var c in s ?? "") { h ^= c; h *= 16777619; }
                return (int)(h & 0x7FFFFFFF);
            }
        }
    }

    /// <summary>A weekly goal, Monday to Sunday on the device clock: play enough hands and it pays once.</summary>
    public static class WeeklyGoal
    {
        public const int Hands = 150;
        public const int Chips = 2000;

        /// <summary>The local date of the week's Monday, e.g. "2026-11-30".</summary>
        public static string KeyOf(DateTime now)
        {
            var back = ((int)now.DayOfWeek + 6) % 7;
            return now.Date.AddDays(-back).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }
    }

    // ---- XP, levels and the VIP club -------------------------------------------------------------------

    public enum VipTier { Bronze, Silver, Gold, Platinum, Diamond }

    public static class Levels
    {
        /// <summary>XP for one hand: 10 for playing, more for winning, a natural and taking the pot.</summary>
        public static int XpForHand(HandFacts f) => 10 + (f.Won ? 10 : 0) + (f.Blackjack ? 15 : 0) + (f.TookPot ? 10 : 0);

        /// <summary>Total XP that reaches <paramref name="level"/>: 0, 100, 300, 600, 1,000 … (50·L·(L−1)).</summary>
        public static int XpToReach(int level) => level <= 1 ? 0 : 50 * level * (level - 1);

        public static int LevelOf(int xp)
        {
            var level = 1;
            while (XpToReach(level + 1) <= xp) level++;
            return level;
        }

        /// <summary>Chips paid on reaching a level.</summary>
        public static int RewardFor(int level) => 100 * level;

        /// <summary>The level a table opens at; the starter rooms are open from level 1.</summary>
        public static int UnlockLevel(string tableKey) => tableKey switch
        {
            "silver" => 3, "club" => 4, "showdown" => 5, "vip" => 6, "gold" => 9, "diamond" => 15, "penthouse" => 20, _ => 1,
        };

        public static bool IsUnlocked(string tableKey, int level) => level >= UnlockLevel(tableKey);

        /// <summary>The next thing a level opens above <paramref name="level"/> (a table or a card back), or null when nothing is left.</summary>
        public static (int level, string what)? NextUnlock(int level)
        {
            var unlocks = new[] { (3, "silver"), (4, "club"), (5, "showdown"), (6, "vip"), (9, "gold"), (10, "emerald"), (15, "diamond"), (20, "penthouse") };
            foreach (var u in unlocks) if (u.Item1 > level) return u;
            return null;
        }

        public static VipTier TierOf(int level) =>
            level >= 30 ? VipTier.Diamond : level >= 20 ? VipTier.Platinum : level >= 10 ? VipTier.Gold : level >= 5 ? VipTier.Silver : VipTier.Bronze;

        /// <summary>The daily bonus as a percentage for the tier: the club's one perk, so it stays simple.</summary>
        public static int BonusPercent(VipTier tier) => tier switch
        {
            VipTier.Silver => 110, VipTier.Gold => 125, VipTier.Platinum => 150, VipTier.Diamond => 200, _ => 100,
        };

        public static int FirstLevelOf(VipTier tier) => tier switch
        {
            VipTier.Silver => 5, VipTier.Gold => 10, VipTier.Platinum => 20, VipTier.Diamond => 30, _ => 1,
        };

        /// <summary>A starting XP for a player who had hands before levels existed, so a veteran is not sent back to level 1.</summary>
        public static int MigratedXp(int handsPlayed) => handsPlayed * 15;
    }

    // ---- achievements ---------------------------------------------------------------------------------

    public enum AchievementStat { Hands, Wins, Blackjacks, Pots, BestStreak, Level, Missions, TournamentsWon, SideBetWins }

    public sealed record AchievementDef(string Id, AchievementStat Stat, int Target, int Chips);

    public static class Achievements
    {
        public static readonly AchievementDef[] All =
        {
            new AchievementDef("hands10", AchievementStat.Hands, 10, 100),
            new AchievementDef("hands100", AchievementStat.Hands, 100, 500),
            new AchievementDef("hands1000", AchievementStat.Hands, 1000, 2500),
            new AchievementDef("wins50", AchievementStat.Wins, 50, 500),
            new AchievementDef("wins500", AchievementStat.Wins, 500, 2500),
            new AchievementDef("bj1", AchievementStat.Blackjacks, 1, 200),
            new AchievementDef("bj25", AchievementStat.Blackjacks, 25, 1000),
            new AchievementDef("pot1", AchievementStat.Pots, 1, 200),
            new AchievementDef("pot50", AchievementStat.Pots, 50, 1500),
            new AchievementDef("streak5", AchievementStat.BestStreak, 5, 500),
            new AchievementDef("streak10", AchievementStat.BestStreak, 10, 2000),
            new AchievementDef("level5", AchievementStat.Level, 5, 500),
            new AchievementDef("level10", AchievementStat.Level, 10, 1000),
            new AchievementDef("level25", AchievementStat.Level, 25, 3000),
            new AchievementDef("missions10", AchievementStat.Missions, 10, 500),
            new AchievementDef("missions100", AchievementStat.Missions, 100, 3000),
            new AchievementDef("tourney1", AchievementStat.TournamentsWon, 1, 500),
            new AchievementDef("tourney10", AchievementStat.TournamentsWon, 10, 2500),
            new AchievementDef("side1", AchievementStat.SideBetWins, 1, 200),
            new AchievementDef("side25", AchievementStat.SideBetWins, 25, 1500),
        };

        public static int Value(AchievementStat stat, StatsSummary stats, MetaProgress m) => stat switch
        {
            AchievementStat.Hands => stats.HandsPlayed,
            AchievementStat.Wins => stats.Wins,
            AchievementStat.Blackjacks => stats.Blackjacks,
            AchievementStat.Pots => m.Pots,
            AchievementStat.BestStreak => stats.BestStreak,
            AchievementStat.Level => Levels.LevelOf(m.Xp),
            AchievementStat.Missions => m.MissionsDone,
            AchievementStat.TournamentsWon => m.TournamentsWon,
            AchievementStat.SideBetWins => m.SideBetWins,
            _ => 0,
        };

        /// <summary>Achievements reached but not yet paid, in list order.</summary>
        public static IReadOnlyList<AchievementDef> NewlyEarned(StatsSummary stats, MetaProgress m) =>
            All.Where(a => !m.Achievements.Contains(a.Id) && Value(a.Stat, stats, m) >= a.Target).ToList();
    }

    // ---- the season track -----------------------------------------------------------------------------

    /// <summary>Four-week seasons: every XP point earned also moves a 15-tier reward track that resets with the season.</summary>
    public static class Season
    {
        public const int Days = 28;
        public const int Tiers = 15;
        public const int PointsPerTier = 150;
        public const string FinalReward = "gold"; // the card back the last tier unlocks
        private static readonly DateTime Epoch = new DateTime(2026, 1, 5);

        public static int IndexOf(DateTime now) => (int)Math.Floor((now.Date - Epoch).TotalDays / Days);

        public static DateTime EndsAt(int index) => Epoch.AddDays((index + 1) * Days);

        public static int TierOf(int points) => Math.Min(Tiers, points / PointsPerTier);

        public static int RewardFor(int tier) => 100 + 50 * tier;
    }

    // ---- cosmetics: card backs ------------------------------------------------------------------------

    public sealed record CardBackDef(string Id, uint Argb, int Price, int Level);

    public static class CardBacks
    {
        public const string Default = "red";

        /// <summary>Price 0 with a level means it is earned (level or season), never bought.</summary>
        public static readonly CardBackDef[] All =
        {
            new CardBackDef("red", 0xFFA8202A, 0, 1),
            new CardBackDef("blue", 0xFF1F4E9C, 2000, 1),
            new CardBackDef("green", 0xFF1E6B45, 2000, 1),
            new CardBackDef("black", 0xFF22232A, 5000, 1),
            new CardBackDef("purple", 0xFF5B2A86, 5000, 1),
            new CardBackDef("emerald", 0xFF0F7A6A, 0, 10),
            new CardBackDef("gold", 0xFFB08A2E, 0, 0),
        };

        public static CardBackDef ById(string id) => All.FirstOrDefault(b => b.Id == id) ?? All[0];

        public static bool Owns(MetaProgress m, CardBackDef back, int level) =>
            back.Id == Default || m.OwnedBacks.Contains(back.Id) || (back.Price == 0 && back.Level > 1 && level >= back.Level);
    }

    // ---- tournaments against the practice seats -------------------------------------------------------

    /// <summary>
    /// An event in progress (<see cref="GameEvents"/>): the bankroll set aside while the hero plays a fresh stack, the seats'
    /// stacks, and the hands won so far.
    /// </summary>
    public sealed record TournamentRun(int HandsLeft, int BankrollAside, IReadOnlyList<int> BotStacks, string EventKey = "tournament", int Wins = 0);

    public static class Tournament
    {
        public const int Hands = 10;
        public const int Stack = 1000;
        public const int PerDay = 3;
        public static readonly int[] Prizes = { 2000, 750, 250 };
        public static readonly TableStake Table = new TableStake("tournament", "Tournament", 25, 500);

        /// <summary>What a seat's hand did to its stack against the dealer: its bet won, lost or pushed (a natural pays 3:2).</summary>
        public static int SeatNet(NpcSeat seat, IReadOnlyList<PlayingCard> dealer)
        {
            if (seat.Cards.Count == 0) return 0;
            var v = BlackjackRules.HandValue(seat.Cards);
            var d = BlackjackRules.HandValue(dealer);
            var natural = seat.Cards.Count == 2 && v == 21;
            var dealerNatural = dealer.Count == 2 && d == 21;
            if (v > 21) return -seat.Bet;
            if (natural && !dealerNatural) return seat.Bet * 3 / 2;
            if (dealerNatural && !natural) return -seat.Bet;
            if (d > 21 || v > d) return seat.Bet;
            return v == d ? 0 : -seat.Bet;
        }

        /// <summary>The run after a settled hand: each seat's stack moves by its own result and one hand is used up.</summary>
        public static TournamentRun AfterHand(TournamentRun run, RoundState settled)
        {
            var stacks = run.BotStacks.ToList();
            // A dealer natural ends the hand before the seats are dealt in; they lose their bets to it like the hero does.
            var dealerNatural = settled.DealerHand.Count == 2 && BlackjackRules.HandValue(settled.DealerHand) == 21;
            for (var i = 0; i < stacks.Count && i < settled.NpcSeats.Count; i++)
            {
                var seat = settled.NpcSeats[i];
                stacks[i] = Math.Max(0, stacks[i] + (dealerNatural && seat.Cards.Count == 0 ? -seat.Bet : SeatNet(seat, settled.DealerHand)));
            }
            return run with { HandsLeft = run.HandsLeft - 1, BotStacks = stacks };
        }

        /// <summary>The hero's finishing place, 1-based; a tie goes to the hero.</summary>
        public static int Place(int heroStack, IReadOnlyList<int> botStacks) => 1 + botStacks.Count(b => b > heroStack);
    }

    // ---- everything above, saved as one record --------------------------------------------------------

    public sealed record MetaProgress
    {
        public int Xp { get; init; }
        /// <summary>Highest level whose chips were paid; a level reward is paid once.</summary>
        public int LevelPaid { get; init; } = 1;

        public string MissionDay { get; init; } = "";
        public IReadOnlyList<int> MissionProgress { get; init; } = new int[Missions.PerDay];
        public IReadOnlyList<bool> MissionClaimed { get; init; } = new bool[Missions.PerDay];
        public int MissionsDone { get; init; }

        public int Pots { get; init; }
        public int SideBetWins { get; init; }
        public int TournamentsPlayed { get; init; }
        public int TournamentsWon { get; init; }
        public IReadOnlyList<string> Achievements { get; init; } = Array.Empty<string>();

        public int SeasonIndex { get; init; } = -1;
        public int SeasonPoints { get; init; }
        public int SeasonTierPaid { get; init; }

        public string CardBack { get; init; } = CardBacks.Default;
        public IReadOnlyList<string> OwnedBacks { get; init; } = Array.Empty<string>();

        public bool SideBetsOn { get; init; }

        public string TournamentDay { get; init; } = "";
        public int TournamentsToday { get; init; }
        /// <summary>The other events played on <see cref="TournamentDay"/>, one key per play.</summary>
        public IReadOnlyList<string> EventsToday { get; init; } = Array.Empty<string>();
        public TournamentRun Tournament { get; init; }

        public string WeekKey { get; init; } = "";
        public int WeekHands { get; init; }
        public bool WeekPaid { get; init; }

        public int Level => Levels.LevelOf(Xp);

        /// <summary>The day's missions, starting over with nothing done when the local date has moved on.</summary>
        public MetaProgress ForDay(string dayKey) => MissionDay == dayKey ? this : this with
        {
            MissionDay = dayKey,
            MissionProgress = new int[Missions.PerDay],
            MissionClaimed = new bool[Missions.PerDay],
        };

        /// <summary>The season track, reset to zero when a new season has begun.</summary>
        public MetaProgress ForSeason(int index) => SeasonIndex == index ? this : this with
        {
            SeasonIndex = index, SeasonPoints = 0, SeasonTierPaid = 0,
        };

        /// <summary>The weekly goal, starting over on Monday.</summary>
        public MetaProgress ForWeek(string weekKey) => WeekKey == weekKey ? this : this with { WeekKey = weekKey, WeekHands = 0, WeekPaid = false };

        /// <summary>Plays of an event left on the day.</summary>
        public int PlaysLeft(GameEvent e, string dayKey) => e.PerDay - (TournamentDay != dayKey ? 0
            : e.Key == Core.Tournament.Table.Key ? TournamentsToday : EventsToday.Count(k => k == e.Key));

        /// <summary>One more play of an event on the day; a new day starts the count over.</summary>
        public MetaProgress WithPlay(GameEvent e, string dayKey)
        {
            var m = TournamentDay == dayKey ? this : this with { TournamentDay = dayKey, TournamentsToday = 0, EventsToday = Array.Empty<string>() };
            return e.Key == Core.Tournament.Table.Key
                ? m with { TournamentsToday = m.TournamentsToday + 1 }
                : m with { EventsToday = m.EventsToday.Append(e.Key).ToList() };
        }
    }

    /// <summary>
    /// Applies one settled hand to the meta layer and reports what it paid. Pure: the controller adds the chips,
    /// shows the toasts and saves.
    /// </summary>
    public static class MetaEngine
    {
        public sealed record Payout(MetaProgress Meta, int Chips, IReadOnlyList<string> AchievementIds, int LevelReached,
            IReadOnlyList<int> MissionsCompleted, bool WeeklyGoalPaid);

        public static Payout AfterHand(MetaProgress m, HandFacts f, StatsSummary stats, string dayKey, int seasonIndex, string weekKey)
        {
            var chips = 0;
            m = m.ForDay(dayKey).ForSeason(seasonIndex).ForWeek(weekKey);
            var weekHands = m.WeekHands + 1;
            var weekly = !m.WeekPaid && weekHands >= WeeklyGoal.Hands;
            if (weekly) chips += WeeklyGoal.Chips;
            m = m with { WeekHands = weekHands, WeekPaid = m.WeekPaid || weekly };

            // Missions move; a mission that reaches its target waits for the player to claim it.
            var today = Missions.ForDay(dayKey);
            var progress = m.MissionProgress.ToArray();
            var completed = new List<int>();
            for (var i = 0; i < today.Count; i++)
            {
                if (m.MissionClaimed[i]) continue;
                var before = progress[i];
                progress[i] = Missions.Advance(today[i], before, f);
                if (before < today[i].Target && progress[i] >= today[i].Target) completed.Add(i);
            }

            var xpGain = Levels.XpForHand(f);
            m = m with
            {
                MissionProgress = progress,
                Pots = m.Pots + (f.TookPot ? 1 : 0),
                SideBetWins = m.SideBetWins + (f.SideBetWon ? 1 : 0),
            };
            var (gained, levelChips, levelReached) = GainXp(m, xpGain);
            m = gained;
            chips += levelChips;

            var (paid, achChips, ids) = PayAchievements(m, stats);
            return new Payout(paid, chips + achChips, ids, levelReached, completed, weekly);
        }

        /// <summary>Marks every newly reached achievement as paid and returns its chips and ids.</summary>
        public static (MetaProgress meta, int chips, IReadOnlyList<string> ids) PayAchievements(MetaProgress m, StatsSummary stats)
        {
            var earned = Achievements.NewlyEarned(stats, m);
            if (earned.Count == 0) return (m, 0, Array.Empty<string>());
            return (m with { Achievements = m.Achievements.Concat(earned.Select(a => a.Id)).ToList() },
                earned.Sum(a => a.Chips), earned.Select(a => a.Id).ToList());
        }

        /// <summary>Adds XP (and season points) and pays any levels and season tiers it crosses.</summary>
        public static (MetaProgress meta, int chips, int levelReached) GainXp(MetaProgress m, int xp)
        {
            var chips = 0;
            m = m with { Xp = m.Xp + xp, SeasonPoints = m.SeasonPoints + xp };
            var level = m.Level;
            var reached = 0;
            for (var l = m.LevelPaid + 1; l <= level; l++) { chips += Levels.RewardFor(l); reached = l; }
            if (level > m.LevelPaid) m = m with { LevelPaid = level };

            var tier = Season.TierOf(m.SeasonPoints);
            for (var t = m.SeasonTierPaid + 1; t <= tier; t++) chips += Season.RewardFor(t);
            if (tier > m.SeasonTierPaid)
            {
                m = m with { SeasonTierPaid = tier };
                if (tier >= Season.Tiers && !m.OwnedBacks.Contains(Season.FinalReward))
                    m = m with { OwnedBacks = m.OwnedBacks.Append(Season.FinalReward).ToList() };
            }
            return (m, chips, reached);
        }

        /// <summary>Claims a finished mission: its chips plus mission XP. Null when it is not finished or already claimed.</summary>
        public static (MetaProgress meta, int chips)? ClaimMission(MetaProgress m, int index, string dayKey)
        {
            m = m.ForDay(dayKey);
            var today = Missions.ForDay(dayKey);
            if (index < 0 || index >= today.Count || m.MissionClaimed[index] || m.MissionProgress[index] < today[index].Target) return null;
            var claimed = m.MissionClaimed.ToArray();
            claimed[index] = true;
            m = m with { MissionClaimed = claimed, MissionsDone = m.MissionsDone + 1 };
            var (gained, levelChips, _) = GainXp(m, Missions.Xp);
            return (gained, today[index].Chips + levelChips);
        }
    }
}
