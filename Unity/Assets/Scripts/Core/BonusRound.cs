using System;

namespace Blackjack.Core
{
    // Values are bit positions in the saved rotation. Keep the order stable.
    public enum BonusKind { HighCard, Color, Higher, Inside, Quick21, Dice, Memory, Safe, Ace, CountChips, Gold, Last }

    public sealed class BonusRound
    {
        public const int Count = 12;
        public readonly BonusKind Kind;
        public readonly int Profit;
        public readonly string Title;
        public bool Done { get; private set; }
        public bool Tied { get; private set; }
        public int Extra { get; private set; }
        public int Pick { get; private set; } = -1;
        public int First { get; private set; } = -1;
        public int Step { get; private set; }

        // Independent shuffled deck. The bonus never reads or changes the live shoe.
        readonly int[] cards = new int[6];
        public int Card(int i) => cards[i];
        static int ValueOf(int card) => 2 + card % 13;
        int Rank(int i) => ValueOf(cards[i]);
        public bool Red => cards[0]/13%2 == 1;
        public int Player21 => Total21(cards[0],cards[1],Pick == 0 ? cards[2] : -1);
        public bool DealerHits => Total21(cards[3],cards[4]) < 17;
        public int Dealer21 => Total21(cards[3],cards[4],DealerHits ? cards[5] : -1);
        readonly int[] dice = new int[5];
        public int Die(int i) => dice[i];
        public int PlayerDice => dice[0]+dice[1];
        public int DealerDice => dice[2]+dice[3];
        readonly int[] tiles = { 0,0,1,1,2,2 };
        public int Tile(int i) => tiles[i];
        public readonly int Trap, Target, Sum;
        public int Answer(int i) => Sum + (i - correct)*offset;
        readonly int correct, offset;
        public int Remaining { get; private set; }
        public int Taken { get; private set; }
        public const int Swaps = 4;
        readonly int[] stationary = new int[Swaps];
        public int SwapLeft(int i) => stationary[i]==0 ? 1 : 0;
        public int SwapRight(int i) => stationary[i]==2 ? 1 : 2;
        int ShuffledPosition(int at)
        {
            for (int i=0;i<Swaps;i++)
                at = at==SwapLeft(i) ? SwapRight(i) : at==SwapRight(i) ? SwapLeft(i) : at;
            return at;
        }
        public int AceAt => ShuffledPosition(1);
        public int AceCard(int index,bool preview)
        {
            if (index==(preview ? 1 : AceAt)) return 12;
            return index==(preview ? 0 : ShuffledPosition(0)) ? 0 : 26;
        }

