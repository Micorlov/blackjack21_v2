using System;
using System.Collections.Generic;
using Blackjack.Core;
using Blackjack.Game.Services;

namespace Blackjack.Game
{
    /// <summary>The two ads in the game: a video the player chooses to watch for chips, and a paced break between hands.</summary>
    public sealed partial class GameController
    {
        // Persisted so a short session doesn't restart the 5-hand count (the 4-minute gap stays per session).
        private const string HandsSinceAdKey = "bj_hands_since_ad";
        private int _handsSinceAd;
        private DateTime? _lastBreakAdAt;

        // Boot counts cold launches. Returning from the background or a video is still the same launch.
        internal bool InterstitialsAllowed => _sessions >= 2;

        /// <summary>True when a rewarded video can be offered right now: cooled down, under the daily cap, and one is loaded.</summary>
        public bool RewardedOfferAvailable =>
            AdReward.IsAvailable(State.LastAdRewardAt, State.AdRewardsToday, State.AdRewardsDayKey, _now()) && _svc.Ads.RewardedReady;

        /// <summary>Raised, between hands, when the stack is low and a video could top it up. The UI shows a sheet the player can dismiss.</summary>
        public event Action LowChipsOffer;

        private bool _lowChipsOffered;

        /// <summary>
        /// Offers, once per dip, a rewarded video when the stack is under <see cref="AdReward.LowChipsBets"/> minimum bets. Never during
        /// a hand, never alongside a between-hands ad, never twice until the stack has recovered. Only an offer: nothing plays unless tapped.
        /// </summary>
        private void MaybeOfferLowChips(bool adBreakScheduled)
        {
            var stake = State.Round.Stake;
            var minBet = stake?.Min ?? TableCatalog.ChipDenoms[0];
            var low = State.Round.Chips < minBet * AdReward.LowChipsBets;
            if (!low) { _lowChipsOffered = false; return; }
            if (_lowChipsOffered || adBreakScheduled || State.Round.Phase != RoundPhase.Betting) return;
            if (!RewardedOfferAvailable) return;
            _lowChipsOffered = true;
            LowChipsOffer?.Invoke();
        }

        public bool NeedsTableRebuy => State.Screen == AppScreen.Table && State.Round.Phase == RoundPhase.Betting
            && State.Round.Stake != null && State.Round.Chips < State.Round.Stake.Min;

        public void WatchAdForChips() => WatchRewardedVideo(rebuy: false);

        // A table rebuy fills the stack to the usual rebuy amount. Only the video quota is spent.
        public void WatchAdForRebuy()
        {
            if (NeedsTableRebuy) WatchRewardedVideo(rebuy: true);
        }

        private void WatchRewardedVideo(bool rebuy)
        {
            if (_fullscreenAd) return;
            if (!RewardedOfferAvailable) { ShowToast(Loc.T("routeWatchAdNone")); return; }
            var completed = false;
            _fullscreenAd = true;
            _svc.Ads.ShowRewarded(earned =>
            {
                if (completed) return;
                completed = true;
                _fullscreenAd = false;
                if (!earned) { ShowToast(Loc.T("rewardNotEarned")); return; }
                var at = _now();
                var paid = AdReward.PaidToday(State.AdRewardsToday, State.AdRewardsDayKey, at) + 1;
                var grant = rebuy ? Math.Max(0, Core.Rebuy.Chips - State.Round.Chips) : AdReward.Chips;
                Set(s => s with
                {
                    Round = s.Round with { Chips = s.Round.Chips + grant },
                    LastAdRewardAt = at,
                    AdRewardsToday = paid,
                    AdRewardsDayKey = Points.DayKeyOf(at),
                });
                ScheduleSave();
                FlushSave();
                ShowToast(Loc.Or("toastAdChips", "+{chips} chips", ("chips", TableCatalog.FormatChips(grant))));
                PlaySfx(GameSfx.Win);
                HapticMedium();
                _svc.Analytics.LogEvent(AnalyticsEvent.AdRewardEarned, new Dictionary<string, object>
                {
                    ["placement"] = rebuy ? "table_rebuy" : "chip_bonus", ["chips"] = grant,
                });
            });
        }

        /// <summary>Counts every paid impression, banner included, with its value, so GA4 sees what AdMob served.</summary>
        private void OnAdPaid(string format, long valueMicros, string currency, string precision) =>
            _svc.Analytics.LogEvent(AnalyticsEvent.AdPaid, new Dictionary<string, object>
            {
                ["ad_platform"] = "AdMob",
                ["ad_format"] = format,
                ["value"] = valueMicros / 1_000_000.0,
                ["currency"] = currency,
                ["precision"] = precision,
            });

        /// <summary>
        /// Called as a finished hand clears (the Next Hand tap). Nothing is dealt or timed at this point, so the ad interrupts nothing, and
        /// a hand counts towards the next one whether or not an ad is ready. The ad opens at once, as in 1.8.5.
        /// </summary>
        private void MaybeShowBreakAd()
        {
            _handsSinceAd++;
            var now = _now();
            var tutorialDone = State.TutorialDismissed || State.TutorialRoundsSeen >= Tutorial.Rounds;
            _fullscreenAd = InterstitialsAllowed && AdPacing.IsDue(_handsSinceAd, _lastBreakAdAt, now, tutorialDone);
            var shown = _fullscreenAd && _svc.Ads.ShowInterstitial(() => _fullscreenAd = false);
            if (!shown) _fullscreenAd = false;
            if (shown)
            {
                _handsSinceAd = 0;
                _lastBreakAdAt = now;
                _svc.Analytics.LogEvent(AnalyticsEvent.BreakAdShown);
            }
            UnityEngine.PlayerPrefs.SetInt(HandsSinceAdKey, _handsSinceAd);
            UnityEngine.PlayerPrefs.Save();
            MaybeOfferLowChips(shown);
        }
    }
}
