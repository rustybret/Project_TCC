using System;
using System.Collections.Generic;
using Unity.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TCC.Demo
{
    [CreateAssetMenu(menuName = "TCC/Demo Scene Navigation Registry", fileName = "DemoSceneNavigationRegistry")]
    public sealed class DemoSceneNavigationRegistry : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            [SerializeField] private string _sceneName;
            [SerializeField] private string _scenePath;
            [SerializeField] private AssetReferenceScene _sceneReference;

            public string SceneName => _sceneName;
            public string ScenePath => _scenePath;
            public AssetReferenceScene SceneReference => _sceneReference;

            public Entry(string sceneName, string scenePath, AssetReferenceScene sceneReference)
            {
                _sceneName = sceneName;
                _scenePath = scenePath;
                _sceneReference = sceneReference;
            }

            public bool Matches(Scene scene)
            {
                if (!string.IsNullOrEmpty(scene.path) && string.Equals(scene.path, _scenePath, StringComparison.Ordinal))
                {
                    return true;
                }

                return string.Equals(scene.name, _sceneName, StringComparison.Ordinal);
            }
        }

        [SerializeField] private List<Entry> _entries = new();

        public bool Contains(Scene scene)
        {
            return GetIndex(scene) >= 0;
        }

        public bool TryGetAdjacent(Scene scene, int direction, out Entry entry)
        {
            entry = default;
            if (_entries.Count == 0)
            {
                return false;
            }

            var index = GetIndex(scene);
            if (index < 0)
            {
                return false;
            }

            var wrappedIndex = Wrap(index + direction, _entries.Count);
            entry = _entries[wrappedIndex];
            return true;
        }

        private int GetIndex(Scene scene)
        {
            for (var i = 0; i < _entries.Count; i++)
            {
                if (_entries[i].Matches(scene))
                {
                    return i;
                }
            }

            return -1;
        }

        private static int Wrap(int value, int count)
        {
            if (count <= 0)
            {
                return 0;
            }

            var wrapped = value % count;
            return wrapped < 0 ? wrapped + count : wrapped;
        }

        public void SetEntries(List<Entry> entries)
        {
            _entries = entries;
        }
    }
}
