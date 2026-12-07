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
        private bool _adSilenced;
        private float _adSavedScale = 1f;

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
            if (!low || InTournament) { _lowChipsOffered = false; return; }
            if (_lowChipsOffered || adBreakScheduled || State.Round.Phase != RoundPhase.Betting) return;
            if (!RewardedOfferAvailable) return;
            _lowChipsOffered = true;
            LowChipsOffer?.Invoke();
        }

        /// <summary>Plays a video and pays out only if the player watched it through. The same show cannot pay twice.</summary>
        public void WatchAdForChips()
        {
            var now0 = _now();
            if (!AdReward.IsAvailable(State.LastAdRewardAt, State.AdRewardsToday, State.AdRewardsDayKey, now0) || !_svc.Ads.RewardedReady) return;
            EnterFullscreenAd();
            var paid = false;
            _svc.Ads.ShowRewarded(earned =>
            {
                // Close can arrive before the grant. Leaving here lets the table resume; a later true still pays, once.
                LeaveFullscreenAd();
                if (!earned || paid) return;
                paid = true;
                var at = _now();
                var paidCount = AdReward.PaidToday(State.AdRewardsToday, State.AdRewardsDayKey, at) + 1;
                Set(s => Credit(s, AdReward.Chips) with
                {
                    LastAdRewardAt = at,
                    AdRewardsToday = paidCount,
                    AdRewardsDayKey = Points.DayKeyOf(at),
                });
                ScheduleSave();
                ShowToast(Loc.Or("toastAdChips", "+{chips} chips", ("chips", TableCatalog.FormatChips(AdReward.Chips))));
                PlaySfx(GameSfx.Win);
                HapticMedium();
                _svc.Analytics.LogEvent(AnalyticsEvent.AdRewardEarned);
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
        /// Called as a finished hand clears (the Next Hand tap). Nothing is dealt or timed at this point, so the ad interrupts nothing.
        /// The hand counts towards the next ad either way. The 5-hand count resets only once the ad is actually on screen.
        /// </summary>
        private void MaybeShowBreakAd()
        {
            _handsSinceAd++;
            var now = _now();
            var tutorialDone = State.TutorialDismissed || State.TutorialRoundsSeen >= Tutorial.Rounds;
            var due = AdPacing.IsDue(_handsSinceAd, _lastBreakAdAt, now, tutorialDone);
            if (!due)
            {
                RememberHands();
                MaybeOfferLowChips(false);
                return;
            }

            EnterFullscreenAd();
            var opened = false;
            var shown = _svc.Ads.ShowInterstitial(
                () => LeaveFullscreenAd(),
                () =>
                {
                    if (opened) return;
                    opened = true;
                    _handsSinceAd = 0;
                    _lastBreakAdAt = now;
                    RememberHands();
                    _svc.Analytics.LogEvent(AnalyticsEvent.BreakAdShown);
                });
            if (!shown) LeaveFullscreenAd();
            RememberHands();
            MaybeOfferLowChips(shown);
        }

        private void RememberHands()
        {
            UnityEngine.PlayerPrefs.SetInt(HandsSinceAdKey, _handsSinceAd);
            UnityEngine.PlayerPrefs.Save();
        }

        /// <summary>Holds the table and its audio while a full-screen ad covers them. The ad plays in its own activity.</summary>
        private void EnterFullscreenAd()
        {
            _fullscreenAd = true;
            if (_adSilenced) return;
            _adSilenced = true;
            _adSavedScale = UnityEngine.Time.timeScale;
            UnityEngine.Time.timeScale = 0f;
            UnityEngine.AudioListener.pause = true;
        }

        private void LeaveFullscreenAd()
        {
            _fullscreenAd = false;
            if (!_adSilenced) return;
            _adSilenced = false;
            UnityEngine.AudioListener.pause = false;
            if (UnityEngine.Time.timeScale == 0f)
                UnityEngine.Time.timeScale = _adSavedScale > 0f ? _adSavedScale : 1f;
        }

        private void OnDestroy() => LeaveFullscreenAd();
    }
}
