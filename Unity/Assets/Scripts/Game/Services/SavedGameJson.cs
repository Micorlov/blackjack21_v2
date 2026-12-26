using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using Newtonsoft.Json.Linq;

namespace Blackjack.Game.Services
{
    /// <summary>
    /// The save blob as JSON, with the same keys as the Flutter app's <c>gameStateV1</c>. Reading is tolerant:
    /// a missing or wrongly-typed field falls back to its default rather than discarding the save.
    /// </summary>
    public static class SavedGameJson
    {
        public static string ToJson(SavedGame g)
        {
            var o = new JObject
            {
                ["v"] = SavedGame.SchemaVersion,
                ["chips"] = g.Chips,
                ["stats"] = new JObject
                {
                    ["handsPlayed"] = g.Stats.HandsPlayed,
                    ["wins"] = g.Stats.Wins,
                    ["losses"] = g.Stats.Losses,
                    ["pushes"] = g.Stats.Pushes,
                    ["blackjacks"] = g.Stats.Blackjacks,
                    ["currentStreak"] = g.Stats.CurrentStreak,
                    ["bestStreak"] = g.Stats.BestStreak,
                },
                ["history"] = new JArray(g.TrimmedHistory.Select(r => (object)r.ToString().ToLowerInvariant())),
                ["hourlyPoints"] = g.HourlyPoints,
                ["dailyPoints"] = g.DailyPoints,
                ["hourKey"] = g.HourKey,
                ["dayKey"] = g.DayKey,
                ["soundOn"] = g.SoundOn,
                ["voiceOn"] = g.VoiceOn,
                ["languageOverride"] = g.LanguageOverride,
                ["hapticsOn"] = g.HapticsOn,
                ["turnTimerOn"] = g.TurnTimerOn,
                ["notifSocial"] = g.NotifSocial,
                ["notifLeaderboard"] = g.NotifLeaderboard,
                ["notifDaily"] = g.NotifDaily,
                ["tutorialRoundsSeen"] = g.TutorialRoundsSeen,
                ["tutorialDismissed"] = g.TutorialDismissed,
                ["onboardingDone"] = g.OnboardingDone,
                ["avatarColor"] = g.AvatarColor,
                ["rewardedReferralIds"] = new JArray(g.RewardedReferralIds.Cast<object>()),
                ["playDayStreak"] = g.PlayDayStreak,
                ["lastPlayDayKey"] = g.LastPlayDayKey,
                ["lastRebuyAtMs"] = g.LastRebuyAtMs,
                ["lastAdRewardAtMs"] = g.LastAdRewardAtMs,
                ["adRewardsToday"] = g.AdRewardsToday,
                ["adRewardsDayKey"] = g.AdRewardsDayKey,
                ["comebackOn"] = g.ComebackOn,
                ["analyticsOn"] = g.AnalyticsOn,
                ["analyticsChoiceMade"] = g.AnalyticsChoiceMade,
                ["reviewPromptShown"] = g.ReviewPromptShown,
                ["reviewLastAttemptAtMs"] = g.ReviewLastAttemptAtMs,
                ["reviewRequestCount"] = g.ReviewRequestCount,
                ["reviewLastRequestSucceeded"] = g.ReviewLastRequestSucceeded,
                ["tutorialCompletionLogged"] = g.TutorialCompletionLogged,
                ["firstSeenAtMs"] = g.FirstSeenAtMs,
                ["eveningGiftKey"] = g.EveningGiftKey,
                ["notifPermissionAsked"] = g.NotifPermissionAsked,
            };
            if (g.Meta != null) o["meta"] = MetaToJson(g.Meta);
            return o.ToString(Newtonsoft.Json.Formatting.None);
        }

