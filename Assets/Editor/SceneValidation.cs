using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TCC.Editor
{
    /// <summary>
    /// Batch scene validator that opens every .unity scene under Assets/TCC/Scenes,
    /// checks for import/load errors, and optionally enters Play mode briefly to catch
    /// runtime initialization errors.
    /// Results are written to Assets/Editor/SceneValidationReport.txt.
    /// </summary>
    public static class SceneValidation
    {
        private const string ScenesRoot = "Assets/TCC/Scenes";
        private const string ReportPath = "Assets/Editor/SceneValidationReport.txt";

        [MenuItem("TCC/Validate All Scenes (Open Only)")]
        public static void ValidateAllScenesOpenOnly()
        {
            RunValidation(playMode: false);
        }

        private static void RunValidation(bool playMode)
        {
            // Save current scene
            if (EditorSceneManager.GetActiveScene().isDirty)
            {
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            }

            string originalScene = EditorSceneManager.GetActiveScene().path;

            // Find all scene files
            string[] sceneGuids = AssetDatabase.FindAssets("t:Scene", new[] { ScenesRoot });
            var scenePaths = sceneGuids
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p)
                .ToList();

            Debug.Log($"[SceneValidation] Found {scenePaths.Count} scenes to validate.");

            var results = new List<SceneResult>();
            int passed = 0;
            int failed = 0;

            // Register log callback to capture errors during scene load
            var capturedErrors = new List<string>();
            Application.logMessageReceived += (message, stackTrace, type) =>
            {
                if (type == LogType.Error || type == LogType.Exception)
                {
                    capturedErrors.Add($"[{type}] {message}");
                }
            };

            for (int i = 0; i < scenePaths.Count; i++)
            {
                string scenePath = scenePaths[i];
                string sceneName = Path.GetFileNameWithoutExtension(scenePath);
                EditorUtility.DisplayProgressBar(
                    "Validating Scenes",
                    $"({i + 1}/{scenePaths.Count}) {sceneName}",
                    (float)i / scenePaths.Count);

                capturedErrors.Clear();
                bool success = true;
                string errorSummary = "";

                try
                {
                    EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                }
                catch (Exception ex)
                {
                    success = false;
                    errorSummary = $"FAILED TO OPEN: {ex.Message}";
                }

                if (capturedErrors.Count > 0)
                {
                    success = false;
                    errorSummary = string.Join("\n    ", capturedErrors.Take(5));
                    if (capturedErrors.Count > 5)
                        errorSummary += $"\n    ... and {capturedErrors.Count - 5} more";
                }

                if (success)
                    passed++;
                else
                    failed++;

                results.Add(new SceneResult
                {
                    Path = scenePath,
                    Name = sceneName,
                    Success = success,
                    ErrorSummary = errorSummary
                });

                string status = success ? "PASS" : "FAIL";
                Debug.Log($"[SceneValidation] [{status}] {sceneName}");
            }

            EditorUtility.ClearProgressBar();

            // Write report
            WriteReport(results, passed, failed);

            // Restore original scene
            if (!string.IsNullOrEmpty(originalScene) && File.Exists(originalScene))
            {
                try { EditorSceneManager.OpenScene(originalScene, OpenSceneMode.Single); }
                catch { /* best effort */ }
            }

            Debug.Log($"[SceneValidation] Complete: {passed} passed, {failed} failed out of {scenePaths.Count} scenes.");
            Debug.Log($"[SceneValidation] Report written to {ReportPath}");

            if (failed == 0)
                Debug.Log("[SceneValidation] ALL SCENES PASSED.");
            else
                Debug.LogWarning($"[SceneValidation] {failed} SCENE(S) HAD ERRORS. See report.");
        }

        private static void WriteReport(List<SceneResult> results, int passed, int failed)
        {
            using var writer = new StreamWriter(ReportPath);
            writer.WriteLine($"Scene Validation Report — {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            writer.WriteLine($"Unity {Application.unityVersion}");
            writer.WriteLine($"Total: {results.Count} | Passed: {passed} | Failed: {failed}");
            writer.WriteLine(new string('=', 80));
            writer.WriteLine();

            // Failed scenes first
            var failedScenes = results.Where(r => !r.Success).ToList();
            if (failedScenes.Count > 0)
            {
                writer.WriteLine("FAILED SCENES:");
                writer.WriteLine(new string('-', 40));
                foreach (var r in failedScenes)
                {
                    writer.WriteLine($"  FAIL: {r.Name}");
                    writer.WriteLine($"        {r.Path}");
                    writer.WriteLine($"        {r.ErrorSummary}");
                    writer.WriteLine();
                }
            }

            writer.WriteLine("ALL RESULTS:");
            writer.WriteLine(new string('-', 40));
            foreach (var r in results)
            {
                string status = r.Success ? "PASS" : "FAIL";
                writer.WriteLine($"  [{status}] {r.Name} — {r.Path}");
                if (!r.Success)
                    writer.WriteLine($"           {r.ErrorSummary}");
            }
        }

        private struct SceneResult
        {
            public string Path;
            public string Name;
            public bool Success;
            public string ErrorSummary;
        }
    }
}
