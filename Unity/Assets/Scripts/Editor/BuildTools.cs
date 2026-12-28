using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Blackjack.EditorTools
{
    /// <summary>
    /// Project configuration and the Android build, scriptable from the command line:
    /// <c>-executeMethod Blackjack.EditorTools.BuildTools.BuildAndroid</c>.
    /// </summary>
    public static class BuildTools
    {
        public const string ScenePath = "Assets/Scenes/Main.unity";
        public const string OutputDir = "Builds/Android";
        public const string ApkName = "blackjack21-unity.apk";
        public const string AabName = "blackjack21-unity.aab";

        // The Play upload key is read from these environment variables so no password ever lands in the repo.
        private const string UploadKeystoreEnv = "BJ21_UPLOAD_KEYSTORE";
        private const string UploadStorePassEnv = "BJ21_UPLOAD_STORE_PASS";
        private const string UploadAliasEnv = "BJ21_UPLOAD_ALIAS";
        private const string UploadKeyPassEnv = "BJ21_UPLOAD_KEY_PASS";

        public const string PackageId = "com.micorlov.blackjack21_v2";
        // Above every version released on Play (1.8.17 is 29) so `adb install -r` upgrades it in place.
        public const string VersionName = "1.8.18";
        public const int VersionCode = 30;

        public static void Configure()
        {
            EnsureScene();
            ConfigurePlayer();
            ConfigureIcons();
            ConfigureNotificationIcons();
            AssetDatabase.SaveAssets();
            Debug.Log("BuildTools.Configure done");
        }

        private static void EnsureScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            if (!File.Exists(ScenePath))
            {
                // Everything is built at runtime by GameBootstrap, so the scene itself is empty.
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, ScenePath);
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static void ConfigurePlayer()
        {
            var android = NamedBuildTarget.Android;
            PlayerSettings.companyName = "micorlov";
            PlayerSettings.productName = "21 Big Cards"; // home-screen label: a longer one is cut off
            PlayerSettings.SetApplicationIdentifier(android, PackageId);
            PlayerSettings.bundleVersion = VersionName;
            PlayerSettings.Android.bundleVersionCode = VersionCode;

            PlayerSettings.colorSpace = ColorSpace.Gamma;
            // Portrait only: the Seat is drawn for a phone held upright. Landscape is switched off outright, so an
            // auto-rotate default can never bring it back.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7; // low-cost phones still ship a 32-bit Android
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
            PlayerSettings.SetManagedStrippingLevel(android, ManagedStrippingLevel.Low);
            EditorUserBuildSettings.buildAppBundle = false;
            ConfigureDefine(android, "FIREBASE_SDK", "Assets/Firebase/Plugins/Firebase.App.dll");
            ConfigureDefine(android, "ADMOB_SDK", "Assets/GoogleMobileAds/GoogleMobileAds.dll");

            // The Flutter build is signed with the standard debug key; using the same one lets this APK upgrade it in place.
            var keystore = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".android", "debug.keystore");
            if (File.Exists(keystore))
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = keystore;
                PlayerSettings.Android.keystorePass = "android";
                PlayerSettings.Android.keyaliasName = "androiddebugkey";
                PlayerSettings.Android.keyaliasPass = "android";
            }
            else Debug.LogWarning("No debug keystore at " + keystore + "; Unity will create its own and an in-place upgrade will not work.");
        }

        /// <summary>Turns an optional SDK's services on only once its tools/install_*.sh has imported it.</summary>
        private static void ConfigureDefine(NamedBuildTarget target, string define, string sdkFile)
        {
            var sdkPresent = File.Exists(sdkFile);
            PlayerSettings.GetScriptingDefineSymbols(target, out var current);
            var defines = current.Where(d => d != define).ToList();
            if (sdkPresent) defines.Add(define);
            PlayerSettings.SetScriptingDefineSymbols(target, defines.ToArray());
        }

        private static void ConfigureIcons()
        {
            var foreground = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/ic_launcher_foreground.png");
            var background = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/ic_launcher_background.png");
            var legacy = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/ic_launcher.png");
            if (foreground == null || background == null || legacy == null) { Debug.LogWarning("Launcher icons missing"); return; }

            var android = NamedBuildTarget.Android;
            var adaptive = PlayerSettings.GetPlatformIcons(android, AndroidPlatformIconKind.Adaptive);
            foreach (var icon in adaptive) { icon.SetTexture(background, 0); icon.SetTexture(foreground, 1); }
            PlayerSettings.SetPlatformIcons(android, AndroidPlatformIconKind.Adaptive, adaptive);

            foreach (var kind in new[] { AndroidPlatformIconKind.Round, AndroidPlatformIconKind.Legacy })
            {
                var icons = PlayerSettings.GetPlatformIcons(android, kind);
                foreach (var icon in icons) icon.SetTexture(legacy, 0);
                PlayerSettings.SetPlatformIcons(android, kind, icons);
            }
        }

        // Android needs a white-on-transparent small icon for the status bar and a large icon for the shade.
        private static void ConfigureNotificationIcons()
        {
            Texture2D Readable(string path)
            {
                AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer != null && !importer.isReadable)
                {
                    importer.isReadable = true;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.SaveAndReimport();
                }
                return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }

            var small = Readable("Assets/Icons/icon_small.png");
            var large = Readable("Assets/Icons/icon_large.png");
            if (small == null || large == null) { Debug.LogWarning("Notification icons missing"); return; }
            Unity.Notifications.NotificationSettings.AndroidSettings.ClearDrawableResources();
            Unity.Notifications.NotificationSettings.AndroidSettings.AddDrawableResource("icon_small", small, Unity.Notifications.NotificationIconType.Small);
            Unity.Notifications.NotificationSettings.AndroidSettings.AddDrawableResource("icon_large", large, Unity.Notifications.NotificationIconType.Large);
            // Reminders survive a reboot instead of being lost with it.
            Unity.Notifications.NotificationSettings.AndroidSettings.RescheduleOnDeviceRestart = true;
        }

        public static void BuildAndroid()
        {
            Configure();
            BuildAndExit(ApkName, appBundle: false);
        }

        /// <summary>
        /// A QA APK for the deletion tests: Google's sample ads, and Firebase Auth/Firestore pointed at the emulators on this Mac
        /// (<c>BJ_FIREBASE_EMULATOR</c>, see <c>FirebaseSocialService.UseLocalEmulators</c>). Never uploaded and never a release.
        /// Run with <c>-executeMethod Blackjack.EditorTools.BuildTools.BuildAndroidEmulatorQA</c>.
        /// </summary>
        public static void BuildAndroidEmulatorQA()
        {
            Configure();
            Directory.CreateDirectory(OutputDir);
            var path = Path.Combine(OutputDir, "blackjack21-unity-emulator-qa.apk");
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None,
                extraScriptingDefines = new[] { "ADMOB_TEST_ADS", "BJ_FIREBASE_EMULATOR" },
            });
            Debug.Log($"QA build {report.summary.result} -> {path}");
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        /// <summary>
        /// A QA APK for a PHYSICAL test phone: everything <see cref="BuildAndroidEmulatorQA"/> does, but Firebase is reached at the
        /// phone's own localhost (<c>BJ_QA_PHYSICAL</c>, via <c>adb reverse</c> to the emulators on this Mac, never 10.0.2.2), the
        /// app is labelled "21 Big Cards QA" and versioned "-qa" for this build only, and the product name and version are put back
        /// afterwards. Same package id, debug-signed, Google's sample ads. Never uploaded.
        /// Run with <c>-executeMethod Blackjack.EditorTools.BuildTools.BuildAndroidPhoneQA</c> and <c>BJ_QA_CLEARTEXT=1</c> set.
        /// </summary>
        public static void BuildAndroidPhoneQA()
        {
            Configure();
            var productName = PlayerSettings.productName;
            var bundleVersion = PlayerSettings.bundleVersion;
            PlayerSettings.productName = "21 Big Cards QA";
            PlayerSettings.bundleVersion = bundleVersion + "-qa";
            Directory.CreateDirectory(OutputDir);
            var path = Path.Combine(OutputDir, "blackjack21-unity-phone-qa.apk");
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None,
                extraScriptingDefines = new[] { "ADMOB_TEST_ADS", "BJ_FIREBASE_EMULATOR", "BJ_QA_PHYSICAL" },
            });
            PlayerSettings.productName = productName;
            PlayerSettings.bundleVersion = bundleVersion;
            AssetDatabase.SaveAssets();
            Debug.Log($"Phone QA build {report.summary.result} -> {path}");
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        /// <summary>
        /// A Play release: an .aab signed with the upload key named by the BJ21_UPLOAD_* environment variables.
        /// Run with <c>-executeMethod Blackjack.EditorTools.BuildTools.BuildAndroidRelease</c>.
        /// </summary>
        public static void BuildAndroidRelease()
        {
            Configure();
            var keystore = Environment.GetEnvironmentVariable(UploadKeystoreEnv);
            var storePass = Environment.GetEnvironmentVariable(UploadStorePassEnv);
            var alias = Environment.GetEnvironmentVariable(UploadAliasEnv);
            var keyPass = Environment.GetEnvironmentVariable(UploadKeyPassEnv);
            if (string.IsNullOrEmpty(keystore) || !File.Exists(keystore) || string.IsNullOrEmpty(storePass)
                || string.IsNullOrEmpty(alias) || string.IsNullOrEmpty(keyPass))
            {
                Debug.LogError($"Release build needs {UploadKeystoreEnv} (an existing file), {UploadStorePassEnv}, {UploadAliasEnv} and {UploadKeyPassEnv}");
                EditorApplication.Exit(1);
                return;
            }
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystore;
            PlayerSettings.Android.keystorePass = storePass;
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = keyPass;
            BuildAndExit(AabName, appBundle: true);
        }

        private static void BuildAndExit(string fileName, bool appBundle)
        {
            Directory.CreateDirectory(OutputDir);
            var path = Path.Combine(OutputDir, fileName);
            EditorUserBuildSettings.buildAppBundle = appBundle;
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None,
                // The adb build shows Google's sample ads and carries the QA test-notification hook; only a Play release may ask for real ads, and it has neither.
                extraScriptingDefines = appBundle ? null : new[] { "ADMOB_TEST_ADS", "BJ_QA_NOTIF" },
            };
            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            Debug.Log($"Build {summary.result}: {summary.totalSize / (1024 * 1024)} MB in {summary.totalTime.TotalSeconds:0}s -> {path}");
            EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
