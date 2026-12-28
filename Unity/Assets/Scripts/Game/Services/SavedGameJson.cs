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
                ["club"] = JObject.FromObject(g.Club),
                ["fourColorDeck"] = g.FourColorDeck,
                ["duel"] = new JObject { ["you"] = g.Duel.You, ["maya"] = g.Duel.Maya,
                    ["won"] = g.Duel.Won, ["played"] = g.Duel.Played },
                ["reviews"] = new JArray(g.Reviews.Take(RoundReview.Limit).Select(WriteReview)),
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
                Club = ReadClub(o["club"]),
                FourColorDeck = Bool(o["fourColorDeck"], false),
                Duel = ReadDuel(o["duel"] as JObject),
                Reviews = ReadReviews(o["reviews"] as JArray),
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
                AnalyticsOn = Bool(o["analyticsOn"], false),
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

        private static ClubProgress ReadClub(JToken token)
        {
            if (token is JObject data)
            {
                try
                {
                    var c = data.ToObject<ClubProgress>();
                    // Saves from before a room was added keep their wins; rooms are only ever added at the end.
                    if (c.RoomWins != null && c.RoomWins.Length < TableCatalog.Tables.Length)
                        c = c with { RoomWins = c.RoomWins.Concat(new int[TableCatalog.Tables.Length - c.RoomWins.Length]).ToArray() };
                    bool Valid(string value, string allowed, int limit) =>
                        value != null && value.Length <= limit && value.All(ch => allowed.Contains(ch));
                    if (c.RoomWins?.Length == TableCatalog.Tables.Length && c.RoomWins.All(n => n >= 0) &&
                        c.Bank >= 0 && c.Xp >= 0 && c.BonusMask >= 0 && c.BonusMask < (1 << BonusRound.Count) &&
                        c.BonusKindId >= (c.BonusValue > 0 ? 0 : -1) && c.BonusKindId < BonusRound.Count &&
                        c.Story >= 0 && c.Story <= 32 && c.Talk >= 0 && c.Talk <= 2 &&
                        c.Felt >= 0 && c.Felt <= 3 && c.Back >= 0 && c.Back <= 14 && c.Stamps?.Length == 4 &&
                        Valid(c.Daily, "WLT", ClubGames.DailyCount) && Valid(c.Cup, "WLT", ClubGames.CupCount) &&
                        Valid(c.DailyMoves, "HSDP", 44) && Valid(c.CupMoves, "HSDP", 44)) return c;
                }
                catch (Exception) { /* Keep the rest of a legacy or damaged save intact. */ }
            }
            return new ClubProgress();
        }

        private static DuelScore ReadDuel(JObject o)
        {
            if (o == null) return new DuelScore();
            var d = new DuelScore(Int(o["you"], 0), Int(o["maya"], 0), Int(o["won"], 0), Int(o["played"], 0));
            if (d.You < 0 || d.Maya < 0 || d.You > DuelScore.Target || d.Maya > DuelScore.Target ||
                (d.You == DuelScore.Target && d.Maya == DuelScore.Target) || d.Won < 0 || d.Played < d.Won)
                return new DuelScore();
            return d;
        }

        private static JObject WriteReview(RoundReview r) => new JObject
        {
            ["table"] = r.Table, ["number"] = r.Number, ["insurance"] = r.Insurance,
            ["side"] = (int)r.Side, ["sideReturn"] = r.SideReturn, ["sweep"] = r.Sweep, ["net"] = r.Net,
            ["dealer"] = new JArray(r.Dealer.Select(c => c.ToString())),
            ["hands"] = new JArray(r.Hands.Select((h, i) => new JObject
            {
                ["cards"] = new JArray(h.Cards.Select(c => c.ToString())),
                ["bet"] = h.Bet, ["status"] = h.Status.ToString(),
                ["doubled"] = h.Doubled, ["result"] = r.Results[i].ToString(),
            })),
        };

        private static IReadOnlyList<PlayingCard> ReadCards(JToken token)
        {
            if (!(token is JArray a) || a.Count < 2 || a.Count > 22) return null;
            var cards = new List<PlayingCard>();
            foreach (var value in a)
            {
                var code = Str(value, "");
                if (code.Length < 2 || code.Length > 3) return null;
                var card = new PlayingCard(code.Substring(0, code.Length - 1), code.Substring(code.Length - 1));
                if (!BlackjackRules.Suits.Contains(card.Suit) || !BlackjackRules.Ranks.Contains(card.Rank)) return null;
                cards.Add(card);
            }
            return cards;
        }

        private static IReadOnlyList<RoundReview> ReadReviews(JArray array)
        {
            var reviews = new List<RoundReview>();
            if (array == null) return reviews;
            foreach (var o in array.OfType<JObject>().Take(RoundReview.Limit))
            {
                var table = Str(o["table"], "");
                var dealer = ReadCards(o["dealer"]);
                if (dealer == null || TableCatalog.ByKey(table) == null ||
                    !(o["hands"] is JArray rows) || rows.Count < 1 || rows.Count > 2) continue;
                var hands = new List<Hand>();
                var results = new List<RoundResult>();
                foreach (var row in rows.OfType<JObject>())
                {
                    var cards = ReadCards(row["cards"]);
                    var bet = Int(row["bet"], 0);
                    if (cards == null || bet <= 0 || bet > 2 * TableCatalog.ByKey(table).Max ||
                        !Enum.TryParse(Str(row["status"], ""), out HandStatus status) ||
                        !Enum.TryParse(Str(row["result"], ""), out RoundResult result)) break;
                    hands.Add(new Hand(cards, bet, status, Bool(row["doubled"], false)));
                    results.Add(result);
                }
                var insurance = Int(o["insurance"], 0);
                if (hands.Count != rows.Count || insurance < 0 || insurance > TableCatalog.ByKey(table).Max / 2) continue;
                reviews.Add(new RoundReview(table, Int(o["number"], 0), dealer, hands, results,
                    insurance, Int(o["sweep"], 0), Int(o["net"], 0)) { Side = (SideGame)Int(o["side"], 0), SideReturn = Int(o["sideReturn"], 0) });
            }
            return reviews;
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
