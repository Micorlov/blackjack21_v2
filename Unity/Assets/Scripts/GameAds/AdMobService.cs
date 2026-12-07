using System;
using System.Globalization;
using System.Threading;
using Blackjack.Core;
using Blackjack.Game.Services;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

namespace Blackjack.Game.Ads
{
    /// <summary>
    /// Google AdMob behind <see cref="IAds"/>: consent first, then one rewarded video and one interstitial kept
    /// loaded. A failed load is retried the next time the game asks, so ads can never hold the game up.
    /// </summary>
    public sealed class AdMobService : IAds
    {
        private static readonly TimeSpan BannerRetry = TimeSpan.FromSeconds(30);

        private RewardedAd _rewarded;
        private BannerView _banner;
        private float _bannerHeight;
        private bool _bannerFailed;
        private DateTime _bannerRetryAt;
        private InterstitialAd _interstitial;
        private bool _loadingRewarded;
        private bool _loadingInterstitial;
        private bool _started;
        private bool _consentChecked;
        private DateTime _rewardedBadSince;
        private DateTime _interstitialBadSince;

        // UMP callbacks are not covered by RaiseAdEventsOnUnityMainThread. Flags are set there; Drain runs on the Unity thread.
        private int _mainThread;
        private MainPump _pump;
        private bool _updateInFlight;
        private bool _updateFailed;
        private int _updateAttempts;
        private DateTime _updateStarted;
        private DateTime _retryAt;
        private bool _publishRequested;
        private bool _startRequested;
        private DateTime _deferUntil;
        private DateTime _tcfRereadUntil;
        private DateTime _nextPublish;
        private bool _publishedSet;
        private ConsentSignals? _published;

        // Close and the earned-reward callback arrive in either order. The ad stays until the grant or the grace after close.
        private RewardedAd _hold;
        private bool _earned;
        private bool _closed;
        private bool _reportedEarn;
        private bool _reportedClose;
        private DateTime _closedAt;
        private Action<bool> _rewardDone;

        public event Action ConsentChanged;
        public event Action<string, long, string, string> AdPaid;

        private void Paid(string format, AdValue v) => AdPaid?.Invoke(format, v.Value, v.CurrencyCode, v.Precision.ToString());

        /// <summary>
        /// Google consent mode from what UMP recorded. Null until the launch check has run.
        /// A missing purpose string is a grant outside the GDPR, and storage-only inside it when ads are already allowed.
        /// </summary>
        public ConsentSignals? Consent
        {
            get
            {
                if (!_consentChecked) return null;
                var tcf = ReadTcf();
                return AdConsentMode.Resolve(MapStatus(ConsentInformation.ConsentStatus), tcf.Purposes, tcf.GdprApplies,
                    ConsentInformation.CanRequestAds());
            }
        }

        private struct TcfRead
        {
            public string Purposes;
            public string UsPrivacy;
            public int GdprApplies;
        }

