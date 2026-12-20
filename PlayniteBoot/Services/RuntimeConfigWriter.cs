using PlayniteBoot.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace PlayniteBoot.Services
{
    public class RuntimeConfigWriter
    {
        public const int CurrentConfigVersion = 4;

        private readonly RuntimePaths paths;
        private readonly string playniteConfigurationPath;
        private readonly VideoCompatibilityService videoCompatibility;
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

        public RuntimeConfigWriter(
            RuntimePaths paths,
            string playniteConfigurationPath,
            VideoCompatibilityService videoCompatibility)
        {
            this.paths = paths;
            this.playniteConfigurationPath = playniteConfigurationPath ?? string.Empty;
            this.videoCompatibility = videoCompatibility ?? throw new ArgumentNullException(nameof(videoCompatibility));
        }

        public IReadOnlyList<VideoCompatibilityResult> Write(PlayniteBootSettingsData settings)
        {
            Directory.CreateDirectory(paths.RuntimeDirectory);
            Directory.CreateDirectory(paths.MediaDirectory);
            Directory.CreateDirectory(paths.LogsDirectory);

            var videoSelectionMode = VideoSelectionModes.Normalize(settings.VideoSelectionMode);
            var sourceVideoPath = string.IsNullOrWhiteSpace(settings.VideoPath)
                ? Path.GetFullPath(paths.DefaultVideoPath)
                : Path.GetFullPath(settings.VideoPath);
            IReadOnlyList<VideoCompatibilityResult> compatibilityResults;
            List<string> videoLibraryPaths = null;

            if (string.Equals(videoSelectionMode, VideoSelectionModes.Random, StringComparison.OrdinalIgnoreCase))
            {
                var sourcePaths = new List<string> { sourceVideoPath };
                var videoLibrary = new VideoLibraryService(paths);
                foreach (var libraryVideoPath in videoLibrary.GetLibraryVideos())
                {
                    sourcePaths.Add(libraryVideoPath);
                }

                compatibilityResults = videoCompatibility.ResolveMany(sourcePaths);
                videoLibraryPaths = new List<string>();
                for (var index = 1; index < compatibilityResults.Count; index++)
                {
                    videoLibraryPaths.Add(NormalizeVideoPath(compatibilityResults[index].PlaybackPath));
                }
            }
            else
            {
                compatibilityResults = new List<VideoCompatibilityResult>
                {
                    videoCompatibility.Resolve(sourceVideoPath)
                };
            }

            var videoPath = NormalizeVideoPath(compatibilityResults[0].PlaybackPath);
            var json = BuildJson(settings, videoSelectionMode, videoPath, videoLibraryPaths);
            var tempPath = paths.ConfigPath + ".tmp";
            var backupPath = paths.ConfigPath + ".bak";

            File.WriteAllText(tempPath, json, new UTF8Encoding(false));

            if (File.Exists(paths.ConfigPath))
            {
                if (File.Exists(backupPath))
                {
                    File.Delete(backupPath);
                }

                File.Replace(tempPath, paths.ConfigPath, backupPath, true);
                if (File.Exists(backupPath))
                {
                    File.Delete(backupPath);
                }
            }
            else
            {
                File.Move(tempPath, paths.ConfigPath);
            }

            return compatibilityResults;
        }

        private string NormalizeVideoPath(string playbackPath)
        {
            var fullPath = string.IsNullOrWhiteSpace(playbackPath)
                ? Path.GetFullPath(paths.DefaultVideoPath)
                : Path.GetFullPath(playbackPath);

            var runtimeRoot = Path.GetFullPath(paths.RuntimeDirectory)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) +
                Path.DirectorySeparatorChar;

            if (fullPath.StartsWith(runtimeRoot, StringComparison.OrdinalIgnoreCase))
            {
                var relativePath = fullPath.Substring(runtimeRoot.Length)
                    .Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
                return @".\" + relativePath;
            }

            return fullPath;
        }

        private string BuildJson(
            PlayniteBootSettingsData s,
            string videoSelectionMode,
            string videoPath,
            IReadOnlyList<string> videoLibraryPaths)
        {
            var streaming = s.Streaming ?? new StreamingSettings();
            var volume = Math.Max(0.0, Math.Min(1.0, s.Volume));
            var b = new StringBuilder();
            b.AppendLine("{");
            Append(b, "configVersion", CurrentConfigVersion, true);
            Append(b, "playniteExecutable", s.PlayniteExecutable, true);
            Append(b, "playniteConfigurationPath", playniteConfigurationPath, true);
            Append(b, "launchArguments", s.LaunchArguments, true);
            Append(b, "videoSelectionMode", videoSelectionMode, true);
            Append(b, "videoPath", videoPath, true);
            if (videoLibraryPaths != null)
            {
                Append(b, "videoLibraryPaths", videoLibraryPaths, true);
            }
            Append(b, "monitor", s.Monitor, true);
            Append(b, "monitorFallback", s.MonitorFallback, true);
            Append(b, "videoStretch", s.VideoStretch, true);
            Append(b, "videoEndBehavior", VideoEndBehaviors.Normalize(s.VideoEndBehavior), true);
            Append(b, "mute", s.Mute, true);
            Append(b, "volume", volume, true);
            b.AppendLine();
            Append(b, "minimumVideoMilliseconds", s.MinimumVideoMilliseconds, true);
            Append(b, "readyStabilityMilliseconds", s.ReadyStabilityMilliseconds, true);
            Append(b, "startTimeoutSeconds", s.StartTimeoutSeconds, true);
            b.AppendLine();
            Append(b, "videoReadyPositionMilliseconds", s.VideoReadyPositionMilliseconds, true);
            Append(b, "videoReadyAdvanceSamples", s.VideoReadyAdvanceSamples, true);
            Append(b, "videoReadyTimeoutMilliseconds", s.VideoReadyTimeoutMilliseconds, true);
            b.AppendLine();
            Append(b, "fadeInMilliseconds", s.FadeInMilliseconds, true);
            Append(b, "fadeOutMilliseconds", s.FadeOutMilliseconds, true);
            Append(b, "hideMouseCursor", s.HideMouseCursor, true);
            b.AppendLine();
            Append(b, "logEnabled", s.LogEnabled, true);
            Append(b, "logPath", @".\logs\PlayniteBoot.log", true);
            b.AppendLine();
            b.AppendLine("  \"streaming\": {");
            Append(b, "enabled", streaming.Enabled, true, 4);
            Append(b, "monitor", streaming.Monitor, true, 4);
            Append(b, "preloadReadyTimeoutMilliseconds", streaming.PreloadReadyTimeoutMilliseconds, true, 4);
            Append(b, "continueWaitTimeoutMilliseconds", streaming.ContinueWaitTimeoutMilliseconds, true, 4);
            Append(b, "preloadAbandonTimeoutMilliseconds", streaming.PreloadAbandonTimeoutMilliseconds, true, 4);
            Append(b, "fallbackMode", streaming.FallbackMode, false, 4);
            b.AppendLine("  }");
            b.AppendLine("}");
            return b.ToString();
        }

        private void Append(StringBuilder b, string name, string value, bool comma, int indent = 2)
        {
            b.Append(' ', indent).Append('"').Append(name).Append("\": ")
                .Append(serializer.Serialize(value ?? string.Empty));
            b.AppendLine(comma ? "," : string.Empty);
        }

        private void Append(StringBuilder b, string name, IReadOnlyList<string> values, bool comma, int indent = 2)
        {
            b.Append(' ', indent).Append('"').Append(name).Append("\": ")
                .Append(serializer.Serialize(values));
            b.AppendLine(comma ? "," : string.Empty);
        }

        private static void Append(StringBuilder b, string name, bool value, bool comma, int indent = 2)
        {
            b.Append(' ', indent).Append('"').Append(name).Append("\": ")
                .Append(value ? "true" : "false");
            b.AppendLine(comma ? "," : string.Empty);
        }

        private static void Append(StringBuilder b, string name, int value, bool comma, int indent = 2)
        {
            b.Append(' ', indent).Append('"').Append(name).Append("\": ")
                .Append(value.ToString(CultureInfo.InvariantCulture));
            b.AppendLine(comma ? "," : string.Empty);
        }

        private static void Append(StringBuilder b, string name, double value, bool comma, int indent = 2)
        {
            b.Append(' ', indent).Append('"').Append(name).Append("\": ")
                .Append(value.ToString("0.###", CultureInfo.InvariantCulture));
            b.AppendLine(comma ? "," : string.Empty);
        }
    }
}
