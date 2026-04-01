using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UTJ
{
    public class SpringBoneSetupErrorWindow : EditorWindow
    {
        public interface IConfirmAction
        {
            void Perform();
        }

        public static void ShowWindow
        (
            GameObject springBoneRoot,
            GameObject colliderRoot,
            string path, 
            IEnumerable<DynamicsSetup.ParseMessage> errors, 
            IConfirmAction onConfirm
        )
        {
            var window = GetWindow<SpringBoneSetupErrorWindow>();
            window.titleContent = SpringBoneEditorLocalization.Content("ダイナミクスセットアップ", "Dynamics Setup");
            window.springBoneRoot = springBoneRoot;
            window.colliderRoot = colliderRoot;
            window.filePath = path;
            window.onConfirmAction = onConfirm;
            window.errors = errors.ToArray();
        }

        // private

        private GameObject springBoneRoot;
        private GameObject colliderRoot;
        private string filePath;
        private IConfirmAction onConfirmAction;
        private DynamicsSetup.ParseMessage[] errors;
        private Vector2 scrollPosition;

        private void OnGUI()
        {
            titleContent = SpringBoneEditorLocalization.Content("ダイナミクスセットアップ", "Dynamics Setup");
            EditorGUILayout.Space();
            GUILayout.Label(SpringBoneEditorLocalization.T("ダイナミクスセットアップに一部エラーが出ているものがあります。正常なものだけ作成しますか？", "Some dynamics setup entries contain errors. Create only the valid entries?"));
            EditorGUILayout.Space();
            EditorGUILayout.ObjectField(SpringBoneEditorLocalization.T("スプリングボーンのルート", "SpringBone Root"), springBoneRoot, typeof(GameObject), true);
            EditorGUILayout.ObjectField(SpringBoneEditorLocalization.T("コライダーのルート", "Collider Root"), colliderRoot, typeof(GameObject), true);
            EditorGUILayout.TextField(SpringBoneEditorLocalization.T("パス", "Path"), filePath);
            EditorGUILayout.Space();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(SpringBoneEditorLocalization.T("作成", "Create")))
            {
                onConfirmAction.Perform();
                Close();
            }
            if (GUILayout.Button(SpringBoneEditorLocalization.T("キャンセル", "Cancel"))) { Close(); }
            GUILayout.EndHorizontal();
            EditorGUILayout.Space();

            GUILayout.Label(SpringBoneEditorLocalization.T("エラー", "Errors"));
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);
            foreach (var error in errors)
            {
                var errorString = error.Message;
                if (!string.IsNullOrEmpty(error.SourceLine))
                {
                    errorString += "\n" + error.SourceLine;
                }
                GUILayout.Label(errorString);
            }
            GUILayout.EndScrollView();
        }
    }
}