        /// <summary>Null when the blob is unreadable or from another schema version.</summary>
        public static SavedGame FromJson(string json)
        {
            JObject o;
            try { o = JObject.Parse(json); }
            catch (Exception) { return null; }
            if (Int(o["v"], -1) != SavedGame.SchemaVersion) return null;

            var stats = o["stats"] as JObject ?? new JObject();
            var handsPlayed = Int(stats["handsPlayed"], 0);
            var defaults = new SavedGame();
            // A blob written before the tutorial existed has no progress to restore; hands played stands in for lessons seen.
            var tutorialSeen = Int(o["tutorialRoundsSeen"], Math.Min(handsPlayed, Tutorial.Rounds));

            return new SavedGame
            {
                Chips = Int(o["chips"], defaults.Chips),
                Stats = new StatsSummary(
                    handsPlayed, Int(stats["wins"], 0), Int(stats["losses"], 0), Int(stats["pushes"], 0),
                    Int(stats["blackjacks"], 0), Int(stats["currentStreak"], 0), Int(stats["bestStreak"], 0)),
                History = History(o["history"]),
                HourlyPoints = Int(o["hourlyPoints"], 0),
                DailyPoints = Int(o["dailyPoints"], 0),
                HourKey = Str(o["hourKey"], ""),
                DayKey = Str(o["dayKey"], ""),
                SoundOn = Bool(o["soundOn"], defaults.SoundOn),
                VoiceOn = Bool(o["voiceOn"], defaults.VoiceOn),
                LanguageOverride = o["languageOverride"]?.Type == JTokenType.String ? (string)o["languageOverride"] : null,
                HapticsOn = Bool(o["hapticsOn"], defaults.HapticsOn),
                TurnTimerOn = Bool(o["turnTimerOn"], defaults.TurnTimerOn),
                NotifSocial = Bool(o["notifSocial"], defaults.NotifSocial),
                NotifLeaderboard = Bool(o["notifLeaderboard"], defaults.NotifLeaderboard),
                NotifDaily = Bool(o["notifDaily"], defaults.NotifDaily),
                TutorialRoundsSeen = tutorialSeen,
                TutorialDismissed = Bool(o["tutorialDismissed"], false),
                // A blob from before this key existed belongs to someone who already got past the gate.
                OnboardingDone = Bool(o["onboardingDone"], true),
                AvatarColor = Int(o["avatarColor"], 0),
                RewardedReferralIds = Strings(o["rewardedReferralIds"]),
                PlayDayStreak = Int(o["playDayStreak"], 0),
                LastPlayDayKey = Str(o["lastPlayDayKey"], ""),
                LastRebuyAtMs = Long(o["lastRebuyAtMs"], 0),
                LastAdRewardAtMs = Long(o["lastAdRewardAtMs"], 0),
                AdRewardsToday = Int(o["adRewardsToday"], 0),
                AdRewardsDayKey = Str(o["adRewardsDayKey"], ""),
                // Saves from before the switch existed (and new installs) keep the boost on, as it always was.
                ComebackOn = Bool(o["comebackOn"], defaults.ComebackOn),
                AnalyticsOn = Bool(o["analyticsOn"], true),
                AnalyticsChoiceMade = Bool(o["analyticsChoiceMade"], false),
                ReviewPromptShown = Bool(o["reviewPromptShown"], false),
                ReviewLastAttemptAtMs = Long(o["reviewLastAttemptAtMs"], 0),
                ReviewRequestCount = Int(o["reviewRequestCount"], 0),
                ReviewLastRequestSucceeded = Bool(o["reviewLastRequestSucceeded"], false),
                TutorialCompletionLogged = Bool(o["tutorialCompletionLogged"], tutorialSeen >= Tutorial.Rounds),
                FirstSeenAtMs = Long(o["firstSeenAtMs"], 0),
                EveningGiftKey = Str(o["eveningGiftKey"], ""),
                NotifPermissionAsked = Bool(o["notifPermissionAsked"], false),
                Meta = o["meta"] is JObject meta ? MetaFromJson(meta) : null,
            };
        }

        private static JObject MetaToJson(MetaProgress m)
        {
            var o = new JObject
            {
                ["xp"] = m.Xp,
                ["levelPaid"] = m.LevelPaid,
                ["missionDay"] = m.MissionDay,
                ["missionProgress"] = new JArray(m.MissionProgress.Cast<object>()),
                ["missionClaimed"] = new JArray(m.MissionClaimed.Cast<object>()),
                ["missionsDone"] = m.MissionsDone,
                ["pots"] = m.Pots,
                ["sideBetWins"] = m.SideBetWins,
                ["tournamentsPlayed"] = m.TournamentsPlayed,
                ["tournamentsWon"] = m.TournamentsWon,
                ["achievements"] = new JArray(m.Achievements.Cast<object>()),
                ["seasonIndex"] = m.SeasonIndex,
                ["seasonPoints"] = m.SeasonPoints,
                ["seasonTierPaid"] = m.SeasonTierPaid,
                ["cardBack"] = m.CardBack,
                ["ownedBacks"] = new JArray(m.OwnedBacks.Cast<object>()),
                ["sideBetsOn"] = m.SideBetsOn,
                ["tournamentDay"] = m.TournamentDay,
                ["tournamentsToday"] = m.TournamentsToday,
                ["eventsToday"] = new JArray(m.EventsToday.Cast<object>()),
                ["weekKey"] = m.WeekKey,
                ["weekHands"] = m.WeekHands,
                ["weekPaid"] = m.WeekPaid,
            };
            if (m.Tournament != null)
                o["tournament"] = new JObject
                {
                    ["handsLeft"] = m.Tournament.HandsLeft,
                    ["bankrollAside"] = m.Tournament.BankrollAside,
                    ["botStacks"] = new JArray(m.Tournament.BotStacks.Cast<object>()),
                    ["event"] = m.Tournament.EventKey,
                    ["wins"] = m.Tournament.Wins,
                };
            return o;
        }

