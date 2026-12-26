using System;
using System.Linq;
using System.Collections.Generic;

namespace Blackjack.Game
{
    /// <summary>One shuffled set per game session, independent of the shoe and betting RNG.</summary>
    public sealed class BustCalls
    {
        public static readonly IReadOnlyList<string> RecordedNames = new[]
        {
            "Mia", "Jordan", "Sam", "Priya", "Michael", "Alex", "David", "Daniel", "Sarah", "Emma",
            "Ben", "Chris", "John", "Mike", "Anna", "Dan", "Tom", "Max", "James", "Jack"
        };

        private readonly ShuffledLines _teases = new ShuffledLines("tease", 40);

        public static string NameKey(string displayName, bool hero = false) =>
            FirstNameKey(displayName) ?? (hero ? "player_bust" : "npc_bust");

        // Only fixed keys can reach Resources.Load. @ marks a display name for local synthesis.
        public static string FirstNameKey(string displayName)
        {
            var name = displayName?.Trim().Split(' ')[0];
            if (string.IsNullOrEmpty(name) || name.Length > 24 ||
                !name.All(c => char.IsLetter(c) || c == '-' || c == '\'' || c == '’' || c == '׳' ||
                    char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.NonSpacingMark) ||
                !name.Any(char.IsLetter) || name.Equals("Guest", StringComparison.OrdinalIgnoreCase) ||
                name.Equals("Player", StringComparison.OrdinalIgnoreCase))
                return null;
            // Reuse the recording for common Hebrew spellings even without a Hebrew voice pack.
            name = name switch
            {
                "מיה" or "מיאה" => "Mia", "ג׳ורדן" or "ג'ורדן" => "Jordan",
                "סאם" => "Sam", "פרייה" => "Priya", "מייקל" => "Michael",
                "אלכס" => "Alex", "דניאל" => "Daniel", "אמה" => "Emma", "בן" => "Ben",
                "כריס" => "Chris", "ג'ון" or "ג׳ון" => "John", "מייק" => "Mike",
                "אנה" => "Anna", "דן" => "Dan", "טום" => "Tom", "מקס" => "Max",
                "ג'יימס" or "ג׳יימס" => "James", "ג'ק" or "ג׳ק" => "Jack",
                _ => name
            };
            var recorded = RecordedNames.FirstOrDefault(n => n.Equals(name, StringComparison.OrdinalIgnoreCase));
            return recorded != null ? "name" + recorded : "@" + name;
        }

        public string[] Next(string nameKey) => new[] { nameKey, _teases.Next() };
    }

    internal sealed class ShuffledLines
    {
        private readonly Random _random = new Random();
        private readonly string[] _lines;
        private int _remaining;
        private string _last;

        public ShuffledLines(string prefix, int count) =>
            _lines = Enumerable.Range(1, count).Select(i => $"{prefix}{i:00}").ToArray();

        public string Next()
        {
            if (_remaining == 0)
            {
                _remaining = _lines.Length;
                for (int i = _lines.Length - 1; i > 0; --i)
                {
                    int j = _random.Next(i + 1);
                    (_lines[i], _lines[j]) = (_lines[j], _lines[i]);
                }
                if (_lines[^1] == _last) (_lines[^1], _lines[0]) = (_lines[0], _lines[^1]);
            }
            _last = _lines[--_remaining];
            return _last;
        }
    }
}
