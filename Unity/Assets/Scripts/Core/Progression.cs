using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Blackjack.Core
{
    /// <summary>Hour/day bucket keys and the points that roll over with them.</summary>
    public static class Points
    {
        public static string DayKeyOf(DateTime t) =>
            t.Year.ToString("0000", CultureInfo.InvariantCulture) + "-"
            + t.Month.ToString("00", CultureInfo.InvariantCulture) + "-"
            + t.Day.ToString("00", CultureInfo.InvariantCulture);

        public static string HourKeyOf(DateTime t) =>
            DayKeyOf(t) + "T" + t.Hour.ToString("00", CultureInfo.InvariantCulture);

        /// <summary>A bucket's points count only while its key is the current one; otherwise they reset.</summary>
        public static int Rolled(int points, string bucketKey, string currentKey) =>
            bucketKey == currentKey ? points : 0;
    }

    public sealed record RankedPlayer(string Id, string Name, int Points);

    public static class Ranking
    {
        public static int RankOf(string heroId, IReadOnlyList<RankedPlayer> players)
        {
            var hero = players.FirstOrDefault(p => p.Id == heroId);
            if (hero == null) return players.Count + 1;
            return players.Count(p => p.Id != heroId && p.Points > hero.Points) + 1;
        }

        /// <summary>Players who were not ahead of the hero before and now are.</summary>
        public static IReadOnlyList<RankedPlayer> Overtakers(
            IReadOnlyList<RankedPlayer> before, IReadOnlyList<RankedPlayer> after, string heroId)
        {
            int PointsOf(string id, IReadOnlyList<RankedPlayer> list, int orElse) =>
                list.FirstOrDefault(p => p.Id == id)?.Points ?? orElse;

            var heroBefore = PointsOf(heroId, before, 0);
            var heroAfter = PointsOf(heroId, after, heroBefore);
            // Absent from "before" (just joined) counts as previously not ahead.
            return after.Where(p => p.Id != heroId && p.Points > heroAfter
                                    && PointsOf(p.Id, before, heroBefore) <= heroBefore).ToList();
        }
    }

    public static class DailyBonus
    {
        public const int Chips = 250;
        public const int Day7Chips = 1000;
        public const int StreakDays = 7;
        public static readonly TimeSpan Cooldown = TimeSpan.FromHours(24);
        public static readonly TimeSpan StreakWindow = TimeSpan.FromHours(48);

        /// <summary>The streak day a claim made at <paramref name="now"/> lands on (1..7).</summary>
        public static int NextStreakDay(int lastStreakDay, DateTime? lastClaimAt, DateTime now)
        {
            if (lastClaimAt == null || lastStreakDay <= 0) return 1;
            if (now - lastClaimAt.Value > StreakWindow) return 1;
            return lastStreakDay >= StreakDays ? 1 : lastStreakDay + 1;
        }

        public static int RewardForDay(int day) => day >= StreakDays ? Day7Chips : Chips;

        public static bool IsReady(DateTime? lastClaimAt, DateTime now) =>
            lastClaimAt == null || now - lastClaimAt.Value >= Cooldown;

        public static DateTime? NextAt(DateTime? lastClaimAt) => lastClaimAt?.Add(Cooldown);

        public static string CountdownLabel(DateTime lastClaimAt, DateTime now) =>
            Countdown.Label(lastClaimAt.Add(Cooldown) - now);
    }

    public static class Rebuy
    {
        public static readonly TimeSpan Cooldown = TimeSpan.FromHours(4);
        public const int Chips = 1000;

        public static bool IsReady(DateTime? lastRebuyAt, DateTime now) =>
            lastRebuyAt == null || now - lastRebuyAt.Value >= Cooldown;

        public static string CountdownLabel(DateTime lastRebuyAt, DateTime now) =>
            Countdown.Label(lastRebuyAt.Add(Cooldown) - now);
    }

    /// <summary>The chips a rewarded video pays. The cooldown keeps it a top-up, smaller and more often than a rebuy.</summary>
    public static class AdReward
    {
        public static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(30);
        public const int Chips = 500;

        /// <summary>Most rewarded videos paid per local calendar day, so the offer cannot be farmed.</summary>
        public const int DailyCap = 5;

        /// <summary>The low-chips offer appears when the stack falls under this many minimum bets (and is not already empty).</summary>
        public const int LowChipsBets = 3;

        public static bool IsReady(DateTime? lastRewardAt, DateTime now) =>
            lastRewardAt == null || now - lastRewardAt.Value >= Cooldown;

        /// <summary>Videos already paid today: <paramref name="count"/> only counts while <paramref name="dayKey"/> is today's date.</summary>
        public static int PaidToday(int count, string dayKey, DateTime now) => dayKey == Points.DayKeyOf(now) ? count : 0;

        public static int LeftToday(int count, string dayKey, DateTime now) => Math.Max(0, DailyCap - PaidToday(count, dayKey, now));

        /// <summary>Cooled down and under the daily cap.</summary>
        public static bool IsAvailable(DateTime? lastRewardAt, int count, string dayKey, DateTime now) =>
            IsReady(lastRewardAt, now) && LeftToday(count, dayKey, now) > 0;

        public static string CountdownLabel(DateTime lastRewardAt, DateTime now) =>
            Countdown.Label(lastRewardAt.Add(Cooldown) - now);
    }

    /// <summary>
    /// When a full-screen ad may break between hands: never during the tutorial, never before a new player's
    /// <see cref="FirstAfterHands"/>th hand, and capped by hands and by time.
    /// </summary>
    public static class AdPacing
    {
        /// <summary>Hands that must be finished since the last full-screen ad. Both limits apply: this many hands AND <see cref="MinGap"/>.</summary>
        public const int HandsBetween = 5;
        public static readonly TimeSpan MinGap = TimeSpan.FromMinutes(4);

        /// <summary>
        /// Lifetime hands before the first break ad. Analytics (Nov 2026) showed half of new players gone between hand 1 and hand 10,
        /// so the first ad waits until past that point.
        /// </summary>
        public const int FirstAfterHands = 15;

        public static bool IsDue(int handsSinceAd, DateTime? lastAdAt, DateTime now, bool tutorialDone, int handsPlayed) =>
            tutorialDone && handsPlayed >= FirstAfterHands && handsSinceAd >= HandsBetween
            && (lastAdAt == null || now - lastAdAt.Value >= MinGap);
    }

    public static class Countdown
    {
        /// <summary>"3h 12m" / "45m", rounded up to the minute; empty once the time has passed.</summary>
        public static string Label(TimeSpan left)
        {
            if (left <= TimeSpan.Zero) return "";
            var minutes = (int)Math.Ceiling(left.TotalSeconds / 60);
            var h = minutes / 60;
            var m = minutes % 60;
            return h > 0 ? $"{h}h {m}m" : $"{m}m";
        }
    }

    public static class PlayStreak
    {
        public const int BonusStep = 50;
        public const int BonusCapDays = 5;
        public const int ReminderHour = 20;

        public static string PreviousDayKey(DateTime now) => Points.DayKeyOf(now.Date.AddDays(-1));

        public static bool PlayedToday(string lastDayKey, DateTime now) => lastDayKey == Points.DayKeyOf(now);

        /// <summary>The streak after a hand is settled at <paramref name="now"/>.</summary>
        public static (int Streak, string DayKey) Advance(int streak, string lastDayKey, DateTime now)
        {
            var today = Points.DayKeyOf(now);
            if (lastDayKey == today) return (streak, today);
            if (lastDayKey == PreviousDayKey(now)) return (streak + 1, today);
            return (1, today);
        }

        /// <summary>The streak as it stands now — it lapses if neither today nor yesterday was played.</summary>
        public static int Live(int streak, string lastDayKey, DateTime now)
        {
            var today = Points.DayKeyOf(now);
            return lastDayKey == today || lastDayKey == PreviousDayKey(now) ? streak : 0;
        }

        public static int BonusChips(int liveStreak) => Math.Min(liveStreak, BonusCapDays) * BonusStep;

        /// <summary>When to nag about a streak ending, or null when there is nothing to remind about.</summary>
        public static DateTime? ReminderAt(int liveStreak, bool playedToday, DateTime now)
        {
            if (liveStreak == 0) return null;
            var todayAt = now.Date.AddHours(ReminderHour);
            if (playedToday) return todayAt.AddDays(1);
            return now < todayAt ? todayAt : (DateTime?)null;
        }
    }

    public static class ReviewPrompt
    {
        public const int MaxRequests = 3;
        /// <summary>A hand whose net win is at least this many times the stake is a "big win".</summary>
        public const int BigWinMultiple = 5;
        // Failure: the store was never asked (no Play, not Android), so nothing was shown and a retry may come sooner.
        public static readonly TimeSpan FailureCooldown = TimeSpan.FromDays(14);
        public static readonly TimeSpan SuccessCooldown = TimeSpan.FromDays(30);
        /// <summary>Never in the first session: the player must have been around for a full day first.</summary>
        public static readonly TimeSpan MinAge = TimeSpan.FromHours(24);
        /// <summary>App launches needed first, this one included, so the first session never asks.</summary>
        public const int MinSessions = 3;

        /// <summary>
        /// A settled hand worth being happy about: the hero took the sweep pot, had a natural blackjack, or netted at least
        /// <see cref="BigWinMultiple"/> times the stake. <c>RoundNet</c> already includes the 3:2 on a natural and any sweep pot,
        /// and <c>RoundStake</c> is the hero's bets plus insurance.
        /// </summary>
        public static bool IsBigWin(RoundState before, RoundState settled)
        {
            if (settled.Phase != RoundPhase.Settlement || settled.MessageType != MessageType.Win) return false;
            if (settled.SweepAmount > 0 && settled.SweepInfo != null && settled.SweepInfo.HeroTook) return true;
            if (settled.Stats.Blackjacks > before.Stats.Blackjacks) return true;
            return settled.RoundStake > 0 && settled.RoundNet >= BigWinMultiple * settled.RoundStake;
        }

        /// <summary>
        /// Ask after a big win, once the player is past their first day, at most once per 30 days after Play was asked (14 after a
        /// failed launch) and three times in all, and only from the third app launch on. Only the official Play in-app review is ever used: no pre-question, no reward, no rating gate.
        /// </summary>
        public static bool ShouldPrompt(
            bool bigWin, DateTime now, long firstSeenAtMs, long lastAttemptAtMs, int completedRequests, bool lastRequestSucceeded,
            int sessions)
        {
            if (!bigWin || completedRequests >= MaxRequests || sessions < MinSessions) return false;
            if (firstSeenAtMs <= 0) return false;
            var first = DateTimeOffset.FromUnixTimeMilliseconds(firstSeenAtMs).LocalDateTime;
            if (now - first < MinAge) return false;
            if (lastAttemptAtMs <= 0) return true;
            var last = DateTimeOffset.FromUnixTimeMilliseconds(lastAttemptAtMs).LocalDateTime;
            return now - last >= (lastRequestSucceeded ? SuccessCooldown : FailureCooldown);
        }
    }

    public static class TableRecommendation
    {
        public const int HandsOfHeadroom = 4;

        /// <summary>The highest open table whose minimum the stack covers at least four times over.</summary>
        public static TableStake For(int chips, int level = int.MaxValue)
        {
            var best = TableCatalog.Tables[0];
            foreach (var t in TableCatalog.Tables)
                if (TableCatalog.IsClassic(t) && chips >= t.Min * HandsOfHeadroom && Levels.IsUnlocked(t.Key, level)) best = t;
            return best;
        }
    }

    public static class Flags
    {
        private static readonly string[] Pool =
        {
            "🇺🇸", "🇬🇧", "🇨🇦", "🇦🇺", "🇩🇪", "🇫🇷", "🇮🇹", "🇪🇸", "🇧🇷", "🇯🇵",
            "🇰🇷", "🇮🇳", "🇲🇽", "🇳🇱", "🇸🇪", "🇮🇱", "🇿🇦", "🇦🇷", "🇹🇷", "🇵🇱",
        };

        /// <summary>A stable flag for an id — the same hash the Flutter app uses.</summary>
        public static string ForId(string id)
        {
            if (string.IsNullOrEmpty(id)) return Pool[0];
            var hash = 0;
            foreach (var unit in id) hash = (hash * 31 + unit) & 0x7fffffff;
            return Pool[hash % Pool.Length];
        }
    }

    /// <summary>Counts whole seconds of foreground play, pausing when the app is backgrounded.</summary>
    public sealed class PlayTimeTracker
    {
        private readonly Func<TimeSpan> _clock;
        private TimeSpan? _since;
        private TimeSpan _banked = TimeSpan.Zero;

        public PlayTimeTracker(Func<TimeSpan> clock = null)
        {
            if (clock == null)
            {
                var watch = System.Diagnostics.Stopwatch.StartNew();
                clock = () => watch.Elapsed;
            }
            _clock = clock;
            _since = _clock();
        }

        public void Resume() => _since ??= _clock();

        public void Pause()
        {
            if (_since == null) return;
            _banked += _clock() - _since.Value;
            _since = null;
        }

        /// <summary>Whole seconds accumulated since the last call; the fraction carries over.</summary>
        public int TakeSeconds()
        {
            var now = _clock();
            var total = _banked + (_since == null ? TimeSpan.Zero : now - _since.Value);
            var whole = (int)total.TotalSeconds;
            _banked = total - TimeSpan.FromSeconds(whole);
            if (_since != null) _since = now;
            return whole;
        }
    }
}
