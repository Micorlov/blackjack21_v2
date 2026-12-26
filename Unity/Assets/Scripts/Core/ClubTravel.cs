using System;
using System.Linq;

namespace Blackjack.Core
{
    public sealed partial record ClubProgress
    {
        public long Album { get; init; }
        public int VipClaims { get; init; }
        public int MayaMedals { get; init; }
        public static readonly int[] VipLevels = {1, 3, 6, 10, 20, 35, 50};
        public int VipTier => VipLevels.Count(n => Level >= n)-1;

        public ClubProgress ClaimVip(int index)
        {
            if (index < 0 || index > VipTier || (VipClaims & (1 << index)) != 0) return this;
            return this with { VipClaims = VipClaims | (1 << index), Bank = Bank + 50*(index+1) };
        }

        public static long Mark(PlayingCard card)
        {
            int rank = Array.IndexOf(BlackjackRules.Ranks,card.Rank);
            int suit = Array.IndexOf(BlackjackRules.Suits,card.Suit);
            return rank < 0 || suit < 0 ? 0 : 1L << (13*suit + rank);
        }

        public int SentDay { get; init; }
        public int ClaimDay { get; init; }
        public string[] Claimed { get; init; } = Array.Empty<string>();
        public int SharedWeek { get; init; }
        public int SharedScore { get; init; }
        public int PastWeek { get; init; }
        public int PastScore { get; init; }
        public int Speed { get; init; }
        public int[] Stamps { get; init; } = new int[4];
        public static readonly int[] Targets = {10, 5, 5, 10};

        private ClubProgress Visit(RoundState r, bool win)
        {
            int city = r.Stake?.Key switch
            {
                "bronze" or "headsup" when win => 0,
                "silver" when r.Hands.Any(h => h.Status == HandStatus.Blackjack) => 1,
                "trio" when r.SweepAmount > 0 => 2,
                "vip" when win => 3,
                _ => -1
            };
            if (city < 0 || Stamps[city] >= Targets[city]) return this;
            var stamps = (int[])Stamps.Clone();
            stamps[city]++;
            return this with { Stamps = stamps };
        }
    }
}
