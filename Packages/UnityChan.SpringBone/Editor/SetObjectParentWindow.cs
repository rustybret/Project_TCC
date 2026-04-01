using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UTJ
{
    public class SetObjectParentWindow : EditorWindow
    {
        private const string MenuItemPath = "UTJ/Set Parent/Open Window";

        [MenuItem(MenuItemPath)]
        public static void ShowWindow()
        {
            var window = GetWindow<SetObjectParentWindow>();
            window.titleContent = SpringBoneEditorLocalization.Content("親子付け", "Set Parent");
        }

        // private

        private Transform newParent;

        private void ReparentSelectedObjects()
        {
            var newChildren = Selection.gameObjects
                .Where(item => item.transform != newParent)
                .Select(gameObject => gameObject.transform)
                .ToArray();
            foreach (var child in newChildren)
            {
                Undo.SetTransformParent(child, newParent, "Set Parent");
            }
        }

        private void OnGUI()
        {
            titleContent = SpringBoneEditorLocalization.Content("親子付け", "Set Parent");
            EditorGUILayout.Space();
            newParent = EditorGUILayout.ObjectField(SpringBoneEditorLocalization.T("新しい親", "New Parent"), newParent, typeof(Transform), true) as Transform;
            EditorGUILayout.Space();
            if (GUILayout.Button(SpringBoneEditorLocalization.T("親子付け", "Set Parent")))
            {
                ReparentSelectedObjects();
            }
        }
   }
}
