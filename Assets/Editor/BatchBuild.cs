using System;
using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TCC.Editor
{
    public static class BatchBuild
    {
        private const string DefaultMacBuildPath = "Builds/macOS/Project_TCC.app";

        [MenuItem("TCC/Build macOS Development")]
        public static void BuildMacOSDevelopment()
        {
            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            if (string.IsNullOrEmpty(projectRoot))
            {
                throw new BuildFailedException("Failed to resolve project root path.");
            }

            var buildPath = Path.Combine(projectRoot, DefaultMacBuildPath);
            var buildDirectory = Path.GetDirectoryName(buildPath);
            if (string.IsNullOrEmpty(buildDirectory))
            {
                throw new BuildFailedException($"Failed to resolve build directory for '{buildPath}'.");
            }

            Directory.CreateDirectory(buildDirectory);

            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                throw new BuildFailedException("Addressables settings were not found.");
            }

            settings.BuildAddressablesWithPlayerBuild = AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();

            Debug.Log("[BatchBuild] Cleaning Addressables player content.");
            AddressableAssetSettings.CleanPlayerContent();

            Debug.Log("[BatchBuild] Building Addressables player content.");
            AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult addressablesResult);
            if (!string.IsNullOrEmpty(addressablesResult.Error))
            {
                throw new BuildFailedException($"Addressables build failed: {addressablesResult.Error}");
            }

            var buildPlayerOptions = new BuildPlayerOptions
            {
                scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
                locationPathName = buildPath,
                target = BuildTarget.StandaloneOSX,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.Development | BuildOptions.CompressWithLz4 | BuildOptions.DetailedBuildReport | BuildOptions.CleanBuildCache
            };

            Debug.Log($"[BatchBuild] Building macOS player to {buildPath}");
            var report = BuildPipeline.BuildPlayer(buildPlayerOptions);
            var summary = report.summary;
            if (summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException($"macOS build failed with result {summary.result}.");
            }

            Debug.Log($"[BatchBuild] macOS development build succeeded: {buildPath}");
        }
    }
}
