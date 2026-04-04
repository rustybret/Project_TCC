using System.Collections.Generic;
using System.IO;
using System.Linq;
using TCC.Demo;
using Unity.SceneManagement;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

public static class DemoSceneNavigatorSetup
{
    private const string GroupName = "DemoSceneNavigation";
    private const string RegistryAssetPath = "Assets/TCC/Contents/Resources/TCC/DemoSceneNavigationRegistry.asset";

    [MenuItem("Tools/Setup Demo Scene Navigator")]
    public static void SetupAllScenes()
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogError("Addressables settings were not found. Demo scene navigation setup requires Addressables to be configured.");
            return;
        }

        EnsureFolder("Assets/TCC/Contents/Resources");
        EnsureFolder("Assets/TCC/Contents/Resources/TCC");

        var sceneInfos = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/TCC/Scenes" })
            .Select(guid =>
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                return new SceneInfo(guid, path, Path.GetFileNameWithoutExtension(path));
            })
            .Where(info => info.SceneName.StartsWith("UC-") && !info.ScenePath.Contains("/Data_"))
            .OrderBy(info => info.ScenePath, System.StringComparer.Ordinal)
            .ToList();

        var registry = LoadOrCreateRegistry();
        registry.SetEntries(sceneInfos
            .Select(info => new DemoSceneNavigationRegistry.Entry(
                info.SceneName,
                info.ScenePath,
                new AssetReferenceScene(info.Guid)))
            .ToList());

        var group = settings.FindGroup(GroupName) ?? settings.CreateGroup(
            GroupName,
            false,
            false,
            true,
            null,
            typeof(BundledAssetGroupSchema),
            typeof(ContentUpdateGroupSchema));

        var validGuids = new HashSet<string>(sceneInfos.Select(info => info.Guid));
        foreach (var entry in group.entries.ToList())
        {
            if (!validGuids.Contains(entry.guid))
            {
                settings.RemoveAssetEntry(entry.guid, false);
            }
        }

        foreach (var info in sceneInfos)
        {
            var entry = settings.CreateOrMoveEntry(info.Guid, group, false, false);
            entry.address = info.SceneName;
        }

        EditorUtility.SetDirty(registry);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"Configured demo scene navigation for {sceneInfos.Count} root demo scenes.");
    }

    private static DemoSceneNavigationRegistry LoadOrCreateRegistry()
    {
        var registry = AssetDatabase.LoadAssetAtPath<DemoSceneNavigationRegistry>(RegistryAssetPath);
        if (registry != null)
        {
            return registry;
        }

        registry = ScriptableObject.CreateInstance<DemoSceneNavigationRegistry>();
        AssetDatabase.CreateAsset(registry, RegistryAssetPath);
        return registry;
    }

    private static void EnsureFolder(string assetPath)
    {
        if (AssetDatabase.IsValidFolder(assetPath))
        {
            return;
        }

        var parent = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
        var folderName = Path.GetFileName(assetPath);
        if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(folderName))
        {
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }

    private readonly struct SceneInfo
    {
        public string Guid { get; }
        public string ScenePath { get; }
        public string SceneName { get; }

        public SceneInfo(string guid, string scenePath, string sceneName)
        {
            Guid = guid;
            ScenePath = scenePath;
            SceneName = sceneName;
        }
    }
}
