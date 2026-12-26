using System;
using System.Collections.Generic;
using System.Linq;

namespace Blackjack.Core
{
    // One common opening per round. Only decisions are synchronized, never chips or claimed scores.
    public sealed class LiveRoom
    {
        public const int Seconds = 60;
        public const int LobbyMinutes = 10;
        public DateTime Created, Since;
        public int Hands;
        public bool Started;
        public string[] Seats;
        public Dictionary<string, string> Moves = new();
        public List<Dictionary<string, string>> Past = new();
        public int Index => Past.Count;
        public bool Finished => Index == Hands;
        public bool Full => Seats.Length >= (Hands == 1 ? 2 : 4);
        public DateTime Deadline => Since.AddSeconds(Started ? Seconds : LobbyMinutes * 60);
        public string Run(string uid) => Moves.TryGetValue(uid, out var s) ? s : "";
        public bool Locked(string uid) => Run(uid).EndsWith("Z", StringComparison.Ordinal);
        public bool AllLocked => Seats.All(Locked);

        // Use the server creation time at millisecond precision on both SDKs.
        public int Seed(int index) => unchecked((int)(Created.Ticks / TimeSpan.TicksPerMillisecond) + 104729 * index);
        public RoundState Hand(string uid) => ClubGames.Play(Seed(Index), Run(uid).TrimEnd('Z'));

        public static bool Legal(RoundState r, char move) => r.Phase == RoundPhase.Playing &&
            (move == 'H' || move == 'S' || move == 'P' && RoundEngine.CanSplit(r) ||
             move == 'D' && RoundEngine.CanDouble(r));

        // A natural needs only an acknowledgement. The final move locks the hand in the same write.
        public string Append(string uid, char move)
        {
            if (!Started || Finished || !Seats.Contains(uid) || Locked(uid)) return null;
            var r = Hand(uid);
            if (move == 'Z') return r.Phase == RoundPhase.Settlement ? Run(uid) + "Z" : null;
            if (!Legal(r, move)) return null;
            var next = Run(uid) + move;
            return ClubGames.Play(Seed(Index), next).Phase == RoundPhase.Settlement ? next + "Z" : next;
        }

        // Revalidate the whole sequence before scoring. A timeout or invalid play loses the base stake.
        public RoundState Replay(int index, string uid)
        {
            var plays = index == Index ? Moves : Past[index];
            if (!plays.TryGetValue(uid, out var run) || !run.EndsWith("Z", StringComparison.Ordinal)) return null;
            var seed = Seed(index);
            var hand = ClubGames.Play(seed, "");
            for (int i = 0; i < run.Length - 1; i++)
            {
                if (!Legal(hand, run[i])) return null;
                hand = ClubGames.Play(seed, run.Substring(0, i + 1));
            }
            return hand.Phase == RoundPhase.Settlement ? hand : null;
        }

        public int Score(string uid) => Enumerable.Range(0, Index).Sum(n => Replay(n, uid)?.RoundNet ?? -100);
    }
}
