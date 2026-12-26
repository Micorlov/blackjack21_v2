using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game.Services;

namespace Blackjack.Game
{
    public sealed partial class GameController
    {
        // Do not transfer consent, notification choices, user identifiers or referral records.
        public string ClubBackup()
        {
            var r = Round;
            return SavedGameJson.ToJson(new SavedGame
            {
                Chips = r.Chips, Stats = r.Stats, History = r.History, Duel = r.Duel, Reviews = r.Reviews,
                Club = Club with { Claimed = Array.Empty<string>() }, FourColorDeck = State.FourColorDeck,
                PlayDayStreak = State.PlayDayStreak, LastPlayDayKey = State.LastPlayDayKey
            });
        }

        public bool RestoreClub(SavedGame saved, string uid)
        {
            if (saved == null || saved.Chips < 0 || saved.Stats.HandsPlayed < 0 || State.Screen != AppScreen.Lobby ||
                !State.SocialReady || !State.SignedIn || string.IsNullOrEmpty(uid) || uid != State.HeroUid) return false;
            Set(s => s with
            {
                Round = s.Round with { Chips = saved.Chips, Stats = saved.Stats, History = saved.History,
                    Duel = saved.Duel, Reviews = saved.Reviews, Session = new SessionSummary() },
                Club = saved.Club.Today(ClubDay) with { Claimed = s.Club.Claimed, ClaimDay = s.Club.ClaimDay },
                FourColorDeck = saved.FourColorDeck, PlayDayStreak = saved.PlayDayStreak, LastPlayDayKey = saved.LastPlayDayKey
            });
            ScheduleSave();
            FlushSave();
            ReportScore();
            return true;
        }

        public void PublishClub(Dictionary<string,object> fields, Action<bool> done)
        {
            var code = State.GroupCode;
            if (!State.SocialReady || code == null || !(_svc.Social is IClubNetwork network))
            {
                ShowToast("Connect and join a friends group first.");
                done(false);
                return;
            }
            network.Publish(code, fields, ok =>
            {
                if (!ok) ShowToast("Could not sync. Check your connection and try again.");
                done(ok && State.SocialReady && State.GroupCode == code);
            });
        }

        public void ShareProfile(Action refresh)
        {
            var c = Club;
            int week = c.Day/7;
            if (c.Cup.Length == ClubGames.CupCount)
            {
                if (c.SharedWeek != week) c = c with { PastWeek = c.SharedWeek, PastScore = c.SharedScore };
                c = c with { SharedWeek = week, SharedScore = ClubGames.Score(c.Cup) };
            }
            PublishClub(new Dictionary<string,object>
            {
                ["level"] = c.Level, ["badges"] = c.Medals | (c.MayaMedals > 0 ? 256 : 0), ["bestWeek"] = c.BestWeek,
                ["cupWeek"] = c.SharedWeek, ["cupScore"] = c.SharedScore,
                ["previousWeek"] = c.PastWeek, ["previousScore"] = c.PastScore
            }, ok =>
            {
                if (ok)
                {
                    ChangeClub(p => p with { SharedWeek = c.SharedWeek, SharedScore = c.SharedScore,
                        PastWeek = c.PastWeek, PastScore = c.PastScore });
                    ShowToast("Shared with your group");
                }
                refresh();
            });
        }

        public void SendDailyGift(Action refresh)
        {
            int day = ClubDay;
            if (Club.SentDay == day) return;
            PublishClub(new Dictionary<string,object> { ["gift"] = day.ToString() }, ok =>
            {
                if (ok) ChangeClub(p => p with { SentDay = day });
                refresh();
            });
        }

        public bool CanCollect(Friend friend) => State.SocialReady && State.FriendsAreLive &&
            State.Friends.Any(f => f.Id == friend.Id && f.Gift == ClubDay.ToString()) &&
            (Club.ClaimDay != ClubDay || !(Club.Claimed ?? Array.Empty<string>()).Contains(friend.Id));

        public void TakeGift(Friend friend)
        {
            if (!CanCollect(friend)) return;
            ChangeClub(c => c with { Bank = c.Bank + 50, ClaimDay = c.Day,
                Claimed = (c.ClaimDay == c.Day ? c.Claimed ?? Array.Empty<string>() : Array.Empty<string>()).Append(friend.Id).ToArray() });
        }
    }
}
