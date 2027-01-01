using Blackjack.Core;
using Blackjack.Game.Services;

namespace Blackjack.Game
{
    // Optional lines use only the player's cards until the result is on the table.
    public static class MayaBanter
    {
        public static string Greeting(RoundState hand, int talk, bool firstVisit)
        {
            if (talk == 2) return null;
            if (hand.Stake?.Key == "headsup")
            {
                var duel = hand.Duel;
                if (duel.Finished)
                {
                    if (duel.You == 3) return "mayaDuel";
                    if (duel.You == 2) return "mayaClose";
                }
                return MatchPoint(duel) ?? (duel.You == 0 && duel.Maya == 0 ? "challenge" : "deal");
            }
            if (firstVisit) return "quickCall";
            if (talk == 1) return hand.Stats.HandsPlayed % 2 == 0 ? "mayaGlad" : "mayaGrin";
            return "welcome";
        }

        private static string MatchPoint(DuelScore duel)
        {
            if (duel.Finished) return null;
            if (duel.You == 2) return duel.Maya == 2 ? "deciding" : "yourPoint";
            return duel.Maya == 2 ? "myPoint" : null;
        }

        // The regular card, blackjack and sweep calls remain the fallback.
        public static string Result(RoundState hand, GameVoice cue, int talk)
        {
            if (talk == 2 || hand.Phase != RoundPhase.Settlement) return null;
            var stats = hand.Stats;
            switch (cue)
            {
                case GameVoice.PlayerWin:
                    if (stats.Wins == 1) return "mayaFirst";
                    if (stats.CurrentStreak == 3) return "mayaStreak";
                    if (talk == 1 && stats.Wins % 2 == 0) return stats.Wins % 4 == 0 ? "win" : "mayaRooting";
                    return stats.Wins % 2 == 0 ? "win3" : "you";
                case GameVoice.PlayerLose:
                    if (hand.Hands.Count == 1 && hand.ActiveHand.Status == HandStatus.Stood &&
                        BlackjackRules.HandValue(hand.DealerHand) - BlackjackRules.HandValue(hand.ActiveHand.Cards) == 1)
                        return "lose3";
                    if (talk == 1 && stats.Losses % 3 == 0) return "lose2";
                    return stats.Losses % 2 == 0 ? "dealer" : "mayaKind";
                case GameVoice.Push when hand.Hands.Count == 1:
                    if (talk == 1 && stats.Pushes % 3 == 0) return "mayaTie";
                    return stats.Pushes % 2 == 0 ? "even" : "split";
                default: return null;
            }
        }

        public static string AfterResult(RoundState hand, int talk, string spoken)
        {
            if (talk == 2 || hand.Phase != RoundPhase.Settlement) return null;
            if (hand.Stake?.Key == "headsup" && hand.MessageType != MessageType.Push)
            {
                var score = hand.Duel;
                if (score.Finished)
                    return score.You == 3 ? (score.Maya == 0 ? "mayaSweep" : "duelWon") : "duelLost";
                var point = MatchPoint(score);
                if (point != null) return point;
            }
            if (hand.MessageType != MessageType.Win) return null;
            if (hand.Stats.Wins == 1 && spoken != "mayaFirst") return "mayaFirst";
            if (hand.Stats.CurrentStreak == 3 && spoken != "mayaStreak") return "mayaStreak";
            if (hand.Stats.CurrentStreak > 3 && hand.Stats.CurrentStreak % 2 == 0) return "streak";
            if (hand.Hands.Count != 1) return null;
            var cards = hand.ActiveHand.Cards;
            int dealer = BlackjackRules.HandValue(hand.DealerHand);
            if (cards.Count > 2 && hand.DealerHand.Count == 2 && BlackjackRules.HandValue(cards) == dealer + 1)
                return cards[^1].Rank == "2" ? "mayaApology" : "mayaBreath";
            if (hand.ActiveHand.Doubled) return "mayaWarm";
            if (dealer > 21 && hand.DealerHand.Count > 2) return "mayaSpeech";
            if (hand.Stats.Wins > 0 && hand.Stats.Wins % 4 == 0) return "mayaWit";
            return null;
        }
    }
}
