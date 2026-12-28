using System.Collections.Generic;
using System.Linq;

namespace Blackjack.Core
{
    /// <summary>What wins an event: ending with the biggest stack, growing the stack to a target, or winning hand after hand.</summary>
    public enum EventGoal { BestStack, ReachTarget, WinStreak }

    /// <summary>
    /// A short game beside the rooms. The player's own chips wait aside while <see cref="Hands"/> hands are dealt by the same
    /// <see cref="RoundEngine"/> from a fresh <see cref="Stack"/>; <see cref="Goal"/> decides what <see cref="Prizes"/> pays.
    /// </summary>
    /// <param name="Prizes">By finishing place; the single prize for a target; by hands won in a row for a streak.</param>
    /// <param name="Target">Chips to reach, or wins in a row that end a streak at its top prize.</param>
    public sealed record GameEvent(string Key, EventGoal Goal, int Hands, int Stack, int PerDay, int[] Prizes, TableStake Table, int Target = 0)
    {
        /// <summary>Counts toward the tournament missions and achievements: a full table playing for the biggest stack.</summary>
        public bool IsTournament => Goal == EventGoal.BestStack && Table.Opponents == TableCatalog.OpponentSeats;

        public int TopPrize => Prizes.Max();
    }

    /// <summary>How an event ended. Place 1 is a win; place 0 means the player left early.</summary>
    public sealed record EventResult(GameEvent Event, int Place, int Prize, int Wins);

    public static class GameEvents
    {
        public static readonly GameEvent[] All =
        {
            new GameEvent("sprint", EventGoal.BestStack, 5, 1000, 3, new[] { 800, 300, 100 },
                new TableStake("sprint", "Sprint", 25, 500)),
            new GameEvent(Tournament.Table.Key, EventGoal.BestStack, Tournament.Hands, Tournament.Stack, Tournament.PerDay, Tournament.Prizes, Tournament.Table),
            new GameEvent("grand", EventGoal.BestStack, 20, 2500, 1, new[] { 5000, 2000, 750 },
                new TableStake("grand", "Grand Tournament", 50, 1000)),
            new GameEvent("duel", EventGoal.BestStack, 8, 1000, 3, new[] { 600 },
                new TableStake("duel", "Duel", 25, 500, Opponents: 1, SweepPot: false)),
            new GameEvent("double", EventGoal.ReachTarget, 12, 1000, 3, new[] { 1000 },
                new TableStake("double", "Double Up", 25, 500, Opponents: 0, SweepPot: false), Target: 2000),
            // A push neither helps nor ends a streak, so the hands only have to outlast the pushes.
            new GameEvent("streak", EventGoal.WinStreak, 20, 1000, 3, new[] { 50, 200, 500, 1000, 2000 },
                new TableStake("streak", "Hot Streak", 25, 500, Opponents: 0, SweepPot: false), Target: 5),
        };

        public static GameEvent ByKey(string key) => All.FirstOrDefault(e => e.Key == key);

        public static TournamentRun Start(GameEvent e, int bankroll) =>
            new TournamentRun(e.Hands, bankroll, Enumerable.Repeat(e.Stack, e.Table.Opponents).ToList(), e.Key);

        /// <summary>The run after a settled hand: a hand is used up, the seats' stacks move, and a win is counted. A loss ends a streak.</summary>
        public static TournamentRun AfterHand(GameEvent e, TournamentRun run, RoundState settled)
        {
            var next = Tournament.AfterHand(run, settled);
            if (settled.RoundNet > 0) return next with { Wins = run.Wins + 1 };
            return e.Goal == EventGoal.WinStreak && settled.RoundNet < 0 ? next with { HandsLeft = 0 } : next;
        }

        public static bool IsOver(GameEvent e, TournamentRun run, int stack) =>
            run.HandsLeft <= 0 || stack < e.Table.Min || IsReached(e, run, stack);

        private static bool IsReached(GameEvent e, TournamentRun run, int stack) =>
            e.Goal == EventGoal.ReachTarget ? stack >= e.Target : e.Goal == EventGoal.WinStreak && run.Wins >= e.Target;

        public static EventResult ResultOf(GameEvent e, TournamentRun run, int stack)
        {
            var place = e.Goal == EventGoal.BestStack ? Tournament.Place(stack, run.BotStacks) : IsReached(e, run, stack) ? 1 : 2;
            // A streak pays for the hands it lasted; everything else pays by place.
            var rung = e.Goal == EventGoal.WinStreak ? run.Wins : place;
            return new EventResult(e, place, rung >= 1 && rung <= e.Prizes.Length ? e.Prizes[rung - 1] : 0, run.Wins);
        }
    }
}
