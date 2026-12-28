using System;
using System.Linq;

namespace Blackjack.Core
{
    // Bonuses are banked separately until collected. Neither awards nor practice change table stats.
    public sealed partial record ClubProgress
    {
        public int Xp { get; init; }
        public int Bank { get; init; }
        public int LastXp { get; init; }
        public int LastPrize { get; init; }
        public int[] RoomWins { get; init; } = new int[TableCatalog.Tables.Length];
        public int Streak { get; init; }
        public int Day { get; init; }
        public int Rounds { get; init; }
        public int Wins { get; init; }
        public int Twenties { get; init; }
        public int SeasonPoints { get; init; }
        public int WeekWins { get; init; }
        public int BestWeek { get; init; }
        public int Medals { get; init; }
        public int BonusMask { get; init; }
        public int BonusWait { get; init; } = 1;
        public int BonusValue { get; init; }
        public int BonusKindId { get; init; } = -1;
        public int BonusWins { get; init; }
        public string Daily { get; init; } = "";
        public string DailyMoves { get; init; } = "";
        public string Cup { get; init; } = "";
        public string CupMoves { get; init; } = "";
        public int CupsWon { get; init; }
        public int Felt { get; init; }
        public int Back { get; init; }
        public bool SimpleFaces { get; init; }
        public bool ReducedMotion { get; init; }
        public bool Coach { get; init; }
        public int Talk { get; init; }
        /// <summary>What Maya has already said in the lobby: bit 0 the welcome, then one bit per table in catalogue order.</summary>
        public int Toured { get; init; }
        public int Story { get; init; }
        public int Window { get; init; }
        public int Highlight { get; init; }
        public string HighlightRoom { get; init; } = "";

        public int Level => 1 + Xp / 100;
        public int Title => TitleAt(Level);
        public static int TitleAt(int level) => level >= 50 ? 5 : level >= 20 ? 4 : level >= 10 ? 3 : level >= 6 ? 2 : level >= 3 ? 1 : 0;
        public int League => WeekWins >= 25 ? 3 : WeekWins >= 12 ? 2 : WeekWins >= 5 ? 1 : 0;
        public int Goals => (Rounds >= 5 ? 1 : 0) + (Wins >= 3 ? 1 : 0) + (Twenties >= 2 ? 1 : 0);
        public static readonly int[] Pass = { 3, 7, 14, 28, 42, 63, 84 };
        public static int UtcDay(DateTime date) => (int)(date.ToUniversalTime().Date - new DateTime(2024, 1, 1)).TotalDays;

        public ClubProgress Today(int day)
        {
            if (Day == day) return this;
            var week = Day / 7 != day / 7;
            return this with
            {
                Day = day, Rounds = 0, Wins = 0, Twenties = 0, Daily = "", DailyMoves = "",
                WeekWins = week ? 0 : WeekWins, Cup = week ? "" : Cup, CupMoves = week ? "" : CupMoves,
                SeasonPoints = Day / 28 == day / 28 ? SeasonPoints : 0
            };
        }

        public ClubProgress Earn(RoundState r, int day, Random random)
        {
            var p = Today(day);
            var win = r.RoundNet > 0;
            var twenty = r.Hands.Any(h => h.Status != HandStatus.Surrendered &&
                BlackjackRules.HandValue(h.Cards) is 20 or 21);
            var rooms = (int[])RoomWins.Clone();
            var room = Array.FindIndex(TableCatalog.Tables, t => t.Key == r.Stake?.Key);
            var streak = win ? p.Streak + 1 : 0;
            int min = r.Stake?.Min ?? 25;
            int prize = streak > 0 && streak % 3 == 0 ? min : 0;
            if (win && room >= 0 && ++rooms[room] == 5) prize += 5 * min;
            int xp = 10 + (win ? 15 : 0) + (twenty ? 5 : 0);
            var next = p with
            {
                Xp = p.Xp + xp, LastXp = xp, Rounds = p.Rounds + 1, Wins = p.Wins + (win ? 1 : 0),
                Twenties = p.Twenties + (twenty ? 1 : 0), Streak = streak, RoomWins = rooms,
                WeekWins = p.WeekWins + (win ? 1 : 0), BestWeek = Math.Max(p.BestWeek, p.WeekWins + (win ? 1 : 0)),
                Highlight = p.Talk != 2 && r.RoundNet > p.Highlight ? r.RoundNet : p.Highlight,
                HighlightRoom = p.Talk != 2 && r.RoundNet > p.Highlight ? r.Stake?.Key ?? "" : p.HighlightRoom
            };
            if (next.Level > p.Level) prize += 100 * next.Level;
            int goals = next.Goals - p.Goals;
            int points = p.SeasonPoints + goals;
            prize += 50 * goals + Pass.Where(n => n > p.SeasonPoints && n <= points).Sum(n => 100 + 10 * n);
            int earned = (win ? 1 : 0) | (r.SweepAmount > 0 ? 2 : 0) | (streak >= 3 ? 4 : 0) |
                (win && r.Hands.Any(h => h.Doubled) ? 8 : 0) | (win && r.Hands.Count == 2 ? 16 : 0) |
                (r.Hands.Any(h => h.Status == HandStatus.Blackjack) ? 32 : 0) |
                (rooms.All(n => n >= 5) ? 64 : 0) | (r.Duel.Won > 0 ? 128 : 0);
            next = next with { Medals = p.Medals | earned, SeasonPoints = points, LastPrize = prize, Bank = p.Bank + prize };
            next = next.Visit(r, win);
            if (win) next = next with { Album = r.Hands.SelectMany(h => h.Cards).Aggregate(p.Album, (mask, card) => mask | Mark(card)) };
            if (!win || p.BonusValue > 0) return next;
            if (p.BonusWait > 1) return next with { BonusWait = p.BonusWait - 1 };
            const int full = (1 << BonusRound.Count) - 1;
            var mask = p.BonusMask == full ? 0 : p.BonusMask;
            var choices = Enumerable.Range(0, BonusRound.Count)
                .Where(n => (mask & (1 << n)) == 0 && (mask != 0 || n != p.BonusKindId)).ToArray();
            var game = choices[random.Next(choices.Length)];
            return next with { BonusKindId = game, BonusValue = r.RoundNet, BonusMask = mask | (1 << game), BonusWait = random.Next(2, 5) };
        }
    }
}
