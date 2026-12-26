using System;
using System.Collections.Generic;
using System.Linq;

namespace Blackjack.Core
{
    /// <summary>Heads-Up scores rounds, independent of chip amounts and insurance.</summary>
    public sealed record DuelScore(int You = 0, int Maya = 0, int Won = 0, int Played = 0)
    {
        public const int Target = 3;
        public bool Finished => You == Target || Maya == Target;

        public DuelScore StartDeal() => Finished ? this with { You = 0, Maya = 0 } : this;

        public DuelScore Score(int wins, int losses)
        {
            var current = StartDeal();
            if (wins == losses) return current;
            var next = wins > losses ? current with { You = current.You + 1 } : current with { Maya = current.Maya + 1 };
            if (!next.Finished) return next;
            return next with { Played = Played + 1, Won = Won + (next.You == Target ? 1 : 0) };
        }
    }

    /// <summary>Local, read-only receipt. No player identifiers, shoe or live game references.</summary>
    public sealed record RoundReview(string Table, int Number, IReadOnlyList<PlayingCard> Dealer,
        IReadOnlyList<Hand> Hands, IReadOnlyList<RoundResult> Results, int Insurance, int Sweep, int Net)
    {
        public const int Limit = 20;
        public SideGame Side { get; init; }
        public int SideReturn { get; init; }
        public int Stake => Hands.Sum(h => h.Bet) + Insurance + (Side == SideGame.None ? 0 : SideWager.Cost);

        public static IReadOnlyList<RoundReview> Record(RoundState round, IReadOnlyList<RoundResult> history, int sweep, int net)
        {
            if (round.Stake == null || round.DealerHand.Count < 2 || round.Hands.Any(h => h.Cards.Count < 2))
                return round.Reviews;
            var review = new RoundReview(round.Stake.Key, round.Stats.HandsPlayed + round.Hands.Count,
                round.DealerHand.ToArray(), round.Hands.Select(h => h with { Cards = h.Cards.ToArray() }).ToArray(),
                history.Skip(history.Count - round.Hands.Count).ToArray(), round.InsuranceBet, sweep, net) { Side = round.Side, SideReturn = round.SideReturn };
            return round.Reviews.Prepend(review).Take(Limit).ToArray();
        }

        // Split deals the second card to both hands immediately. Restore the original pair before that step.
        public IReadOnlyList<ReviewFrame> Frames()
        {
            var frames = new List<ReviewFrame>();
            var opening = Hands.Count == 1 ? Hands[0].Cards.Take(2).ToArray() : Hands.Select(h => h.Cards[0]).ToArray();
            var visible = new List<IReadOnlyList<PlayingCard>> { opening };
            void Add(ReviewStep step, int dealerCount = 1, int hand = 0) =>
                frames.Add(new ReviewFrame(step, Dealer.Take(dealerCount).ToArray(), visible.ToArray(), hand));

            Add(ReviewStep.Deal);
            if (Insurance > 0) Add(ReviewStep.Insurance);
            if (Hands.Count == 2)
            {
                visible = Hands.Select(h => (IReadOnlyList<PlayingCard>)h.Cards.Take(2).ToArray()).ToList();
                Add(ReviewStep.Split);
            }
            for (int i = 0; i < Hands.Count; i++)
            {
                var h = Hands[i];
                for (int n = 3; n <= h.Cards.Count; n++)
                {
                    visible[i] = h.Cards.Take(n).ToArray();
                    Add(h.Doubled ? ReviewStep.Double : ReviewStep.Hit, hand: i);
                }
                if (h.Status == HandStatus.Surrendered) Add(ReviewStep.Surrender, hand: i);
                if (h.Status == HandStatus.Stood && !h.Doubled) Add(ReviewStep.Stand, hand: i);
            }
            for (int n = 2; n <= Dealer.Count; n++) Add(ReviewStep.Dealer, n);
            Add(ReviewStep.Result, Dealer.Count);
            return frames;
        }
    }

    public enum ReviewStep { Deal, Insurance, Split, Hit, Double, Stand, Surrender, Dealer, Result }

    public sealed record ReviewFrame(ReviewStep Step, IReadOnlyList<PlayingCard> Dealer,
        IReadOnlyList<IReadOnlyList<PlayingCard>> Hands, int ActiveHand);
}
