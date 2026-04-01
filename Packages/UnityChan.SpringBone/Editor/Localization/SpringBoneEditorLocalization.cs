using System;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace UTJ
{
    public enum SpringBoneEditorLanguage
    {
        Japanese = 0,
        English = 1,
    }

    public static class SpringBoneEditorLocalization
    {
        public const string LanguagePrefKey = "UTJ.SpringBone.Editor.Language";

        public static event Action LanguageChanged;

        public static SpringBoneEditorLanguage CurrentLanguage
        {
            get => (SpringBoneEditorLanguage)EditorPrefs.GetInt(LanguagePrefKey, (int)SpringBoneEditorLanguage.English);
            set
            {
                if (CurrentLanguage == value)
                {
                    return;
                }

                EditorPrefs.SetInt(LanguagePrefKey, (int)value);
                LanguageChanged?.Invoke();
                InternalEditorUtility.RepaintAllViews();
            }
        }

        public static string T(string japanese, string english)
        {
            return CurrentLanguage == SpringBoneEditorLanguage.English ? english : japanese;
        }

        public static string Format(string japanese, string english, params object[] args)
        {
            return string.Format(T(japanese, english), args);
        }

        public static GUIContent Content(string japanese, string english)
        {
            return new GUIContent(T(japanese, english));
        }

        [SettingsProvider]
        public static SettingsProvider CreateSettingsProvider()
        {
            return new SettingsProvider("Preferences/UTJ/SpringBone Localization", SettingsScope.User)
            {
                label = "SpringBone Localization",
                guiHandler = _ =>
                {
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("SpringBone Editor Language", EditorStyles.boldLabel);

                    var language = CurrentLanguage;
                    var newLanguage = (SpringBoneEditorLanguage)EditorGUILayout.EnumPopup("Language", language);
                    if (newLanguage != language)
                    {
                        CurrentLanguage = newLanguage;
                    }

                    EditorGUILayout.HelpBox(
                        "This setting changes code-driven SpringBone editor UI. Serialized graph notes are localized as static content.",
                        MessageType.Info);
                },
                keywords = new System.Collections.Generic.HashSet<string>(new[]
                {
                    "SpringBone",
                    "Localization",
                    "Language",
                    "Japanese",
                    "English",
                })
            };
        }
    }
}
