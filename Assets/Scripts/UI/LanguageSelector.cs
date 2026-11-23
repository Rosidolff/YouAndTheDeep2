using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;

/// <summary>
/// "Language" row of the settings panels: the arrows go through the languages of the game (English and
/// Spanish) and every localized text changes at once. The choice is saved in PlayerPrefs, so the game
/// opens in the same language next time.
/// </summary>
public class LanguageSelector : MonoBehaviour
{
    [SerializeField] private TMP_Text valueText; // Shows the language in use, between the two arrows

    IEnumerator Start()
    {
        // The languages load in the background when the game starts
        yield return LocalizationSettings.InitializationOperation;
        ShowLanguage();
    }

    /// <summary>Right arrow.</summary>
    public void NextLanguage()
    {
        ChangeLanguage(1);
    }

    /// <summary>Left arrow.</summary>
    public void PreviousLanguage()
    {
        ChangeLanguage(-1);
    }

    private void ChangeLanguage(int step)
    {
        var locales = LocalizationSettings.AvailableLocales.Locales;
        if (locales.Count == 0) return;

        int index = locales.IndexOf(LocalizationSettings.SelectedLocale);
        index = (index + step + locales.Count) % locales.Count;

        LocalizationSettings.SelectedLocale = locales[index];
        PlayerPrefs.SetString(GameKeys.SelectedLanguage, locales[index].Identifier.Code);
        PlayerPrefs.Save();
        ShowLanguage();
    }

    private void ShowLanguage()
    {
        var locale = LocalizationSettings.SelectedLocale;
        if (locale != null) valueText.text = locale.LocaleName;
    }
}
