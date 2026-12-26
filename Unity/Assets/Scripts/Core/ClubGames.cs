using System;
using System.Linq;

namespace Blackjack.Core
{
    public enum ClubMode { Practice, Daily, Cup }

    /// <summary>Free hands use an independent shoe and a fixed exercise stake. Save only decisions.</summary>
    public static class ClubGames
    {
        public const int DailyCount = 5, CupCount = 10;
        public static int Score(string results) => results.Count(c => c == 'W');
        public static int Seed(int day, bool cup, int hand) =>
            unchecked((cup ? day / 7 * 7919 + 37 : day * 1009) * 31 + hand);

        public static RoundState Play(int seed, string moves)
        {
            return Play(new Shoe(new Random(seed)), moves);
        }

        public static RoundState Play(Shoe shoe, string moves, bool hitSoft17 = false)
        {
            var r = RoundEngine.Deal(new RoundState
            {
                Stake = TableCatalog.ByKey("headsup"), Bet = 100, Chips = 1000, ComebackOn = false,
            }, shoe, Array.Empty<string>());
            if (r.Phase == RoundPhase.Insurance) r = RoundEngine.DeclineInsurance(r, Array.Empty<string>());
            foreach (var move in moves)
            {
                if (r.Phase != RoundPhase.Playing) break;
                r = move switch
                {
                    'H' => RoundEngine.Hit(r, shoe),
                    'S' => RoundEngine.Stand(r),
                    'D' when RoundEngine.CanDouble(r) => RoundEngine.Double(r, shoe),
                    'P' when RoundEngine.CanSplit(r) => RoundEngine.Split(r, shoe),
                    _ => r,
                };
            }
            if (r.Phase != RoundPhase.Dealer) return r;
            while (RoundEngine.DealerShouldHit(r.DealerHand) ||
                   hitSoft17 && BlackjackRules.HandValue(r.DealerHand) == 17 && BlackjackRules.IsSoft(r.DealerHand))
                r = RoundEngine.DealerDraw(r, shoe);
            return Settlement.Settle(r with { HoleRevealed = true }, Array.Empty<string>());
        }

        // Each computer player sees the same ten openings. Only its own hand and the upcard guide play.
        public static int[] Rivals(int day)
        {
            var scores = new int[4];
            for (int n = 0; n < CupCount; n++)
            for (int i = 0; i < scores.Length; i++)
            {
                var seed = Seed(day, true, n);
                string moves = "";
                RoundState r;
                while ((r = Play(seed, moves)).Phase == RoundPhase.Playing)
                {
                    int total = BlackjackRules.HandValue(r.ActiveHand.Cards);
                    moves += i == 3 ? Suggest(r, true) : total < 15 + i ? 'H' : 'S';
                }
                if (r.RoundNet > 0) scores[i]++;
            }
            return scores;
        }

        // Six-deck stand-on-soft-17 guide. Never consult the hole card, remaining shoe or other seats.
        public static char Suggest(RoundState r, bool free = false)
        {
            if (r.Phase != RoundPhase.Playing) return '-';
            var cards = r.ActiveHand.Cards;
            var up = BlackjackRules.RankValue(r.DealerHand[0].Rank);
            var total = BlackjackRules.HandValue(cards);
            if (RoundEngine.CanSplit(r))
            {
                int rank = BlackjackRules.RankValue(cards[0].Rank);
                if (rank is 8 or 11 || (rank == 9 && up != 7 && up <= 9) ||
                    (rank is 2 or 3 or 7 && up <= 7) || (rank == 6 && up <= 6) ||
                    (rank == 4 && up is 5 or 6)) return 'P';
            }
            if (BlackjackRules.IsSoft(cards))
            {
                if (RoundEngine.CanDouble(r) && up <= 6 && (total switch
                {
                    13 or 14 => up >= 5, 15 or 16 => up >= 4, 17 or 18 => up >= 3, _ => false,
                })) return 'D';
                return total >= 19 || (total == 18 && up <= 8) ? 'S' : 'H';
            }
            if (!free && RoundEngine.CanSurrender(r) && (total == 16 && up >= 9 || total == 15 && up == 10)) return 'R';
            if (RoundEngine.CanDouble(r) && (total == 11 && up < 11 || total == 10 && up < 10 ||
                total == 9 && up >= 3 && up <= 6)) return 'D';
            return total >= 17 || total >= 13 && up <= 6 || total == 12 && up >= 4 && up <= 6 ? 'S' : 'H';
        }
    }
}
