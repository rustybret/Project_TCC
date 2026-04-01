using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UTJ
{
    public class SaveSpringBoneSetupWindow : EditorWindow
    {
        public static void ShowWindow()
        {
            var editorWindow = GetWindow<SaveSpringBoneSetupWindow>();
            if (editorWindow != null)
            {
                editorWindow.titleContent = SpringBoneEditorLocalization.Content("スプリングボーンセットアップを保存", "Save SpringBone Setup");
                editorWindow.SelectObjectsFromSelection();
            }
        }

        // private

        private GameObject springBoneRoot;
        private SpringBoneSerialization.ExportSettings exportSettings;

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

        private void ShowExportSettingsUI(ref Rect uiRect)
        {
            if (exportSettings == null)
            {
                exportSettings = new SpringBoneSerialization.ExportSettings();
            }

            GUI.Label(uiRect, SpringBoneEditorLocalization.T("書き出し設定", "Export Settings"), SpringBoneGUIStyles.HeaderLabelStyle);
            uiRect.y += uiRect.height;
            exportSettings.ExportSpringBones = GUI.Toggle(uiRect, exportSettings.ExportSpringBones, SpringBoneEditorLocalization.T("スプリングボーン", "Spring Bones"), SpringBoneGUIStyles.ToggleStyle);
            uiRect.y += uiRect.height;
            exportSettings.ExportCollision = GUI.Toggle(uiRect, exportSettings.ExportCollision, SpringBoneEditorLocalization.T("コライダー", "Colliders"), SpringBoneGUIStyles.ToggleStyle);
            uiRect.y += uiRect.height;
        }

        private void OnGUI()
        {
            SpringBoneGUIStyles.ReacquireStyles();
            titleContent = SpringBoneEditorLocalization.Content("スプリングボーンセットアップを保存", "Save SpringBone Setup");

            const int ButtonHeight = 30;
            const int UISpacing = 8;
            const int UIRowHeight = 24;

            var uiWidth = (int)position.width - UISpacing * 2;
            var yPos = UISpacing;

            springBoneRoot = LoadSpringBoneSetupWindow.DoObjectPicker(
                SpringBoneEditorLocalization.T("スプリングボーンのルート", "SpringBone Root"), springBoneRoot, uiWidth, UIRowHeight, ref yPos);
            var buttonRect = new Rect(UISpacing, yPos, uiWidth, ButtonHeight);
            if (GUI.Button(buttonRect, SpringBoneEditorLocalization.T("選択からルートを取得", "Use Root From Selection"), SpringBoneGUIStyles.ButtonStyle))
            {
                SelectObjectsFromSelection();
            }
            yPos += ButtonHeight + UISpacing;
            buttonRect.y = yPos;

            ShowExportSettingsUI(ref buttonRect);
            if (springBoneRoot != null)
            {
                if (GUI.Button(buttonRect, SpringBoneEditorLocalization.T("CSVを保存", "Save CSV"), SpringBoneGUIStyles.ButtonStyle))
                {
                    BrowseAndSaveSpringSetup();
                }
            }
        }

        private void BrowseAndSaveSpringSetup()
        {
            if (springBoneRoot == null) { return; }

            var initialFileName = springBoneRoot.name + "_Dynamics.csv";

            var path = EditorUtility.SaveFilePanel(
                SpringBoneEditorLocalization.T("スプリングボーンセットアップを保存", "Save SpringBone Setup"), "", initialFileName, "csv");
            if (path.Length == 0) { return; }

            if (System.IO.File.Exists(path))
            {
                var overwriteMessage = SpringBoneEditorLocalization.Format("ファイルは既に存在します。上書きしますか？\n\n{0}", "The file already exists. Overwrite it?\n\n{0}", path);
                if (!EditorUtility.DisplayDialog(SpringBoneEditorLocalization.T("スプリングボーン保存", "Save SpringBone"), overwriteMessage, SpringBoneEditorLocalization.T("上書き", "Overwrite"), SpringBoneEditorLocalization.T("キャンセル", "Cancel")))
                {
                    return;
                }
            }

            var sourceText = SpringBoneSerialization.BuildDynamicsSetupString(springBoneRoot, exportSettings);
            if (FileUtil.WriteAllText(path, sourceText))
            {
                AssetDatabase.Refresh();
                Debug.Log(SpringBoneEditorLocalization.Format("保存しました: {0}", "Saved: {0}", path));
            }
        }
    }
}
