/// <summary>
/// Scene names and PlayerPrefs keys used by more than one script, written once so a typo can't break
/// a scene change or a saved value without warning.
/// </summary>
public static class GameKeys
{
    // Scenes (they must match the names in Build Profiles)
    public const string MenuScene = "Menu";
    public const string SelectLevelScene = "SelectLevel";
    public const string SelectCharacterScene = "SelectCharacter";
    public const string CreditsScene = "Credits";

    public static string LevelScene(int level) => "Level" + level;

    // PlayerPrefs keys
    public const string UnlockedLevel = "UnlockedLevel";
    public const string SelectedCharacter = "SelectedCharacter";
    public const string MasterVolume = "MasterVolume";
    public const string MusicVolume = "MusicVolume";
    public const string SFXVolume = "SFXVolume";
    public const string SelectedLanguage = "SelectedLanguage"; // Also read by the Localization settings at start

    public static string HighScore(int level) => "HighScore_Level" + level;
}
