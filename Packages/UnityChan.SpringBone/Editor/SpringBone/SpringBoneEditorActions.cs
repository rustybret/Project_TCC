using UTJ.GameObjectExtensions;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UTJ
{
    public static class SpringBoneEditorActions
    {
        public static void ShowSpringBoneWindow()
        {
            SpringBoneWindow.ShowWindow();
        }

        public static void AssignSpringBonesRecursively()
        {
            if (Application.isPlaying)
            {
                Debug.LogError(SpringBoneEditorLocalization.T("再生モードを止めてください。", "Please exit Play Mode first."));
                return;
            }

            if (Selection.gameObjects.Length < 1)
            {
                Debug.LogError(SpringBoneEditorLocalization.T("一つ以上のオブジェクトを選択してください。", "Please select one or more objects."));
                return;
            }

            var springManagers = new HashSet<SpringManager>();
            foreach (var gameObject in Selection.gameObjects)
            {
                SpringBoneSetup.AssignSpringBonesRecursively(gameObject.transform);
                var manager = gameObject.GetComponentInParent<SpringManager>();
                if (manager != null)
                {
                    springManagers.Add(manager);
                }
            }

            foreach (var manager in springManagers)
            {
                SpringBoneSetup.FindAndAssignSpringBones(manager, true);
            }

            AssetDatabase.Refresh();
        }

        public static void CreatePivotForSpringBones()
        {
            if (Application.isPlaying)
            {
                Debug.LogError(SpringBoneEditorLocalization.T("再生モードを止めてください。", "Please exit Play Mode first."));
                return;
            }

            if (Selection.gameObjects.Length < 1)
            {
                Debug.LogError(SpringBoneEditorLocalization.T("一つ以上のオブジェクトを選択してください。", "Please select one or more objects."));
                return;
            }

            var selectedSpringBones = Selection.gameObjects
                .Select(gameObject => gameObject.GetComponent<SpringBone>())
                .Where(bone => bone != null);
            foreach (var springBone in selectedSpringBones)
            {
                SpringBoneSetup.CreateSpringPivotNode(springBone);
            }
        }

        public static void AddToOrUpdateSpringManagerInSelection()
        {
            if (Application.isPlaying)
            {
                Debug.LogError(SpringBoneEditorLocalization.T("再生モードを止めてください。", "Please exit Play Mode first."));
                return;
            }

            if (Selection.gameObjects.Length <= 0)
            {
                Debug.LogError(SpringBoneEditorLocalization.T("一つ以上のオブジェクトを選択してください。", "Please select one or more objects."));
                return;
            }

            foreach (var gameObject in Selection.gameObjects)
            {
                var manager = gameObject.GetComponent<SpringManager>();
                if (manager == null) { manager = gameObject.AddComponent<SpringManager>(); }
                SpringBoneSetup.FindAndAssignSpringBones(manager, true);
            }
        }

        public static void SelectChildSpringBones()
        {
            var springBoneObjects = Selection.gameObjects
                .SelectMany(gameObject => gameObject.GetComponentsInChildren<SpringBone>(true))
                .Select(bone => bone.gameObject)
                .Distinct()
                .ToArray();
            Selection.objects = springBoneObjects;
        }

        public static void DeleteSpringBonesAndManagers()
        {
            if (Application.isPlaying)
            {
                Debug.LogError(SpringBoneEditorLocalization.T("再生モードを止めてください。", "Please exit Play Mode first."));
                return;
            }

            if (Selection.gameObjects.Length != 1)
            {
                Debug.LogError(SpringBoneEditorLocalization.T("一つだけのルートオブジェクトを選択してください", "Please select exactly one root object."));
                return;
            }

            var rootObject = Selection.gameObjects.First();
            var queryMessage = SpringBoneEditorLocalization.Format(
                "本当にこのオブジェクトとその子供に入っている全ての\nスプリングボーンとスプリングマネージャーを削除しますか？\n\n{0}",
                "Delete all SpringBones and SpringManagers on this object and its children?\n\n{0}",
                rootObject.name);
            if (EditorUtility.DisplayDialog(
                SpringBoneEditorLocalization.T("スプリングボーンとマネージャーを削除", "Delete SpringBones And Managers"), queryMessage, SpringBoneEditorLocalization.T("削除", "Delete"), SpringBoneEditorLocalization.T("キャンセル", "Cancel")))
            {
                SpringBoneSetup.DestroySpringManagersAndBones(rootObject);
                AssetDatabase.Refresh();
            }
        }

        public static void DeleteSelectedBones()
        {
            var springBonesToDelete = GameObjectUtil.FindComponentsOfType<SpringBone>()
                .Where(bone => Selection.gameObjects.Contains(bone.gameObject))
                .ToArray();
            var springManagersToUpdate = GameObjectUtil.FindComponentsOfType<SpringManager>()
                .Where(manager => manager.springBones.Any(bone => springBonesToDelete.Contains(bone)))
                .ToArray();
            Undo.RecordObjects(springManagersToUpdate, "Delete selected bones");
            foreach (var boneToDelete in springBonesToDelete)
            {
                Undo.DestroyObjectImmediate(boneToDelete);
            }
            foreach (var manager in springManagersToUpdate)
            {
                manager.FindSpringBones(true);
            }
        }

        public static void PromptToUpdateSpringBonesFromList()
        {
            if (Application.isPlaying)
            {
                Debug.LogError(SpringBoneEditorLocalization.T("再生中に更新できません", "Cannot update while in Play Mode."));
                return;
            }

            var selectedSpringManagers = Selection.gameObjects
                .Select(gameObject => gameObject.GetComponent<SpringManager>())
                .Where(manager => manager != null)
                .ToArray();
            if (!selectedSpringManagers.Any())
            {
                selectedSpringManagers = GameObjectUtil.FindComponentsOfType<SpringManager>().ToArray();
            }

            if (selectedSpringManagers.Count() != 1)
            {
                Debug.LogError(SpringBoneEditorLocalization.T("一つだけのSpringManagerを選択してください", "Please select exactly one SpringManager."));
                return;
            }

            var springManager = selectedSpringManagers.First();
            var queryMessage = SpringBoneEditorLocalization.Format(
                "ボーンリストから揺れものボーンを更新しますか？\n\nリストにないSpringBone情報は削除され、\nモデルにないSpringBone情報は追加されます。\n\nSpringManager: {0}",
                "Update dynamic bones from the bone list?\n\nSpringBone entries not in the list will be removed,\nand SpringBone entries missing from the model will be added.\n\nSpringManager: {0}",
                springManager.name);
            if (EditorUtility.DisplayDialog(SpringBoneEditorLocalization.T("ボーンリストから更新", "Update From Bone List"), queryMessage, SpringBoneEditorLocalization.T("更新", "Update"), SpringBoneEditorLocalization.T("キャンセル", "Cancel")))
            {
                AutoSpringBoneSetup.UpdateSpringManagerFromBoneList(springManager);
            }
        }
    }
}
