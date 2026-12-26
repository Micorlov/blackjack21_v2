using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Blackjack.Core
{
    // The single-hand code carries exactly three public cards, never the original shoe or hole card.
    public sealed record ClubChallenge(int Count, int Seed, int Target = -1)
    {
        public string Code(int score) => $"BJ{Count}-{Seed}-{score}";
        public string Display(int score) => Count == 1 ? ((score-8)*50).ToString("+0;-0;0")+" chips" : score+" / 5";

        // Half-stake units, offset by eight so a loss on two doubles is encoded as zero.
        public static int PerHundred(RoundReview review)
        {
            int score = 8;
            for (int i=0; i<review.Hands.Count; i++)
            {
                var h = review.Hands[i];
                int stake = h.Doubled ? 4 : 2;
                if (h.Status == HandStatus.Surrendered) score--;
                else if (review.Results[i] == RoundResult.Loss) score -= stake;
                else if (review.Results[i] == RoundResult.Win)
                    score += h.Cards.Count == 2 && BlackjackRules.HandValue(h.Cards) == 21 ? 3 : stake;
            }
            return score;
        }

        public static ClubChallenge Parse(string text)
        {
            if (text == null || text.Length > 4096) return null;
            var m = Regex.Match(text, @"\bBJ([15])-([0-9]{1,10})-([0-9]{1,2})\b", RegexOptions.IgnoreCase);
            if (!m.Success || !int.TryParse(m.Groups[2].Value, out var seed)) return null;
            var count = int.Parse(m.Groups[1].Value);
            var target = int.Parse(m.Groups[3].Value);
            if (count == 5 ? target > 5 : target > 16 || seed >= 52*52*52) return null;
            return new ClubChallenge(count, seed, target);
        }

        public static ClubChallenge FromReview(RoundReview review)
        {
            int packed = 0;
            foreach (var c in review.Frames()[0].Hands[0].Append(review.Dealer[0]))
                packed = packed*52 + Array.IndexOf(BlackjackRules.Suits,c.Suit)*13 + Array.IndexOf(BlackjackRules.Ranks,c.Rank);
            return new ClubChallenge(1, packed, PerHundred(review));
        }

        public RoundState Play(int index, string moves)
        {
            if (Count == 5) return ClubGames.Play(unchecked(Seed + 7919*index), moves);
            var rng = new Random(Seed);
            var cards = Shoe.Build(6, rng);
            int n = Seed;
            var opening = new PlayingCard[3];
            for (int i=0; i<3; i++, n/=52)
            {
                var c = new PlayingCard(BlackjackRules.Ranks[n%13], BlackjackRules.Suits[n%52/13]);
                cards.Remove(c);
                opening[i] = c;
            }
            cards.AddRange(opening);
            return ClubGames.Play(new Shoe(rng, cards),moves);
        }
    }
}
