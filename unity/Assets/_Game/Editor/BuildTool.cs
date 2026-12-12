using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Nocxur.EditorTools
{
    // Batchmode Android build entry point:
    // Unity.exe -batchmode -projectPath unity -executeMethod Nocxur.EditorTools.BuildTool.BuildAndroid
    // Output path override with environment variable NOCXUR_APK_PATH.
    public static class BuildTool
    {
        public static void BuildAndroid()
        {
            try
            {
                ProjectSetup.SetupAll();

                string projectRoot = Directory.GetParent(Application.dataPath).FullName;
                string repoRoot = Directory.GetParent(projectRoot)?.FullName ?? projectRoot;
                string buildsDir = Path.Combine(repoRoot, "Builds");
                Directory.CreateDirectory(buildsDir);
                string envPath = Environment.GetEnvironmentVariable("NOCXUR_APK_PATH");
                string output = string.IsNullOrEmpty(envPath) ? Path.Combine(buildsDir, "Nocxur.apk") : envPath;
                string wantBundle = Environment.GetEnvironmentVariable("NOCXUR_AAB");
                // Always set the flag both ways: it persists between editor
                // sessions, so a leftover true would turn APK builds into
                // bundle-layout archives named .apk.
                EditorUserBuildSettings.buildAppBundle = wantBundle == "1";
                if (wantBundle == "1" && output.EndsWith(".apk")) output = output.Substring(0, output.Length - 4) + ".aab";

                string development = Environment.GetEnvironmentVariable("NOCXUR_DEV_BUILD");
                var options = new BuildPlayerOptions
                {
                    scenes = GetScenePaths(),
                    locationPathName = output,
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = development == "1" ? BuildOptions.Development : BuildOptions.None,
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;
                Debug.Log($"Nocxur Android build result: {summary.result}, size {summary.totalSize} bytes, output {output}");
                EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
            }
            catch (Exception e)
            {
                Debug.LogError("Nocxur Android build failed: " + e);
                EditorApplication.Exit(1);
            }
        }

        private static string[] GetScenePaths()
        {
            var scenes = EditorBuildSettings.scenes;
            var paths = new System.Collections.Generic.List<string>();
            foreach (var scene in scenes)
                if (scene.enabled) paths.Add(scene.path);
            return paths.ToArray();
        }
    }
}
