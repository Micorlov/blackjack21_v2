using System;
using System.Linq;
using System.Collections.Generic;

namespace Blackjack.Core
{
    // Every seat plays its own stake against one dealer. Replaying a short move log
    // lets two clients independently render the same deal without publishing the shoe.
    public static class SharedTable
    {
        public static RoundState Play(int seed, IReadOnlyList<string> seats, int decks = 6, bool soft17 = false)
        {
            if (seats.Count < 2 || seats.Count > 3 || decks < 1 || decks > 8) throw new ArgumentOutOfRangeException();
            var rng = new Random(seed);
            var shoe = new Shoe(rng,Shoe.Build(decks,rng));
            PlayingCard[] Pair() => new[] {shoe.Draw(),shoe.Draw()};
            var hands = seats.Select(_ => Pair()).Select(cards =>
                new Hand(cards,100,BlackjackRules.HandValue(cards)==21 ? HandStatus.Blackjack : HandStatus.Active)).ToArray();
            var dealer = Pair();
            var r = new RoundState { DealerHand = dealer, Hands = hands, Chips = 1000-100*seats.Count,
                Phase = RoundPhase.Playing, Stake = TableCatalog.ByKey("headsup"), ComebackOn = false };
            if (BlackjackRules.HandValue(dealer) != 21)
            {
                for (int i=0;i<hands.Length;i++)
                {
                    if (hands[i].Status != HandStatus.Active) continue;
                    r = r with { ActiveHandIndex = i };
                    foreach (char move in seats[i])
                    {
                        if (r.Hands[i].Status != HandStatus.Active) break;
                        r = move switch
                        {
                            'H' => RoundEngine.Hit(r,shoe),
                            'S' => RoundEngine.Stand(r),
                            'D' when RoundEngine.CanDouble(r) => RoundEngine.Double(r,shoe),
                            _ => r
                        };
                    }
                    if (r.Hands[i].Status == HandStatus.Active) return r;
                }
                while (RoundEngine.DealerShouldHit(r.DealerHand) || soft17 && BlackjackRules.HandValue(r.DealerHand) == 17
                    && BlackjackRules.IsSoft(r.DealerHand)) r = RoundEngine.DealerDraw(r,shoe);
            }
            return Settlement.Settle(r with { HoleRevealed = true },Array.Empty<string>());
        }
    }

    public sealed class Knockout
    {
        public readonly int[] Scores = new int[4];
        public int Round { get; private set; }
        public int Out { get; private set; } = -1;
        public bool Finished => Round == 6 || Out == 0;
        readonly int start;
        public Knockout(int seed) => start = seed;
        public RoundState Play(string moves) => ClubGames.Play(unchecked(start+Round),moves);
        public void Finish(string moves)
        {
            if (Finished || Play(moves).Phase != RoundPhase.Settlement) return;
            Scores[0] += Play(moves).RoundNet;
            for (int i=1;i<4;i++)
            {
                if (i==Out) continue;
                var bot = Play("");
                string actions = "";
                while (bot.Phase == RoundPhase.Playing)
                {
                    actions += i == 3 ? ClubGames.Suggest(bot,true) : BlackjackRules.HandValue(bot.ActiveHand.Cards) < 14+i ? 'H' : 'S';
                    bot = Play(actions);
                }
                Scores[i] += bot.RoundNet;
            }
            Round++;
            if (Round == 3) Out = Enumerable.Range(0,4).OrderBy(i => Scores[i]).ThenByDescending(i => i).First();
        }
    }
}
