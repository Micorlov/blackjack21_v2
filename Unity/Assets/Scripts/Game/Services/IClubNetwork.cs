using System;
using System.Collections.Generic;

namespace Blackjack.Game.Services
{
    public sealed record LiveMatch(string Host, string Guest, int Seed, bool Joined, string A, string B, DateTime Started);

    public interface IClubNetwork
    {
        void SaveClub(string json, Action<bool> done);
        void ReadClub(Action<string, DateTime> done);
        void OpenTable(string group, string guest, int seed, Action<bool> done);
        IDisposable WatchTables(Action<LiveMatch[]> onChange);
        void Act(LiveMatch match, char move, Action<bool> done);
        void Publish(string group, Dictionary<string, object> fields, Action<bool> done);
    }
}
