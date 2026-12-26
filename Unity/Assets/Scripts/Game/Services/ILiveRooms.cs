using System;
using Blackjack.Core;

namespace Blackjack.Game.Services
{
    public enum LiveAction { Duel, Tournament, Join, Leave, Start, Move, Advance, Close }
    public interface ILiveRooms
    {
        IDisposable ListenRoom(string code, Action<LiveRoom> receive, Action unavailable);
        void ChangeRoom(string code, LiveRoom seen, LiveAction action, char move, Action<bool> done);
    }
}
