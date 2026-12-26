using System;
using System.Linq;

namespace Blackjack.Core
{
    // Fixed play-chip stakes. Return includes the stake. Only the opening cards count.
    public enum SideGame { None, Pairs, Three }
    public static class SideWager
    {
        public const int Cost = 25;
        public static int Return(SideGame game, PlayingCard a, PlayingCard b, PlayingCard up)
        {
            if (game == SideGame.Pairs)
                return a.Rank != b.Rank ? 0 : Cost * (a.Equals(b) ? 26 : a.IsRed == b.IsRed ? 13 : 7);
            if (game != SideGame.Three) return 0;
            var ranks = new[] {a,b,up}.Select(c => Array.IndexOf(BlackjackRules.Ranks, c.Rank)).OrderBy(v => v).ToArray();
            bool flush = a.Suit == b.Suit && b.Suit == up.Suit;
            bool straight = ranks[0]+1 == ranks[1] && (ranks[1]+1 == ranks[2] || ranks[0] == 0 && ranks[2] == 12);
            if (ranks[0] == ranks[2]) return Cost * (flush ? 101 : 31);
            return Cost * (straight ? (flush ? 41 : 11) : flush ? 6 : 0);
        }
        public static string Label(SideGame game) => game == SideGame.Pairs ? "Perfect Pairs" : "21+3";
    }
}
