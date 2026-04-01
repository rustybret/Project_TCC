using NUnit.Framework;
using UnityEditor;
using UTJ;

public class SpringBoneEditorLocalizationTests
{
    private SpringBoneEditorLanguage previousLanguage;
    private bool hadPreviousLanguage;

    [SetUp]
    public void SetUp()
    {
        hadPreviousLanguage = EditorPrefs.HasKey(SpringBoneEditorLocalization.LanguagePrefKey);
        previousLanguage = SpringBoneEditorLocalization.CurrentLanguage;
    }

    [TearDown]
    public void TearDown()
    {
        if (hadPreviousLanguage)
        {
            SpringBoneEditorLocalization.CurrentLanguage = previousLanguage;
        }
        else
        {
            EditorPrefs.DeleteKey(SpringBoneEditorLocalization.LanguagePrefKey);
        }
    }

    [Test]
    public void CurrentLanguage_UsesEnglish_WhenPreferenceIsUnset()
    {
        EditorPrefs.DeleteKey(SpringBoneEditorLocalization.LanguagePrefKey);

        Assert.That(SpringBoneEditorLocalization.CurrentLanguage, Is.EqualTo(SpringBoneEditorLanguage.English));
    }

    [Test]
    public void Tr_UsesJapanese_WhenLanguageIsJapanese()
    {
        SpringBoneEditorLocalization.CurrentLanguage = SpringBoneEditorLanguage.Japanese;

        Assert.That(SpringBoneEditorLocalization.T("日本語", "English"), Is.EqualTo("日本語"));
    }

    [Test]
    public void Tr_UsesEnglish_WhenLanguageIsEnglish()
    {
        SpringBoneEditorLocalization.CurrentLanguage = SpringBoneEditorLanguage.English;

        Assert.That(SpringBoneEditorLocalization.T("日本語", "English"), Is.EqualTo("English"));
    }
}
