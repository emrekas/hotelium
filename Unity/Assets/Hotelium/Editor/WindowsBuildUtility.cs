using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Hotelium.Editor
{
    /// <summary>
    /// Editor utility for producing standalone Windows x64 builds of Hotelium.
    /// </summary>
    public static class WindowsBuildUtility
    {
        private const string ScenePath = "Assets/Hotelium/Scenes/Main.unity";
        private const string OutputPath = "Builds/Windows/Hotelium.exe";

        [MenuItem("Hotelium/Build Windows x64")]
        public static void BuildWindows()
        {
            string outputDir = Path.GetDirectoryName(OutputPath);
            if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report == null)
            {
                Debug.LogError("[Hotelium] Windows x64 build failed: BuildReport was null.");
                if (UnityEngine.Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }

                return;
            }

            BuildSummary summary = report.summary;
            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log(
                    "[Hotelium] Windows x64 build succeeded: "
                    + summary.outputPath
                    + " ("
                    + summary.totalSize
                    + " bytes, "
                    + summary.totalTime.TotalSeconds.ToString("F1", CultureInfo.InvariantCulture)
                    + "s, "
                    + summary.totalWarnings
                    + " warnings)");
                return;
            }

            Debug.LogError(
                "[Hotelium] Windows x64 build failed: result="
                + summary.result
                + ", errors="
                + summary.totalErrors
                + ", warnings="
                + summary.totalWarnings
                + ", output="
                + summary.outputPath);

            if (UnityEngine.Application.isBatchMode)
            {
                EditorApplication.Exit(1);
            }
        }
    }
}
