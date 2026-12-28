using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game.Services;

namespace Blackjack.Game
{
    // Usage reports read off state changes in one place, so a new switch or tab needs one line here. Nothing here may carry
    // a name, a uid, a group code or typed text. The analytics service drops everything while the player has reports off.
    public sealed partial class GameController
    {
        private bool _booted; // restoring the save must not look like the player changing every setting
        private readonly Dictionary<string, string> _sentTraits = new Dictionary<string, string>();
        private double _tableSince, _dealtAt;
        private int _tableHands, _tableNet;
        private string _tableStake;

        private void Report(string name, params (string key, object value)[] parameters) =>
            _svc.Analytics.LogEvent(name, parameters.ToDictionary(p => p.key, p => p.value));

        /// <summary>The page's name in reports: the screen, plus its tab when that is not the one it opens on.</summary>
        private static string ScreenName(AppState s) => s.Screen.ToString().ToLowerInvariant() + s.Screen switch
        {
            AppScreen.Lobby when s.LobbyTab == LobbyTab.Events => "_events",
            AppScreen.Rewards when s.RewardsTab != RewardsTab.Missions => "_" + s.RewardsTab.ToString().ToLowerInvariant(),
            AppScreen.Stats when s.StatsTab == StatsTab.AllTime => "_all_time",
            _ => "",
        };

        private void LogScreen() => _svc?.Analytics?.LogScreen(ScreenName(State));

        /// <summary>A page, dialog or sheet opened over the screen; null when the last one closed.</summary>
        public void OnOverlay(string name)
        {
            _overlayOpen = name != null;
            if (name == null) LogScreen();
            else _svc?.Analytics?.LogScreen(name);
        }

        private static (string name, object value)[] SettingsOf(AppState s) => new (string, object)[]
        {
            ("sound", s.SoundOn), ("voice", s.VoiceOn), ("haptics", s.HapticsOn), ("four_color", s.FourColorDeck),
            ("turn_timer", s.TurnTimerOn), ("comeback", s.Round.ComebackOn), ("language", s.LanguageOverride ?? "device"),
            ("notif_social", s.NotifSocial), ("notif_leaderboard", s.NotifLeaderboard), ("notif_daily", s.NotifDaily),
            ("side_bets", s.Meta.SideBetsOn), ("hints", s.Club.Coach), ("pace", s.Club.Speed), ("felt", s.Club.Felt),
            ("club_back", s.Club.Back), ("simple_faces", s.Club.SimpleFaces), ("reduced_motion", s.Club.ReducedMotion),
            ("maya_talk", s.Club.Talk),
        };

        private void ReportChanges(AppState before)
        {
            if (ScreenName(State) != ScreenName(before)) LogScreen();
            if (!_booted) return;
            if (State.Screen == AppScreen.Table && before.Screen != AppScreen.Table)
            {
                _tableSince = Clock();
                _tableHands = _tableNet = 0;
                _tableStake = State.Round.Stake?.Key;
            }
            else if (before.Screen == AppScreen.Table && State.Screen != AppScreen.Table)
                Report(AnalyticsEvent.TableLeft, ("stake", _tableStake ?? "none"), ("hands", _tableHands), ("net", _tableNet),
                    ("seconds", (int)(Clock() - _tableSince)), ("chips", State.Round.Chips));

            var (was, now) = (SettingsOf(before), SettingsOf(State));
            for (var i = 0; i < now.Length; i++)
                if (!Equals(was[i].value, now[i].value))
                    Report(AnalyticsEvent.SettingChanged, ("setting", now[i].name), ("value", now[i].value.ToString().ToLowerInvariant()));
            ReportTraits();
        }

        /// <summary>What kind of player this is, attached by Firebase to every event. Sent only when it changes.</summary>
        private void ReportTraits()
        {
            var s = State;
            var hands = s.Round.Stats.HandsPlayed;
            Trait("player_level", Level.ToString());
            Trait("club_level", s.Club.Level.ToString());
            Trait("hands_played", hands == 0 ? "0" : hands < 10 ? "1-9" : hands < 50 ? "10-49" : hands < 200 ? "50-199" : "200+");
            Trait("signed_in", s.SignedIn ? "yes" : "no");
            Trait("friends_group", string.IsNullOrEmpty(s.GroupCode) ? "no" : "yes");
            Trait("game_language", Loc.Code);
            Trait("sound", !s.SoundOn ? "off" : s.VoiceOn ? "voice" : "effects");
            Trait("cpu_bits", Environment.Is64BitProcess ? "64" : "32");
        }

        private void Trait(string name, string value)
        {
            if (_sentTraits.TryGetValue(name, out var sent) && sent == value) return;
            _sentTraits[name] = value;
            _svc.Analytics.SetUserProperty(name, value);
        }

        private void ReportMove(RoundState before, string move)
        {
            var hand = before.ActiveHand.Cards;
            var best = AdviceFor(before)?.ToString().ToLowerInvariant();
            Report(AnalyticsEvent.PlayerMove, ("move", move), ("total", BlackjackRules.HandValue(hand)), ("soft", BlackjackRules.IsSoft(hand)),
                ("dealer_card", before.DealerHand.Count > 0 ? before.DealerHand[0].Rank : ""), ("best_move", best ?? ""), ("matched", best == move));
        }

        private void ReportHand(RoundState prev, RoundState next, bool heroTakesPot)
        {
            _tableHands++;
            _tableNet += next.RoundNet;
            Report(AnalyticsEvent.HandPlayed,
                ("result", next.MessageType.ToString().ToLowerInvariant()), ("stake", next.Stake?.Key ?? "none"), ("net", next.RoundNet),
                ("swept", heroTakesPot), ("blackjack", next.Stats.Blackjacks > prev.Stats.Blackjacks),
                ("bet", next.RoundStake), ("total", BlackjackRules.HandValue(next.Hands[0].Cards)), ("dealer_total", BlackjackRules.HandValue(next.DealerHand)),
                ("split", next.Hands.Count > 1), ("doubled", next.Hands.Any(h => h.Doubled)),
                ("surrendered", next.Hands.Any(h => h.Status == HandStatus.Surrendered)), ("busted", next.Hands.Any(h => h.Status == HandStatus.Busted)),
                ("insured", next.InsuranceBet > 0), ("side_bets", State.Meta.SideBetsOn), ("side_game", next.Side.ToString().ToLowerInvariant()),
                ("opponents", next.NpcSeats.Count), ("hand_number", next.Stats.HandsPlayed), ("chips", next.Chips),
                ("seconds", (int)(Clock() - _dealtAt)));
        }
    }
}