        public BonusRound(BonusKind kind, int profit, Random rng)
        {
            Kind = kind;
            Profit = profit;
            var deck = new int[52];
            for (int i = 0; i < deck.Length; i++) deck[i] = i;
            for (int i = 51; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (deck[i], deck[j]) = (deck[j], deck[i]);
            }
            Array.Copy(deck, cards, cards.Length);
            switch (kind)
            {
                case BonusKind.HighCard: Title="High Card"; break;
                case BonusKind.Color: Title="Red or Black"; break;
                case BonusKind.Higher: Title="Higher or Lower"; break;
                case BonusKind.Inside:
                    Title="In or Out";
                    SetBounds(deck);
                    break;
                case BonusKind.Quick21: Title="Quick 21"; break;
                case BonusKind.Dice:
                    Title="Dice Duel";
                    for (int i=0;i<dice.Length;i++) dice[i]=rng.Next(1,7);
                    break;
                case BonusKind.Memory:
                    Title="Memory Match";
                    for (int i=tiles.Length-1;i>0;i--)
                    {
                        int j=rng.Next(i+1);
                        (tiles[i],tiles[j])=(tiles[j],tiles[i]);
                    }
                    break;
                case BonusKind.Safe: Title="Safe Picks"; Trap=rng.Next(5); break;
                case BonusKind.Ace:
                    Title="Follow the Ace";
                    for (int i=0;i<Swaps;i++)
                    {
                        // No immediate undo of the previous swap.
                        do { stationary[i]=rng.Next(3); }
                        while (i>0 && stationary[i]==stationary[i-1]);
                    }
                    break;
                case BonusKind.CountChips:
                    Title="Chip Count";
                    for (int i=0;i<5;i++) { tiles[i]=rng.Next(1,10); Sum+=tiles[i]; }
                    correct=rng.Next(3);
                    offset=rng.Next(1,3);
                    break;
                case BonusKind.Gold: Title="Gold Rush"; Target=rng.Next(2,8); break;
                case BonusKind.Last:
                    Title="Last Chip";
                    Remaining=rng.Next(2,4)*3+rng.Next(1,3);
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        void SetBounds(int[] deck)
        {
            // Keep the hidden third card fixed. Eleven other undealt cards
            // always span at least three ranks, so an inside rank is possible.
            for (int a=0;a<deck.Length;a++)
            for (int b=a+1;b<deck.Length;b++)
            {
                int low=deck[a], high=deck[b];
                if (low==cards[2] || high==cards[2]) continue;
                if (ValueOf(low)>ValueOf(high)) (low,high)=(high,low);
                if (ValueOf(high)-ValueOf(low)<2) continue;
                cards[0]=low;
                cards[1]=high;
                return;
            }
        }

        public static int Total21(int a,int b,int c=-1)
        {
            int Value(int id) => ValueOf(id)==14 ? 1 : Math.Min(10,ValueOf(id));
            int sum=Value(a)+Value(b)+(c<0?0:Value(c));
            bool ace=ValueOf(a)==14 || ValueOf(b)==14 || (c>=0 && ValueOf(c)==14);
            return ace && sum<=11 ? sum+10 : sum;
        }

        public int Options
        {
            get
            {
                if (Done) return 0;
                switch (Kind)
                {
                    case BonusKind.HighCard: case BonusKind.Dice: return 3;
                    case BonusKind.Memory: return Step==0 ? 1 : 6;
                    case BonusKind.Safe: return 5;
                    case BonusKind.Ace: case BonusKind.CountChips: return Step==0 ? 1 : 3;
                    case BonusKind.Gold: return 10;
                    case BonusKind.Last: return Math.Min(2,Remaining);
                    default: return 2;
                }
            }
        }

        public bool Choose(int index)
        {
            if (index<0 || index>=Options || index==First) return false;
            Step++;
            Pick=index;
            void Finish(int comparison)
            {
                Done=true;
                Tied=comparison==0;
                Extra=comparison>0 ? Profit : 0;
            }
            void Guess(bool correctGuess) => Finish(correctGuess ? 1 : -1);
            switch (Kind)
            {
                case BonusKind.HighCard: Finish(Rank(1+index)-Rank(0)); break;
                case BonusKind.Color: Guess(Red==(index==0)); break;
                case BonusKind.Higher: Finish((Rank(1)-Rank(0))*(index==0?1:-1)); break;
                case BonusKind.Inside:
                    if (Rank(2)==Rank(0) || Rank(2)==Rank(1)) Finish(0);
                    else Guess((Rank(0)<Rank(2) && Rank(2)<Rank(1))==(index==0));
                    break;
                case BonusKind.Quick21:
                    Finish(Player21>21 ? -1 : Dealer21>21 ? 1 : Player21-Dealer21);
                    break;
                case BonusKind.Dice:
                    if (index<2) dice[index]=dice[4];
                    Finish(PlayerDice-DealerDice);
                    break;
                case BonusKind.Memory:
                    if (Step==2) First=index;
                    if (Step==3) Guess(tiles[index]==tiles[First]);
                    break;
                case BonusKind.Safe:
                    if (Step==1 && index!=Trap) First=index;
                    else Guess(index!=Trap);
                    break;
                case BonusKind.Ace: if (Step==2) Guess(index==AceAt); break;
                case BonusKind.CountChips: if (Step==2) Guess(Answer(index)==Sum); break;
                case BonusKind.Gold: Guess(Math.Abs(index-Target)<=1); break;
                case BonusKind.Last:
                    Remaining-=index+1;
                    Taken=0;
                    if (Remaining==0) Finish(1);
                    else
                    {
                        Taken=Remaining%3==0 ? 1 : Remaining%3;
                        Remaining-=Taken;
                        if (Remaining==0) Finish(-1);
                    }
                    break;
            }
            return true;
        }
    }
}
