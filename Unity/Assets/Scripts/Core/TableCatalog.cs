using System.Linq;
using System.Text;

namespace Blackjack.Core
{
    public static class TableCatalog
    {
        public const int StartingChips = 1000;
        public const bool DealerHitsSoft17 = false;
        public const int OpponentSeats = 4;

        public static readonly int[] ChipDenoms = { 25, 50, 100, 500, 1000 };

        /// <summary>The tray of the high-limit rooms, where a $25 chip would never add up to the minimum.</summary>
        public static readonly int[] HighDenoms = { 500, 1000, 5000, 10000, 25000 };
        private const int HighLimitMin = 1000;
        private const int ClassicRooms = 3;

        public static readonly TableStake[] Tables =
        {
            new TableStake("bronze", "Bronze Table", 25, 500),
            new TableStake("silver", "Silver Table", 100, 1000),
            new TableStake("vip", "VIP Table", 500, 5000),
            // Smaller rooms, listed after the classic ladder (which TableRecommendation walks).
            new TableStake("trio", "Trio Table", 50, 1000, Opponents: 2),
            new TableStake("headsup", "Heads-Up", 100, 2000, Opponents: 0, SweepPot: false),
            new TableStake("duo", "Corner Table", 25, 1000, Opponents: 1),
            // Further up: opened by level (Levels.UnlockLevel) and chosen by the player, never recommended.
            new TableStake("club", "Night Club", 250, 2500),
            new TableStake("gold", "Gold Table", 1000, 10000),
            new TableStake("diamond", "Diamond Room", 2500, 25000, Opponents: 2),
            new TableStake("penthouse", "Penthouse", 5000, 50000, Opponents: 0, SweepPot: false),
            // The highest hand still standing takes every bet on the table, even when the dealer busts.
            new TableStake("highhand", "High Hand", 50, 1000, HighHand: true),
            new TableStake("showdown", "Showdown", 500, 5000, Opponents: 2, HighHand: true),
        };

        /// <summary>The rooms that make up the classic 5-seat ladder: the ones the lobby recommends from.</summary>
        public static bool IsClassic(TableStake stake) => Tables.Take(ClassicRooms).Contains(stake);

        /// <summary>A room whose minimum is out of reach of a rebuy or a video, so a short stack is sent to another table instead.</summary>
        public static bool IsHighLimit(TableStake stake) => stake != null && stake.Min >= HighLimitMin;

        // shortcut: the live firestore.rules accept only these keys and refuse the whole score report for any other;
        // send every room's key once rules listing the new ones are deployed.
        private static readonly string[] PresenceKeys = { "bronze", "silver", "vip", "trio", "headsup" };

        /// <summary>The room as friends see it, or "" for a room the server does not know yet.</summary>
        public static string PresenceKeyOf(TableStake stake) => PresenceKeys.Contains(stake?.Key) ? stake.Key : "";

        public static TableStake ByKey(string key) => Tables.FirstOrDefault(t => t.Key == key);

        /// <summary>Opponent seats at the room or event with this key; the classic count when there is neither.</summary>
        public static int OpponentsFor(string key) => (ByKey(key) ?? GameEvents.ByKey(key)?.Table)?.Opponents ?? OpponentSeats;

        /// <summary>Whether the room pools a sweep pot. No stake (tests, tutorial) behaves as a classic room.</summary>
        public static bool HasSweepPot(TableStake stake) => stake?.SweepPot ?? true;

        /// <summary>
        /// The chips a table may offer. A chip worth more than the table maximum can never form a legal
        /// bet, so it is not shown; the smallest chip always survives so the tray is never empty.
        /// </summary>
        public static int[] ChipDenomsFor(TableStake stake)
        {
            if (stake == null) return ChipDenoms;
            var allowed = (IsHighLimit(stake) ? HighDenoms : ChipDenoms).Where(d => d <= stake.Max).ToArray();
            return allowed.Length == 0 ? new[] { ChipDenoms[0] } : allowed;
        }

        /// <summary>Thousands-separated integer, equivalent to JS toLocaleString('en-US').</summary>
        public static string FormatChips(long n)
        {
            var digits = System.Math.Abs(n).ToString();
            var sb = new StringBuilder();
            for (var i = 0; i < digits.Length; i++)
            {
                if (i > 0 && (digits.Length - i) % 3 == 0) sb.Append(',');
                sb.Append(digits[i]);
            }
            return (n < 0 ? "-" : "") + sb;
        }
    }
}