        private static MetaProgress MetaFromJson(JObject o)
        {
            var d = new MetaProgress();
            var progress = Ints(o["missionProgress"]);
            var claimed = o["missionClaimed"] is JArray c ? c.Select(e => e.Type == JTokenType.Boolean && (bool)e).ToList() : new List<bool>();
            TournamentRun run = null;
            if (o["tournament"] is JObject t)
                run = new TournamentRun(Int(t["handsLeft"], 0), Int(t["bankrollAside"], 0), Ints(t["botStacks"]),
                    Str(t["event"], Tournament.Table.Key), Int(t["wins"], 0));
            return new MetaProgress
            {
                Xp = Int(o["xp"], 0),
                LevelPaid = Int(o["levelPaid"], 1),
                // A list of the wrong length (a hand-edited or future blob) restarts the day rather than misaligning missions.
                MissionDay = progress.Count == Missions.PerDay && claimed.Count == Missions.PerDay ? Str(o["missionDay"], "") : "",
                MissionProgress = progress.Count == Missions.PerDay ? progress : d.MissionProgress,
                MissionClaimed = claimed.Count == Missions.PerDay ? claimed : d.MissionClaimed,
                MissionsDone = Int(o["missionsDone"], 0),
                Pots = Int(o["pots"], 0),
                SideBetWins = Int(o["sideBetWins"], 0),
                TournamentsPlayed = Int(o["tournamentsPlayed"], 0),
                TournamentsWon = Int(o["tournamentsWon"], 0),
                Achievements = Strings(o["achievements"]),
                SeasonIndex = Int(o["seasonIndex"], -1),
                SeasonPoints = Int(o["seasonPoints"], 0),
                SeasonTierPaid = Int(o["seasonTierPaid"], 0),
                CardBack = Str(o["cardBack"], d.CardBack),
                OwnedBacks = Strings(o["ownedBacks"]),
                SideBetsOn = Bool(o["sideBetsOn"], false),
                TournamentDay = Str(o["tournamentDay"], ""),
                TournamentsToday = Int(o["tournamentsToday"], 0),
                EventsToday = Strings(o["eventsToday"]),
                Tournament = run,
                WeekKey = Str(o["weekKey"], ""),
                WeekHands = Int(o["weekHands"], 0),
                WeekPaid = Bool(o["weekPaid"], false),
            };
        }

        private static IReadOnlyList<int> Ints(JToken t) =>
            t is JArray a ? a.Where(e => e.Type == JTokenType.Integer).Select(e => (int)(long)e).ToList() : new List<int>();

        private static int Int(JToken t, int fallback) =>
            t != null && (t.Type == JTokenType.Integer) ? (int)(long)t : fallback;

        private static long Long(JToken t, long fallback) =>
            t != null && t.Type == JTokenType.Integer ? (long)t : fallback;

        private static bool Bool(JToken t, bool fallback) =>
            t != null && t.Type == JTokenType.Boolean ? (bool)t : fallback;

        private static string Str(JToken t, string fallback) =>
            t != null && t.Type == JTokenType.String ? (string)t : fallback;

        private static IReadOnlyList<string> Strings(JToken t) =>
            t is JArray a ? a.Where(e => e.Type == JTokenType.String).Select(e => (string)e).ToList() : new List<string>();

        private static IReadOnlyList<RoundResult> History(JToken t)
        {
            if (!(t is JArray a)) return new List<RoundResult>();
            var list = new List<RoundResult>();
            foreach (var e in a)
            {
                if (e.Type != JTokenType.String) continue;
                switch ((string)e)
                {
                    case "win": list.Add(RoundResult.Win); break;
                    case "loss": list.Add(RoundResult.Loss); break;
                    case "push": list.Add(RoundResult.Push); break;
                }
            }
            return list;
        }
    }
}
