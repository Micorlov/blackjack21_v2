using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Game.Services;
using Firebase.Analytics;
using Firebase.Crashlytics;
using UnityEngine;

namespace Blackjack.Game.Firebase
{
    /// <summary>Usage and crash reports stay disabled until the saved choice and regional consent allow them.</summary>
    public sealed class FirebaseAnalyticsService : IAnalytics
    {
        public static bool CollectionAllowed { get; private set; }

        private bool _enabled;

        public void SetEnabled(bool enabled)
        {
            _enabled = enabled && !TestDevice;
            CollectionAllowed = enabled;
            // The player can opt in after anonymous authentication has already finished.
            if (enabled) FirebaseRegistration.ReportInstallOnce();
            try
            {
#if !BJ_FIREBASE_EMULATOR
                // Explicit every time: Crashlytics keeps its last override across launches.
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(_enabled);
                Crashlytics.IsCrashlyticsCollectionEnabled = enabled;
#endif
            }
            catch (Exception e) { Debug.LogWarning("Analytics.SetEnabled failed: " + e.Message); }
        }

        /// <summary>
        /// Usage reports stay off on devices that are not players, so the funnel counts people: Play's pre-launch robots
        /// (Firebase Test Lab sets the <c>firebase.test.lab</c> system setting) and the adb test build (Google's sample ads).
        /// Crash reports still follow the player's choice.
        /// </summary>
        private static readonly bool TestDevice = IsTestDevice();

        private static bool IsTestDevice()
        {
#if ADMOB_TEST_ADS && UNITY_ANDROID && !UNITY_EDITOR
            // `adb shell setprop debug.firebase.analytics.app <package>` turns reports on for a check: Firebase sends them to
            // DebugView only and leaves them out of the real reports.
            try
            {
                using var props = new AndroidJavaClass("android.os.SystemProperties");
                return props.CallStatic<string>("get", "debug.firebase.analytics.app") != Application.identifier;
            }
            catch (Exception e) { Debug.LogWarning("Analytics debug check failed: " + e.Message); return true; }
#elif ADMOB_TEST_ADS
            return true;
#elif UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var resolver = activity.Call<AndroidJavaObject>("getContentResolver");
                using var settings = new AndroidJavaClass("android.provider.Settings$System");
                return settings.CallStatic<string>("getString", resolver, "firebase.test.lab") == "true";
            }
            catch (Exception e) { Debug.LogWarning("Test Lab check failed: " + e.Message); return false; }
#else
            return false;
#endif
        }

        public void SetConsent(Core.ConsentSignals consent)
        {
            try
            {
#if !BJ_FIREBASE_EMULATOR
                FirebaseAnalytics.SetConsent(new Dictionary<ConsentType, ConsentStatus>
                {
                    { ConsentType.AnalyticsStorage, consent.AnalyticsStorage ? ConsentStatus.Granted : ConsentStatus.Denied },
                    { ConsentType.AdStorage, consent.AdStorage ? ConsentStatus.Granted : ConsentStatus.Denied },
                    { ConsentType.AdUserData, consent.AdUserData ? ConsentStatus.Granted : ConsentStatus.Denied },
                    { ConsentType.AdPersonalization, consent.AdPersonalization ? ConsentStatus.Granted : ConsentStatus.Denied },
                });
#endif
                Debug.Log($"Consent mode: analytics_storage={consent.AnalyticsStorage} ad_storage={consent.AdStorage} ad_user_data={consent.AdUserData} ad_personalization={consent.AdPersonalization}");
            }
            catch (Exception e) { Debug.LogWarning("Analytics.SetConsent failed: " + e.Message); }
        }

        public void LogEvent(string name, IReadOnlyDictionary<string, object> parameters = null)
        {
            if (!_enabled) return;
            try
            {
                if (parameters == null || parameters.Count == 0) { FirebaseAnalytics.LogEvent(name); return; }
                FirebaseAnalytics.LogEvent(name, parameters.Select(p => ToParameter(p.Key, p.Value)).ToArray());
            }
            catch (Exception e) { Debug.LogWarning($"Analytics.LogEvent({name}) failed: {e.Message}"); }
        }

        public void LogScreen(string screen)
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventScreenView,
                    new Parameter(FirebaseAnalytics.ParameterScreenName, screen));
                Crashlytics.SetCustomKey("screen", screen); // a crash report then says where the player was
            }
            catch (Exception e) { Debug.LogWarning($"Analytics.LogScreen({screen}) failed: {e.Message}"); }
        }

        public void SetUserProperty(string name, string value)
        {
            if (!_enabled) return;
            try
            {
                FirebaseAnalytics.SetUserProperty(name, value);
                Crashlytics.SetCustomKey(name, value);
            }
            catch (Exception e) { Debug.LogWarning($"Analytics.SetUserProperty({name}) failed: {e.Message}"); }
        }

        private static Parameter ToParameter(string key, object value) => value switch
        {
            int i => new Parameter(key, i),
            long l => new Parameter(key, l),
            double d => new Parameter(key, d),
            float f => new Parameter(key, (double)f),
            bool b => new Parameter(key, b ? 1 : 0),
            _ => new Parameter(key, Convert.ToString(value)),
        };
    }
}
