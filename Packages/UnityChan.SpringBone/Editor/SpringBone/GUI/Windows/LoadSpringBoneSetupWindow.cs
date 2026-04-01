using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UTJ
{
    public class LoadSpringBoneSetupWindow : EditorWindow
    {
        public static void ShowWindow()
        {
            var editorWindow = GetWindow<LoadSpringBoneSetupWindow>();
            if (editorWindow != null)
            {
                editorWindow.titleContent = SpringBoneEditorLocalization.Content("スプリングボーンセットアップを読み込む", "Load SpringBone Setup");
                editorWindow.SelectObjectsFromSelection();
            }
        }

        public static T DoObjectPicker<T>
        (
            string label,
            T currentObject,
            int uiWidth,
            int uiHeight,
            ref int yPos
        ) where T : UnityEngine.Object
        {
            var uiRect = new Rect(UISpacing, yPos, LabelWidth, uiHeight);
            GUI.Label(uiRect, label, SpringBoneGUIStyles.LabelStyle);
            uiRect.x = LabelWidth + UISpacing;
            uiRect.width = uiWidth - uiRect.x + UISpacing;
            yPos += uiHeight + UISpacing;
            return EditorGUI.ObjectField(uiRect, currentObject, typeof(T), true) as T;
        }

        // private

        private const int UIRowHeight = 24;
        private const int UISpacing = 8;
        private const int LabelWidth = 200;

        private GameObject springBoneRoot;
        private DynamicsSetup.ImportSettings importSettings;

        private void SelectObjectsFromSelection()
        {
            springBoneRoot = null;
            if (Selection.objects.Length > 0)
            {
                springBoneRoot = Selection.objects[0] as GameObject;
            }

            if (springBoneRoot == null)
            {
                var characterRootComponentTypes = new System.Type[] {
                    typeof(SpringManager),
                    typeof(Animation),
                    typeof(Animator)
                };
                springBoneRoot = characterRootComponentTypes
                    .Select(type => FindAnyObjectByType(type) as Component)
                    .Where(component => component != null)
                    .Select(component => component.gameObject)
                    .FirstOrDefault();
            }
        }

        private void ShowImportSettingsUI(ref Rect uiRect)
        {
            if (importSettings == null)
            {
                importSettings = new DynamicsSetup.ImportSettings();
            }

            GUI.Label(uiRect, SpringBoneEditorLocalization.T("読み込み設定", "Import Settings"), SpringBoneGUIStyles.HeaderLabelStyle);
            uiRect.y += uiRect.height;
            importSettings.ImportSpringBones = GUI.Toggle(uiRect, importSettings.ImportSpringBones, SpringBoneEditorLocalization.T("スプリングボーン", "Spring Bones"), SpringBoneGUIStyles.ToggleStyle);
            uiRect.y += uiRect.height;
            importSettings.ImportCollision = GUI.Toggle(uiRect, importSettings.ImportCollision, SpringBoneEditorLocalization.T("コライダー", "Colliders"), SpringBoneGUIStyles.ToggleStyle);
            uiRect.y += uiRect.height;
        }

        private void OnGUI()
        {
            SpringBoneGUIStyles.ReacquireStyles();
            titleContent = SpringBoneEditorLocalization.Content("スプリングボーンセットアップを読み込む", "Load SpringBone Setup");

            const int ButtonHeight = 30;

            var uiWidth = (int)position.width - UISpacing * 2;
            var yPos = UISpacing;
            springBoneRoot = DoObjectPicker(SpringBoneEditorLocalization.T("スプリングボーンのルート", "SpringBone Root"), springBoneRoot, uiWidth, UIRowHeight, ref yPos);
            var buttonRect = new Rect(UISpacing, yPos, uiWidth, ButtonHeight);
            if (GUI.Button(buttonRect, SpringBoneEditorLocalization.T("選択からルートを取得", "Use Root From Selection"), SpringBoneGUIStyles.ButtonStyle))
            {
                SelectObjectsFromSelection();
            }
            yPos += ButtonHeight + UISpacing;
            buttonRect.y = yPos;

            ShowImportSettingsUI(ref buttonRect);

            string errorMessage;
            if (IsOkayToSetup(out errorMessage))
            {
                if (GUI.Button(buttonRect, SpringBoneEditorLocalization.T("CSVを読み込んでセットアップ", "Load CSV And Set Up"), SpringBoneGUIStyles.ButtonStyle))
                {
                    BrowseAndLoadSpringSetup();
                }
            }
            else
            {
                const int MessageHeight = 24;
                var uiRect = new Rect(UISpacing, buttonRect.y, uiWidth, MessageHeight);
                GUI.Label(uiRect, errorMessage, SpringBoneGUIStyles.HeaderLabelStyle);
            }
        }

        private bool IsOkayToSetup(out string errorMessage)
        {
            errorMessage = "";
            if (EditorApplication.isPlaying)
            {
                errorMessage = SpringBoneEditorLocalization.T("再生モードでセットアップしないでください。", "Do not run setup in Play Mode.");
                return false;
            }

            if (springBoneRoot == null)
            {
                errorMessage = SpringBoneEditorLocalization.T("スプリングボーンの親オブジェクトを指定してください。", "Please choose a SpringBone root object.");
                return false;
            }
            return true;
        }

        private static T FindHighestComponentInHierarchy<T>(GameObject startObject) where T : Component
        {
            T highestComponent = null;
            if (startObject != null)
            {
                var transform = startObject.transform;
                while (transform != null)
                {
                    var component = transform.GetComponent<T>();
                    if (component != null) { highestComponent = component; }
                    transform = transform.parent;
                }
            }
            return highestComponent;
        }

        private class BuildDynamicsAction : SpringBoneSetupErrorWindow.IConfirmAction
        {
            public BuildDynamicsAction
            (
                DynamicsSetup newSetup,
                string newPath,
                GameObject newSpringBoneRoot
            )
            {
                setup = newSetup;
                path = newPath;
                springBoneRoot = newSpringBoneRoot;
            }

            public void Perform()
            {
                setup.Build();
                AssetDatabase.Refresh();

                var resultFormat = SpringBoneEditorLocalization.T("セットアップ完了: {0}\nボーン数: {1} コライダー数: {2}", "Setup complete: {0}\nBones: {1} Colliders: {2}");
                var boneCount = springBoneRoot.GetComponentsInChildren<SpringBone>(true).Length;
                var colliderCount = SpringColliderSetup.GetColliderTypes()
                    .Sum(type => springBoneRoot.GetComponentsInChildren(type, true).Length);
                var resultMessage = string.Format(resultFormat, path, boneCount, colliderCount);
                Debug.Log(resultMessage);
            }

            private DynamicsSetup setup;
            private string path;
            private GameObject springBoneRoot;
        }

        private void BrowseAndLoadSpringSetup()
        {
            string checkErrorMessage;
            if (!IsOkayToSetup(out checkErrorMessage))
            {
                Debug.LogError(checkErrorMessage);
                return;
            }

            // var initialPath = "";
            var initialDirectory = ""; // System.IO.Path.GetDirectoryName(initialPath);
            var fileFilters = new string[] { SpringBoneEditorLocalization.T("CSVファイル", "CSV Files"), "csv", SpringBoneEditorLocalization.T("テキストファイル", "Text Files"), "txt" };
            var path = EditorUtility.OpenFilePanelWithFilters(
                SpringBoneEditorLocalization.T("スプリングボーンセットアップを読み込む", "Load SpringBone Setup"), initialDirectory, fileFilters);
            if (path.Length == 0) { return; }

            var sourceText = FileUtil.ReadAllText(path);
            if (string.IsNullOrEmpty(sourceText)) { return; }

            var parsedSetup = DynamicsSetup.ParseFromRecordText(springBoneRoot, springBoneRoot, sourceText, importSettings);
            if (parsedSetup.Setup != null)
            {
                var buildAction = new BuildDynamicsAction(parsedSetup.Setup, path, springBoneRoot);
                if (parsedSetup.HasErrors)
                {
                    SpringBoneSetupErrorWindow.ShowWindow(springBoneRoot, springBoneRoot, path, parsedSetup.Errors, buildAction);
                }
                else
                {
                    buildAction.Perform();
                }
            }
            else
            {
                var errorFormat = SpringBoneEditorLocalization.T(
                    "スプリングボーンセットアップが失敗しました。\n元データにエラーがあるか、もしくは\nキャラクターにデータが一致しません。\n詳しくはConsoleのログをご覧下さい。\n\nキャラクター: {0}\n\nパス: {1}",
                    "SpringBone setup failed.\nThe source data contains errors, or the data does not match the character.\nSee the Console for details.\n\nCharacter: {0}\n\nPath: {1}");
                var resultErrorMessage = string.Format(errorFormat, springBoneRoot.name, path);
                EditorUtility.DisplayDialog(SpringBoneEditorLocalization.T("スプリングボーンセットアップ", "SpringBone Setup"), resultErrorMessage, "OK");
                Debug.LogError(SpringBoneEditorLocalization.Format("スプリングボーンセットアップ失敗: {0}\n{1}", "SpringBone setup failed: {0}\n{1}", springBoneRoot.name, path));
            }
            Close();
        }
    }
}