        /// <summary>
        /// UMP's TCF record in the app's default preferences. A failed read stays fail-closed (gdprApplies 1).
        /// A successful read of a missing key is -1, which is not GDPR.
        /// </summary>
        private static TcfRead ReadTcf()
        {
            var read = new TcfRead { GdprApplies = 1 };
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var manager = new AndroidJavaClass("android.preference.PreferenceManager"))
                using (var prefs = manager.CallStatic<AndroidJavaObject>("getDefaultSharedPreferences", activity))
                {
                    var purposes = prefs.Call<string>("getString", "IABTCF_PurposeConsents", null);
                    read.Purposes = string.IsNullOrEmpty(purposes) ? null : purposes;
                    read.UsPrivacy = prefs.Call<string>("getString", "IABUSPrivacy_String", null);
                    read.GdprApplies = prefs.Call<int>("getInt", "IABTCF_gdprApplies", -1);
                }
            }
            catch (Exception e) { Debug.LogWarning("Consent: could not read TCF purposes: " + e.Message); }
#endif
            return read;
        }

        private static ConsentAnswer MapStatus(ConsentStatus status) => status switch
        {
            ConsentStatus.NotRequired => ConsentAnswer.NotRequired,
            ConsentStatus.Required => ConsentAnswer.Required,
            ConsentStatus.Obtained => ConsentAnswer.Obtained,
            _ => ConsentAnswer.Unknown,
        };

        /// <summary>Device region (ISO 3166-1 alpha-2), the only location signal the game has; empty when unknown.</summary>
        private static string Region
        {
            get
            {
#if BJ_FIREBASE_EMULATOR
                var qa = QaOverrides.Extra("bj_region");
                if (qa != null) return qa;
#endif
                try { return RegionInfo.CurrentRegion.TwoLetterISORegionName; }
                catch (Exception) { return ""; }
            }
        }

        /// <summary>
        /// Never set from the region: the game is for adults (18+), and the under-age tag would stop UMP from asking anyone.
        /// Only QA builds can set it, from a launch extra, to observe the SDK.
        /// </summary>
        private static bool UnderAgeOfConsent
        {
            get
            {
#if BJ_FIREBASE_EMULATOR
                if (QaOverrides.Extra("bj_tfua") == "on") return true;
#endif
                return false;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register() => ServiceFactories.Ads = () => new AdMobService();

        public void Init()
        {
            _mainThread = Thread.CurrentThread.ManagedThreadId;
            MobileAds.RaiseAdEventsOnUnityMainThread = true;
            // Main-thread callbacks wait for this object, which the SDK only makes when first used. Consent has to answer
            // before that on a fresh install, so without this its callback never arrives and ads never start.
            MobileAdsEventExecutor.Initialize();
            EnsurePump();
            // The banner's room is held from here on, so a first launch does not jump up when consent answers and the ad fills.
            // Nothing is requested yet: the size is computed on the device. If consent ends without ads, the room is let go.
            ReserveBanner();
            // Consent given on an earlier launch still counts, so ads need not wait for this launch's check.
            ConsiderStart();
            RequestConsentUpdate();
        }

        private void EnsurePump()
        {
            if (_pump != null) return;
            var go = new GameObject("AdMobService.Pump") { hideFlags = HideFlags.HideAndDontSave };
            UnityEngine.Object.DontDestroyOnLoad(go);
            _pump = go.AddComponent<MainPump>();
            _pump.Tick = Drain;
        }

        /// <summary>Drains consent and rewarded bookkeeping. UMP may call back off the Unity thread; this does not.</summary>
        private void RequestDrain()
        {
            if (Thread.CurrentThread.ManagedThreadId == _mainThread) Drain();
        }

        private static TimeSpan ConsentBackoff(int attempt)
        {
            var shift = Math.Min(Math.Max(attempt, 1), 8);
            return TimeSpan.FromSeconds(Math.Min(300, 2 << (shift - 1)));
        }

        private void RequestConsentUpdate()
        {
            // A callback that never returns must not block every later attempt.
            if (_updateInFlight && DateTime.UtcNow < _updateStarted.AddSeconds(30)) return;
            _updateInFlight = true;
            _updateStarted = DateTime.UtcNow;
            // Google's consent platform decides from the device's location whether to ask (EEA, UK, Switzerland) and does nothing
            // elsewhere. The game is for adults (18+), so it never sets the under-age tag, which would suppress the form.
            var parameters = new ConsentRequestParameters { TagForUnderAgeOfConsent = UnderAgeOfConsent };
#if BJ_FIREBASE_EMULATOR
            // QA builds only: force a geography and flip the tag from launch extras to observe the SDK. Never in a release.
            if (QaOverrides.Extra("bj_geo") == "eea")
                parameters.ConsentDebugSettings = new ConsentDebugSettings { DebugGeography = DebugGeography.EEA };
#endif
            Debug.Log($"UMP: asking with region={Region} tagForUnderAgeOfConsent={parameters.TagForUnderAgeOfConsent}");
            ConsentInformation.Update(parameters, updateError =>
            {
                _updateInFlight = false;
                if (updateError != null)
                {
                    Debug.LogWarning("Ad consent check failed: " + updateError.Message);
                    _updateFailed = true;
                    _retryAt = DateTime.UtcNow + ConsentBackoff(++_updateAttempts);
                    _publishRequested = true;
                    RequestDrain();
                    return;
                }
                _updateFailed = false;
                _updateAttempts = 0;
                _consentChecked = true;
                Debug.Log($"UMP: updated, status={ConsentInformation.ConsentStatus} canRequestAds={ConsentInformation.CanRequestAds()} privacyOptions={ConsentInformation.PrivacyOptionsRequirementStatus}");
                ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
                {
                    if (formError != null) Debug.LogWarning("Ad consent form failed: " + formError.Message);
                    Debug.Log($"UMP: form step finished, status={ConsentInformation.ConsentStatus} canRequestAds={ConsentInformation.CanRequestAds()} privacyOptions={ConsentInformation.PrivacyOptionsRequirementStatus}");
                    _publishRequested = true;
                    _startRequested = true;
                    _tcfRereadUntil = default;
                    _nextPublish = default;
                    RequestDrain();
                });
            });
        }

        private void Drain()
        {
            if (_updateInFlight && DateTime.UtcNow > _updateStarted.AddSeconds(30)) _updateInFlight = false;
            if (_updateFailed && !_updateInFlight && DateTime.UtcNow >= _retryAt) RequestConsentUpdate();

            if (_startRequested || _deferUntil != default)
            {
                _startRequested = false;
                ConsiderStart();
                if (!_started && !ConsentInformation.CanRequestAds()) _bannerHeight = 0;
            }

            var reread = _tcfRereadUntil != default && DateTime.UtcNow < _tcfRereadUntil;
            if ((_publishRequested || reread) && DateTime.UtcNow >= _nextPublish)
            {
                _publishRequested = false;
                _nextPublish = DateTime.UtcNow.AddSeconds(1);
                if (_consentChecked)
                {
                    var tcf = ReadTcf();
                    var answer = MapStatus(ConsentInformation.ConsentStatus);
                    if (AdConsentMode.TcfPending(answer, tcf.Purposes))
                    {
                        if (_tcfRereadUntil == default) _tcfRereadUntil = DateTime.UtcNow.AddSeconds(8);
                    }
                    else _tcfRereadUntil = default;
                }
                PublishConsent();
            }
            ReleaseRewardedIfDue();
        }

        private void PublishConsent()
        {
            var next = _consentChecked ? Consent : null;
            if (_publishedSet && Same(next, _published)) return;
            _published = next;
            _publishedSet = true;
            if (_started) PassConsentToUnityAds();
            ConsentChanged?.Invoke();
        }

        private static bool Same(ConsentSignals? a, ConsentSignals? b)
        {
            if (a.HasValue != b.HasValue) return false;
            if (!a.HasValue) return true;
            return a.Value.AnalyticsStorage == b.Value.AnalyticsStorage
                && a.Value.AdStorage == b.Value.AdStorage
                && a.Value.AdUserData == b.Value.AdUserData
                && a.Value.AdPersonalization == b.Value.AdPersonalization;
        }

        // Unity Ads (AdMob mediation source) gets the UMP answer as its own metadata before MobileAds starts the adapter:
        // gdpr.consent = TCF purposes 1, 3 and 4, or no consent needed (including a missing string outside the GDPR);
        // privacy.consent = not opted out of sale.
        private void PassConsentToUnityAds()
        {
            if (Application.platform != RuntimePlatform.Android) return;
            try
            {
                var tcf = ReadTcf();
                var consent = AdConsentMode.UnityGdprConsent(MapStatus(ConsentInformation.ConsentStatus), tcf.Purposes, tcf.GdprApplies);
                var usp = tcf.UsPrivacy;
                bool doNotSell = usp != null && usp.Length >= 3 && usp[2] == 'Y';
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var meta = new AndroidJavaObject("com.unity3d.ads.metadata.MetaData", activity);
                meta.Call<bool>("set", "gdpr.consent", new AndroidJavaObject("java.lang.Boolean", consent));
                meta.Call<bool>("set", "privacy.consent", new AndroidJavaObject("java.lang.Boolean", !doNotSell));
                meta.Call("commit");
                Debug.Log($"Ads: Unity Ads consent gdpr={consent} privacy={!doNotSell}");
            }
            catch (Exception e) { Debug.LogWarning("Unity Ads consent not set: " + e.Message); }
        }

        /// <summary>Starts the SDK once ads are allowed. Inside the GDPR, waits briefly for a purpose string that is still being written.</summary>
        private void ConsiderStart()
        {
            if (_started || !ConsentInformation.CanRequestAds()) return;
            var tcf = ReadTcf();
            var answer = MapStatus(ConsentInformation.ConsentStatus);
            if (AdConsentMode.TcfPending(answer, tcf.Purposes) && tcf.GdprApplies == 1)
            {
                if (_deferUntil == default) _deferUntil = DateTime.UtcNow.AddSeconds(8);
                if (DateTime.UtcNow < _deferUntil) return;
            }
            _deferUntil = default;
            StartIfAllowed();
        }

        private void StartIfAllowed()
        {
            if (_started || !ConsentInformation.CanRequestAds()) return;
            _started = true;
            // The game is for adults (18+): no age-restricted treatment, so ads may be personalised where the player's consent
            // allows it (UMP above decides that in the EEA, UK and Switzerland). The rating cap allows ads rated up to Mature.
            // Must precede MobileAds.Initialize.
            MobileAds.SetRequestConfiguration(new RequestConfiguration
            {
                MaxAdContentRating = MaxAdContentRating.MA,
            });
            PassConsentToUnityAds();
            Debug.Log($"Ads: region={Region} maxRating=MA canRequestAds={ConsentInformation.CanRequestAds()}");
            MobileAds.Initialize(_ =>
            {
                LoadRewarded();
                LoadInterstitial();
                LoadBanner();
            });
        }

        public bool RewardedReady
        {
            get
            {
                LoadRewarded();
                return _rewarded != null && _rewarded.CanShowAd();
            }
        }

        private void LoadRewarded()
        {
            // CanShowAd flickers on a loaded ad. One false reading must not destroy it and request another.
            if (_rewarded != null)
            {
                if (_rewarded.CanShowAd()) _rewardedBadSince = default;
                else if (_rewardedBadSince == default) _rewardedBadSince = DateTime.UtcNow;
                else if (FullScreenAdHold.Discard(_rewarded.CanShowAd(), (DateTime.UtcNow - _rewardedBadSince).TotalSeconds))
                {
                    _rewarded.Destroy();
                    _rewarded = null;
                    _rewardedBadSince = default;
                }
            }
            if (!_started || _rewarded != null || _hold != null || _loadingRewarded) return;
            _loadingRewarded = true;
            RewardedAd.Load(AdConfig.RewardedUnit, new AdRequest(), (ad, error) =>
            {
                _loadingRewarded = false;
                if (error != null || ad == null) Debug.LogWarning("Rewarded ad did not load: " + error);
                else { _rewarded = ad; _rewardedBadSince = default; ad.OnAdPaid += v => Paid("rewarded", v); }
            });
        }

        private void LoadInterstitial()
        {
            if (_interstitial != null)
            {
                if (_interstitial.CanShowAd()) _interstitialBadSince = default;
                else if (_interstitialBadSince == default) _interstitialBadSince = DateTime.UtcNow;
                else if (FullScreenAdHold.Discard(_interstitial.CanShowAd(), (DateTime.UtcNow - _interstitialBadSince).TotalSeconds))
                {
                    _interstitial.Destroy();
                    _interstitial = null;
                    _interstitialBadSince = default;
                }
            }
            if (!_started || _interstitial != null || _loadingInterstitial) return;
            _loadingInterstitial = true;
            InterstitialAd.Load(AdConfig.InterstitialUnit, new AdRequest(), (ad, error) =>
            {
                _loadingInterstitial = false;
                if (error != null || ad == null) Debug.LogWarning("Interstitial ad did not load: " + error);
                else { _interstitial = ad; _interstitialBadSince = default; ad.OnAdPaid += v => Paid("interstitial", v); }
            });
        }

        /// <summary>Asked every frame by the UI, which keeps this much room free; a failed banner is retried from here.</summary>
        public float BannerHeightPixels
        {
            get
            {
                LoadBanner();
                return _bannerHeight;
            }
        }

        private static AdSize BannerSize() => AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);

        /// <summary>
        /// Holds the banner's room before it fills. The plugin's adaptive size has no height until the native side
        /// computes it, so the height comes from Android's own AdSize for the full screen width (nothing is requested).
        /// </summary>
        private void ReserveBanner()
        {
            if (Application.platform != RuntimePlatform.Android) return;
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var resources = activity.Call<AndroidJavaObject>("getResources");
                using var metrics = resources.Call<AndroidJavaObject>("getDisplayMetrics");
                var widthDp = (int)(metrics.Get<int>("widthPixels") / metrics.Get<float>("density"));
                using var adSize = new AndroidJavaClass("com.google.android.gms.ads.AdSize");
                using var size = adSize.CallStatic<AndroidJavaObject>("getCurrentOrientationAnchoredAdaptiveBannerAdSize", activity, widthDp);
                _bannerHeight = size.Call<int>("getHeightInPixels", activity);
            }
            catch (Exception e) { Debug.LogWarning("Banner room not reserved: " + e.Message); }
        }

        private void LoadBanner()
        {
            if (!_started || _banner != null || DateTime.UtcNow < _bannerRetryAt) return;
            var size = BannerSize();
            var banner = new BannerView(AdConfig.BannerUnit, size, AdPosition.Bottom);
            _banner = banner;
            // After a failed fill (offline) the room comes back only with an ad, so a retry every 30 seconds never bounces the screen.
            if (!_bannerFailed && _bannerHeight <= 0) ReserveBanner();
            banner.OnBannerAdLoaded += () => _bannerHeight = banner.GetHeightInPixels();
            banner.OnAdPaid += v => Paid("banner", v);
            banner.OnBannerAdLoadFailed += error =>
            {
                Debug.LogWarning("Banner ad did not load: " + error);
                banner.Destroy();
                _banner = null;
                _bannerHeight = 0;
                _bannerFailed = true;
                _bannerRetryAt = DateTime.UtcNow + BannerRetry;
            };
            banner.LoadAd(new AdRequest());
        }

        public void ShowRewarded(Action<bool> done)
        {
            if (_hold != null) { done(false); return; }
            if (_rewarded != null && !_rewarded.CanShowAd())
            {
                _rewarded.Destroy();
                _rewarded = null;
                _rewardedBadSince = default;
            }
            LoadRewarded();
            var ad = _rewarded;
            if (ad == null) { done(false); return; }
            _rewarded = null;
            _hold = ad;
            _earned = _closed = _reportedEarn = _reportedClose = false;
            _closedAt = DateTime.MaxValue;
            _rewardDone = done;
            ad.OnAdFullScreenContentClosed += () =>
            {
                _closed = true;
                _closedAt = DateTime.UtcNow;
                ReportRewardClose();
                ReleaseRewardedIfDue();
            };
            ad.OnAdFullScreenContentFailed += _ =>
            {
                Debug.LogWarning("Rewarded ad failed to show");
                _earned = false;
                _closed = true;
                _closedAt = DateTime.UtcNow - TimeSpan.FromSeconds(RewardedLifecycle.GrantGraceSeconds);
                ReportRewardClose();
                ReleaseRewardedIfDue();
            };
            ad.Show(_ =>
            {
                _earned = true;
                ReleaseRewardedIfDue();
            });
        }

        /// <summary>Unfreezes the game on close. The grant, if it is still coming, is a second call with true.</summary>
        private void ReportRewardClose()
        {
            if (_reportedClose || _rewardDone == null) return;
            _reportedClose = true;
            if (_earned) ReportRewardEarn();
            else _rewardDone(false);
        }

        private void ReportRewardEarn()
        {
            if (!_closed || !RewardedLifecycle.Grant(_earned, _reportedEarn) || _rewardDone == null) return;
            _reportedEarn = true;
            _rewardDone(true);
        }

        private void ReleaseRewardedIfDue()
        {
            if (_earned) ReportRewardEarn();
            if (_hold == null) return;
            var since = _closed ? (DateTime.UtcNow - _closedAt).TotalSeconds : 0;
            if (!RewardedLifecycle.Release(_closed, _earned, since)) return;
            var shown = _hold;
            _hold = null;
            _rewardDone = null;
            shown.Destroy();
            LoadRewarded();
        }

        public bool InterstitialReady
        {
            get
            {
                LoadInterstitial();
                return _interstitial != null && _interstitial.CanShowAd();
            }
        }

        public bool ShowInterstitial(Action closed = null, Action opened = null)
        {
            if (_interstitial != null && !_interstitial.CanShowAd())
            {
                _interstitial.Destroy();
                _interstitial = null;
                _interstitialBadSince = default;
            }
            LoadInterstitial();
            var ad = _interstitial;
            _interstitial = null;
            if (ad == null) return false;

            var openedOnce = false;
            var closedOnce = false;
            void Close()
            {
                if (closedOnce) return;
                closedOnce = true;
                ad.Destroy();
                LoadInterstitial();
                closed?.Invoke();
            }
            ad.OnAdFullScreenContentOpened += () =>
            {
                if (openedOnce) return;
                openedOnce = true;
                opened?.Invoke();
            };
            ad.OnAdFullScreenContentClosed += Close;
            ad.OnAdFullScreenContentFailed += _ => Close();
            ad.Show();
            return true;
        }

        public bool PrivacyOptionsRequired =>
            ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

        public void ShowPrivacyOptions() => ConsentForm.ShowPrivacyOptionsForm(error =>
        {
            if (error != null) Debug.LogWarning("Ad privacy form failed: " + error.Message);
            _publishRequested = true;
            _startRequested = true;
            _tcfRereadUntil = default;
            _nextPublish = default;
            RequestDrain();
        });

        /// <summary>Unity-thread heartbeat. Created once; UMP and the rewarded grace both drain here.</summary>
        private sealed class MainPump : MonoBehaviour
        {
            public Action Tick;
            private void Update() => Tick?.Invoke();
        }
    }
}
