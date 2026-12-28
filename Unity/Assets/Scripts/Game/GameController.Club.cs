using System;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game.Services;

namespace Blackjack.Game
{
    public sealed partial class GameController
    {
        private readonly Random _clubRandom = new Random();
        private BonusRound _bonusGame;
        public bool CheckShoes { get; set; }
        public int ClubDay => ClubProgress.UtcDay(_now());
        public ClubProgress Club => State.Club.Today(ClubDay);
        public int PracticeSeed() => _clubRandom.Next();

        public void ChangeClub(Func<ClubProgress, ClubProgress> change)
        {
            Set(s => s with { Club = change(s.Club.Today(ClubDay)) });
            ScheduleSave();
            FlushSave();
        }

        public void CollectClub()
        {
            if (State.Screen != AppScreen.Lobby || Club.Bank <= 0) return;
            var c = Club;
            Set(s => s with { Club = c with { Bank = 0 }, Round = s.Round with { Chips = s.Chips + c.Bank } });
            ScheduleSave();
            FlushSave();
            HapticCelebrate();
            PlaySfx(GameSfx.Chip);
            Report(AnalyticsEvent.ClubCollected, ("chips", c.Bank));
        }

        // Consume the invitation before exposing any random information.
        public BonusRound StartBonus()
        {
            var c = Club;
            if (c.BonusValue <= 0 || (State.Screen == AppScreen.Table && Round.Phase != RoundPhase.Settlement)) return null;
            _bonusGame = new BonusRound((BonusKind)c.BonusKindId, c.BonusValue, _clubRandom);
            ChangeClub(p => p with { BonusValue = 0 });
            return _bonusGame;
        }

        public bool PickBonus(BonusRound game, int index)
        {
            if (game == null || game != _bonusGame || !game.Choose(index)) return false;
            if (game.Done)
            {
                _bonusGame = null;
                Report(AnalyticsEvent.BonusGameFinished, ("game", game.Kind.ToString()), ("won", game.Extra));
                if (game.Extra > 0)
                {
                    ChangeClub(c => c with { Bank = c.Bank + game.Extra, BonusWins = c.BonusWins + 1 });
                    HapticCelebrate();
                    PlaySfx(GameSfx.Chip);
                }
            }
            return true;
        }

        // A free hand can be resumed after any choice. A second click on a stale page cannot score twice.
        public RoundState PlayClubHand(ClubMode mode, int seed, string moves)
        {
            if (mode == ClubMode.Practice) return ClubGames.Play(seed, moves);
            var p = Club;
            bool cup = mode == ClubMode.Cup;
            var scores = cup ? p.Cup : p.Daily;
            var previous = cup ? p.CupMoves : p.DailyMoves;
            int limit = cup ? ClubGames.CupCount : ClubGames.DailyCount;
            if (scores.Length >= limit || seed != ClubGames.Seed(p.Day, cup, scores.Length) ||
                !moves.StartsWith(previous, StringComparison.Ordinal) || moves.Length > previous.Length + 1) return null;
            var r = ClubGames.Play(seed, moves);
            if (r.Phase == RoundPhase.Settlement)
            {
                scores += r.RoundNet > 0 ? "W" : r.RoundNet == 0 ? "T" : "L";
                moves = "";
            }
            else if (previous == moves) return r;
            if (!cup && scores.Length == limit && ClubGames.Score(scores) >= 3)
                p = p with { MayaMedals = p.MayaMedals + 1 };
            if (cup && scores.Length == limit && ClubGames.Score(scores) >= ClubGames.Rivals(p.Day).Max())
                p = p with { CupsWon = p.CupsWon + 1, Bank = p.Bank + 250 };
            ChangeClub(_ => cup ? p with { Cup = scores, CupMoves = moves } : p with { Daily = scores, DailyMoves = moves });
            return r;
        }
    }
}
