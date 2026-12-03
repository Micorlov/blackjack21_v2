using System.Collections.Generic;
using System.Linq;

namespace Blackjack.Core
{
    public enum Advice { Hit, Stand, Double, Split, Surrender }

    /// <summary>
    /// Basic strategy for this table's rules (multi-deck, dealer stands on all 17s, double after split, late surrender):
    /// the move that loses least on average. Shown by the table's hint button; it never plays for the player.
    /// </summary>
    public static class BasicStrategy
    {
        public static Advice Advise(IReadOnlyList<PlayingCard> hand, PlayingCard dealerUp, bool canDouble, bool canSplit, bool canSurrender)
        {
            var up = dealerUp.Rank == "A" ? 11 : BlackjackRules.RankValue(dealerUp.Rank);
            var total = BlackjackRules.HandValue(hand);

            if (canSplit && hand.Count == 2 && BlackjackRules.RankValue(hand[0].Rank) == BlackjackRules.RankValue(hand[1].Rank))
            {
                var split = SplitPair(BlackjackRules.RankValue(hand[0].Rank), hand[0].Rank == "A", up);
                if (split) return Advice.Split;
            }

            if (BlackjackRules.IsSoft(hand) && total < 21)
            {
                switch (total)
                {
                    case 20: return Advice.Stand;
                    case 19: return Advice.Stand;
                    case 18:
                        if (up >= 3 && up <= 6) return canDouble ? Advice.Double : Advice.Stand;
                        return up >= 9 ? Advice.Hit : Advice.Stand;
                    case 17: return up >= 3 && up <= 6 && canDouble ? Advice.Double : Advice.Hit;
                    case 16:
                    case 15: return up >= 4 && up <= 6 && canDouble ? Advice.Double : Advice.Hit;
                    case 14:
                    case 13: return up >= 5 && up <= 6 && canDouble ? Advice.Double : Advice.Hit;
                    default: return Advice.Hit; // soft 12: two aces that may not be split again
                }
            }

            if (canSurrender && ((total == 16 && up >= 9) || (total == 15 && up == 10))) return Advice.Surrender;
            if (total >= 17) return Advice.Stand;
            if (total >= 13) return up <= 6 ? Advice.Stand : Advice.Hit;
            if (total == 12) return up >= 4 && up <= 6 ? Advice.Stand : Advice.Hit;
            if (total == 11) return up <= 10 && canDouble ? Advice.Double : Advice.Hit;
            if (total == 10) return up <= 9 && canDouble ? Advice.Double : Advice.Hit;
            if (total == 9) return up >= 3 && up <= 6 && canDouble ? Advice.Double : Advice.Hit;
            return Advice.Hit;
        }

        private static bool SplitPair(int value, bool aces, int up)
        {
            if (aces) return true;
            return value switch
            {
                8 => true,
                9 => up <= 9 && up != 7,
                7 => up <= 7,
                6 => up <= 6,
                4 => up == 5 || up == 6,
                3 => up <= 7,
                2 => up <= 7,
                _ => false, // tens stand, fives play as a hard 10
            };
        }
    }

    public enum SideBetHand { None, MixedPair, ColouredPair, PerfectPair, Flush, Straight, ThreeOfAKind, StraightFlush, SuitedTrips }

    /// <summary>
    /// The two optional side bets, each staked at the table minimum and settled the moment the cards are dealt:
    /// Perfect Pairs (the hero's first two cards) and 21+3 (those two and the dealer's up-card as a poker hand).
    /// </summary>
    public static class SideBets
    {
        /// <summary>Payout multiple (to 1) of a Perfect Pairs hand; 0 loses.</summary>
        public static (SideBetHand hand, int pays) PerfectPairs(PlayingCard a, PlayingCard b)
        {
            if (a.Rank != b.Rank) return (SideBetHand.None, 0);
            if (a.Suit == b.Suit) return (SideBetHand.PerfectPair, 25);
            return a.IsRed == b.IsRed ? (SideBetHand.ColouredPair, 12) : (SideBetHand.MixedPair, 6);
        }

        /// <summary>Payout multiple (to 1) of a 21+3 hand; 0 loses.</summary>
        public static (SideBetHand hand, int pays) TwentyOnePlusThree(PlayingCard a, PlayingCard b, PlayingCard c)
        {
            var cards = new[] { a, b, c };
            var flush = cards.All(x => x.Suit == a.Suit);
            var trips = cards.All(x => x.Rank == a.Rank);
            var idx = cards.Select(x => System.Array.IndexOf(BlackjackRules.Ranks, x.Rank)).OrderBy(i => i).ToArray();
            // Ranks run 2..A as 0..12; the ace also plays low in A-2-3.
            var straight = (idx[1] == idx[0] + 1 && idx[2] == idx[1] + 1) || (idx[0] == 0 && idx[1] == 1 && idx[2] == 12);
            if (trips && flush) return (SideBetHand.SuitedTrips, 100);
            if (straight && flush) return (SideBetHand.StraightFlush, 40);
            if (trips) return (SideBetHand.ThreeOfAKind, 30);
            if (straight) return (SideBetHand.Straight, 10);
            if (flush) return (SideBetHand.Flush, 5);
            return (SideBetHand.None, 0);
        }

        /// <summary>
        /// Net chips from both side bets of <paramref name="stake"/> each on a fresh deal, and the best hand that paid.
        /// A winning bet returns its stake plus the payout, so the net of a win is stake × pays.
        /// </summary>
        public static (int net, SideBetHand best, int pays) Settle(IReadOnlyList<PlayingCard> hero, PlayingCard dealerUp, int stake)
        {
            var pp = PerfectPairs(hero[0], hero[1]);
            var t3 = TwentyOnePlusThree(hero[0], hero[1], dealerUp);
            var net = (pp.pays > 0 ? stake * pp.pays : -stake) + (t3.pays > 0 ? stake * t3.pays : -stake);
            var best = pp.pays >= t3.pays ? pp : t3;
            return (net, best.pays > 0 ? best.hand : SideBetHand.None, best.pays);
        }
    }
}
