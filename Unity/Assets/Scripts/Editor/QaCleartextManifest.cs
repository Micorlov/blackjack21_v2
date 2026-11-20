using System;
using System.IO;
using UnityEditor.Android;
using UnityEngine;

namespace Blackjack.EditorTools
{
    /// <summary>
    /// QA only. The Android emulator reaches this Mac's Firebase emulators over plain HTTP (10.0.2.2), which Android blocks
    /// by default. When the environment variable <c>BJ_QA_CLEARTEXT=1</c> is set (only the deletion-test build does that), this
    /// adds <c>usesCleartextTraffic</c> to the generated launcher manifest. Without the variable, which is every normal and
    /// every release build, it does nothing.
    /// </summary>
    public sealed class QaCleartextManifest : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 100;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            if (Environment.GetEnvironmentVariable("BJ_QA_CLEARTEXT") != "1") return;
            var manifest = Path.GetFullPath(Path.Combine(path, "..", "launcher", "src", "main", "AndroidManifest.xml"));
            if (!File.Exists(manifest)) { Debug.LogWarning("BJ_QA_CLEARTEXT: launcher manifest not found at " + manifest); return; }
            var text = File.ReadAllText(manifest);
            if (text.Contains("usesCleartextTraffic")) return;
            File.WriteAllText(manifest, text.Replace("<application ", "<application android:usesCleartextTraffic=\"true\" "));
            Debug.Log("BJ_QA_CLEARTEXT: cleartext traffic allowed in this QA build only");
        }
    }
}
