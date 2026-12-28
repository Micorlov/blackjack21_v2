using System.Linq;

namespace Blackjack.Core
{
    /// <summary>
    /// The live "closest to 21" sweep pot shown above the dealer. Only forfeited bets count — until a
    /// seat busts or loses to a revealed dealer hand there is nothing to sweep and the pot is empty.
    /// </summary>
    public readonly struct TablePot
    {
        public int Amount { get; }
        public TablePot(int amount) => Amount = amount;

        public bool IsSweep => Amount > 0;

        /// <summary>
        /// The total a hand needs to keep its bet: the dealer's once revealed (0 before that and when the dealer busts). In a
        /// high-hand room the best hand at the table sets it, so every lower hand forfeits even when the dealer busts.
        /// </summary>
        public static int Bar(RoundState s)
        {
            if (!s.HoleRevealed) return 0;
            var dealer = BlackjackRules.HandValue(s.DealerHand);
            var bar = dealer > 21 ? 0 : dealer;
            if (s.Stake?.HighHand != true) return bar;
            return s.NpcSeats.Select(n => n.Cards)
                .Concat(s.Hands.Where(h => h.Status != HandStatus.Surrendered).Select(h => h.Cards))
                .Select(BlackjackRules.HandValue).Where(v => v <= 21).Append(bar).Max();
        }

        /// <summary>Whether the seat has already forfeited its bet: a bust, or a total under <paramref name="bar"/> (see <see cref="Bar"/>). A tie keeps it.</summary>
        public static bool SeatLost(NpcSeat seat, int bar)
        {
            var value = BlackjackRules.HandValue(seat.Cards);
            return value > 21 || value < bar;
        }

        /// <summary>Whether the seat ties a revealed dealer hand: its bet returns, so it neither forfeits nor wins.</summary>
        public static bool SeatPushed(NpcSeat seat, RoundState s)
        {
            var value = BlackjackRules.HandValue(seat.Cards);
            return s.HoleRevealed && value == BlackjackRules.HandValue(s.DealerHand) && !SeatLost(seat, Bar(s));
        }

        public static TablePot Live(RoundState s)
        {
            var bar = Bar(s);
            var sweep = 0;
            if (!TableCatalog.HasSweepPot(s.Stake)) return new TablePot(0);
            foreach (var seat in s.NpcSeats)
            {
                if (seat.Cards.Count == 0) continue;
                if (SeatLost(seat, bar)) sweep += seat.Bet;
            }
            return new TablePot(sweep);
        }
    }
}
