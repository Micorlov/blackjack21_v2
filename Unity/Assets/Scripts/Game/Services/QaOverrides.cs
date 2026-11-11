#if BJ_FIREBASE_EMULATOR
using UnityEngine;

namespace Blackjack.Game.Services
{
    /// <summary>
    /// QA builds only (<c>BuildTools.BuildAndroidEmulatorQA</c>): reads launch extras so the consent tests can pretend to be in
    /// another region and flip the under-age tag, e.g. <c>adb shell am start -n ... --es bj_region DE --es bj_tfua off</c>.
    /// Compiled out of every release build.
    /// </summary>
    public static class QaOverrides
    {
        public static string Extra(string key)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var intent = activity.Call<AndroidJavaObject>("getIntent"))
                    return intent.Call<string>("getStringExtra", key);
            }
            catch (System.Exception e) { Debug.LogWarning("QaOverrides: " + e.Message); }
#endif
            return null;
        }
    }
}
#endif
