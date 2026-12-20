using System;
using System.Collections.Generic;

namespace PlayniteBoot.Models
{
    public static class ShortcutIconModes
    {
        public const string Pbs = "pbs";
        public const string Playnite = "playnite";
        public const string Custom = "custom";

        public static bool IsValid(string value)
        {
            return string.Equals(value, Pbs, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, Playnite, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, Custom, StringComparison.OrdinalIgnoreCase);
        }

        public static string Normalize(string value)
        {
            if (string.Equals(value, Playnite, StringComparison.OrdinalIgnoreCase))
            {
                return Playnite;
            }

            if (string.Equals(value, Custom, StringComparison.OrdinalIgnoreCase))
            {
                return Custom;
            }

            return Pbs;
        }
    }

    public static class VideoEndBehaviors
    {
        public const string Ready = "ready";
        public const string Wait = "wait";
        public const string Loop = "loop";

        public static bool IsValid(string value)
        {
            return string.Equals(value, Ready, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, Wait, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, Loop, StringComparison.OrdinalIgnoreCase);
        }

        public static string Normalize(string value)
        {
            if (string.Equals(value, Wait, StringComparison.OrdinalIgnoreCase))
            {
                return Wait;
            }

            if (string.Equals(value, Loop, StringComparison.OrdinalIgnoreCase))
            {
                return Loop;
            }

            return Ready;
        }
    }

    public static class VideoSelectionModes
    {
        public const string Single = "single";
        public const string Random = "random";

        public static bool IsValid(string value)
        {
            return string.Equals(value, Single, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, Random, StringComparison.OrdinalIgnoreCase);
        }

        public static string Normalize(string value)
        {
            if (string.Equals(value, Random, StringComparison.OrdinalIgnoreCase))
            {
                return Random;
            }

            return Single;
        }
    }

    public class PlayniteBootSettingsData : ObservableObject
    {
        public const int CurrentSettingsVersion = 7;

        private int settingsVersion;
        private string playniteExecutable = "auto";
        private string launchArguments = "--hidesplashscreen";
        private string videoSelectionMode = VideoSelectionModes.Single;
        private string videoPath = string.Empty;
        private string monitor = "playnite";
        private string monitorFallback = "primary";
        private string videoStretch = "UniformToFill";
        private string videoEndBehavior = VideoEndBehaviors.Ready;

        // Kept only so settings saved by 0.7.1 and earlier can be migrated safely.
        // New UI/runtime code uses VideoEndBehavior exclusively.
        private bool loopVideo;
        private bool waitForVideoEnd;

        private bool mute = true;
        private double volume = 1.0;
        private int minimumVideoMilliseconds = 900;
        private int readyStabilityMilliseconds = 500;
        private int startTimeoutSeconds = 45;
        private int videoReadyPositionMilliseconds = 180;
        private int videoReadyAdvanceSamples = 3;
        private int videoReadyTimeoutMilliseconds = 5000;
        private int fadeInMilliseconds = 80;
        private int fadeOutMilliseconds = 400;
        private bool hideMouseCursor = true;
        private bool enableDesktopFullscreenSwitch = true;
        private bool logEnabled = true;
        private string shortcutName = "Playnite Fullscreen";
        private string shortcutIconMode = ShortcutIconModes.Pbs;
        private string customShortcutIconPath = string.Empty;
        private string customShortcutIconFileName = string.Empty;
        private StreamingSettings streaming = new StreamingSettings();

        public static PlayniteBootSettingsData CreateDefault()
        {
            return new PlayniteBootSettingsData
            {
                SettingsVersion = CurrentSettingsVersion
            };
        }

        public int SettingsVersion { get => settingsVersion; set => SetValue(ref settingsVersion, value); }
        public string PlayniteExecutable { get => playniteExecutable; set => SetValue(ref playniteExecutable, value); }
        public string LaunchArguments { get => launchArguments; set => SetValue(ref launchArguments, value); }
        public string VideoSelectionMode { get => videoSelectionMode; set => SetValue(ref videoSelectionMode, value); }
        public string VideoPath { get => videoPath; set => SetValue(ref videoPath, value); }
        public string Monitor { get => monitor; set => SetValue(ref monitor, value); }
        public string MonitorFallback { get => monitorFallback; set => SetValue(ref monitorFallback, value); }
        public string VideoStretch { get => videoStretch; set => SetValue(ref videoStretch, value); }
        public string VideoEndBehavior { get => videoEndBehavior; set => SetValue(ref videoEndBehavior, value); }

        public bool LoopVideo { get => loopVideo; set => SetValue(ref loopVideo, value); }
        public bool WaitForVideoEnd { get => waitForVideoEnd; set => SetValue(ref waitForVideoEnd, value); }

        public bool Mute { get => mute; set => SetValue(ref mute, value); }

        // Runtime value used by WPF MediaElement (0.0 to 1.0). The settings
        // view model exposes it as a familiar 0 to 100 percentage.
        public double Volume
        {
            get => volume;
            set
            {
                if (Math.Abs(volume - value) < 0.0001)
                {
                    return;
                }

                volume = value;
                OnPropertyChanged();
            }
        }

        public int MinimumVideoMilliseconds { get => minimumVideoMilliseconds; set => SetValue(ref minimumVideoMilliseconds, value); }
        public int ReadyStabilityMilliseconds { get => readyStabilityMilliseconds; set => SetValue(ref readyStabilityMilliseconds, value); }
        public int StartTimeoutSeconds { get => startTimeoutSeconds; set => SetValue(ref startTimeoutSeconds, value); }
        public int VideoReadyPositionMilliseconds { get => videoReadyPositionMilliseconds; set => SetValue(ref videoReadyPositionMilliseconds, value); }
        public int VideoReadyAdvanceSamples { get => videoReadyAdvanceSamples; set => SetValue(ref videoReadyAdvanceSamples, value); }
        public int VideoReadyTimeoutMilliseconds { get => videoReadyTimeoutMilliseconds; set => SetValue(ref videoReadyTimeoutMilliseconds, value); }
        public int FadeInMilliseconds { get => fadeInMilliseconds; set => SetValue(ref fadeInMilliseconds, value); }
        public int FadeOutMilliseconds { get => fadeOutMilliseconds; set => SetValue(ref fadeOutMilliseconds, value); }
        public bool HideMouseCursor { get => hideMouseCursor; set => SetValue(ref hideMouseCursor, value); }
        public bool EnableDesktopFullscreenSwitch { get => enableDesktopFullscreenSwitch; set => SetValue(ref enableDesktopFullscreenSwitch, value); }
        public bool LogEnabled { get => logEnabled; set => SetValue(ref logEnabled, value); }
        public string ShortcutName { get => shortcutName; set => SetValue(ref shortcutName, value); }
        public string ShortcutIconMode { get => shortcutIconMode; set => SetValue(ref shortcutIconMode, value); }
        public string CustomShortcutIconPath { get => customShortcutIconPath; set => SetValue(ref customShortcutIconPath, value); }
        public string CustomShortcutIconFileName { get => customShortcutIconFileName; set => SetValue(ref customShortcutIconFileName, value); }
        public StreamingSettings Streaming { get => streaming; set => SetValue(ref streaming, value); }
    }
}
