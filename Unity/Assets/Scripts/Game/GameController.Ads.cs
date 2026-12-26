using System;
using System.Collections.Generic;
using Blackjack.Core;
using Blackjack.Game.Services;

namespace Blackjack.Game
{
    /// <summary>The video a player chooses to watch for chips. With the banner it is the only ad: nothing full-screen opens on its own.</summary>
    public sealed partial class GameController
    {
        /// <summary>True when a rewarded video can be offered right now: cooled down, under the daily cap, and one is loaded.</summary>
        public bool RewardedOfferAvailable =>
            AdReward.IsAvailable(State.LastAdRewardAt, State.AdRewardsToday, State.AdRewardsDayKey, _now()) && _svc.Ads.RewardedReady;

        /// <summary>Raised, between hands, when the stack is low and a video could top it up. The UI shows a sheet the player can dismiss.</summary>
        public event Action LowChipsOffer;

        private bool _lowChipsOffered;

        /// <summary>
        /// Offers, once per dip, a rewarded video when the stack is under <see cref="AdReward.LowChipsBets"/> minimum bets. Never during
        /// a hand, never twice until the stack has recovered. Only an offer: nothing plays unless tapped.
        /// </summary>
        private void MaybeOfferLowChips()
        {
            var stake = State.Round.Stake;
            var minBet = stake?.Min ?? TableCatalog.ChipDenoms[0];
            var low = State.Round.Chips < minBet * AdReward.LowChipsBets;
            if (!low || InTournament || TableCatalog.IsHighLimit(stake)) { _lowChipsOffered = false; return; }
            if (_lowChipsOffered || State.Round.Phase != RoundPhase.Betting) return;
            if (!RewardedOfferAvailable) return;
            _lowChipsOffered = true;
            LowChipsOffer?.Invoke();
        }

        /// <summary>Plays a video and pays out only if the player watched it through.</summary>
        public void WatchAdForChips()
        {
            var now0 = _now();
            if (!AdReward.IsAvailable(State.LastAdRewardAt, State.AdRewardsToday, State.AdRewardsDayKey, now0) || !_svc.Ads.RewardedReady) return;
            _fullscreenAd = true;
            _svc.Ads.ShowRewarded(earned =>
            {
                _fullscreenAd = false;
                if (!earned) return;
                var at = _now();
                var paid = AdReward.PaidToday(State.AdRewardsToday, State.AdRewardsDayKey, at) + 1;
                Set(s => Credit(s, AdReward.Chips) with
                {
                    LastAdRewardAt = at,
                    AdRewardsToday = paid,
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
    }
}
