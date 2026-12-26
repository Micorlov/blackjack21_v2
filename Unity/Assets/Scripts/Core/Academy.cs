using System.Collections.Generic;
using System.Linq;

namespace Blackjack.Core
{
    public sealed record Decision(int Frame, char Actual, char Guide, string Reason);

    public static class Academy
    {
        // Rebuild only the information available immediately before each move.
        public static IEnumerable<Decision> Explain(RoundReview review)
        {
            var frames = review.Frames();
            for (int i = 1; i < frames.Count; i++)
            {
                var frame = frames[i];
                char actual = frame.Step switch
                {
                    ReviewStep.Hit => 'H', ReviewStep.Double => 'D', ReviewStep.Stand => 'S',
                    ReviewStep.Split => 'P', ReviewStep.Surrender => 'R', _ => '-'
                };
                if (actual == '-') continue;
                var before = frames[i-1];
                var hand = before.Hands[frame.ActiveHand];
                var r = new RoundState
                {
                    Phase = RoundPhase.Playing, DealerHand = before.Dealer,
                    Hands = before.Hands.Select(cards => new Hand(cards,100)).ToArray(),
                    ActiveHandIndex = frame.ActiveHand
                };
                char guide = ClubGames.Suggest(r);
                int total = BlackjackRules.HandValue(hand);
                string value = (BlackjackRules.IsSoft(hand) ? "Soft " : "") + total + " against " + before.Dealer[0].Rank;
                string reason = guide switch
                {
                    'D' => "A favorable one-card draw makes doubling worthwhile.",
                    'P' => "Playing this pair separately improves the expected return.",
                    'R' => "Giving up half the stake limits the expected loss here.",
                    'S' when total < 17 => "Let the dealer risk going over 21.",
                    'S' => "Another card is more likely to hurt this hand than help.",
                    'H' when total <= 11 => "One more card cannot bust this hand.",
                    'H' when BlackjackRules.IsSoft(hand) => "The ace can drop to one if necessary.",
                    _ => "Standing leaves too little chance against this upcard."
                };
                yield return new Decision(i,actual,guide,value+". "+reason);
            }
        }
    }
}
