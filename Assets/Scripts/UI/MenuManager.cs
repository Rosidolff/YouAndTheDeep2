using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Loads the menu scenes and the levels from the menu buttons, and saves the selected submarine.
/// </summary>
public class MenuManager : MonoBehaviour
{
    /// <summary>
    /// Start a new game from the first level when the Play button is clicked. The levels already
    /// reached can be chosen in the level selection.
    /// </summary>
    public void PlayGame()
    {
        GoToLevel(1);
    }

    /// <summary>
    /// Quit the application when the Quit button is clicked
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
    }

    /// <summary>
    /// Load the main menu scene when the Menu button is clicked
    /// </summary>
    public void GoToMenu()
    {
        SceneManager.LoadScene(GameKeys.MenuScene);
    }

    /// <summary>
    /// Load the character selection scene when the Select Character button is clicked
    /// </summary>
    public void GoToSelectCharacter()
    {
        SceneManager.LoadScene(GameKeys.SelectCharacterScene);
    }

    /// <summary>
    /// Load the credits scene when the Credits button is clicked
    /// </summary>
    public void GoToCredits()
    {
        SceneManager.LoadScene(GameKeys.CreditsScene);
    }

    /// <summary>
    /// Load the level selection scene when the Select Level button is clicked
    /// </summary>
    public void GoToSelectLevel()
    {
        SceneManager.LoadScene(GameKeys.SelectLevelScene);
    }

    /// <summary>
    /// Load the specified level scene when the Select Level button is clicked
    /// </summary>
    /// <param name="level"></param>
    public void GoToLevel(int level)
    {
        Checkpoint.ClearCheckpoint();
        ScoreManager.ResetTotalScore();
        SceneManager.LoadScene(GameKeys.LevelScene(level));
    }

    /// <summary>
    /// Store the selected character index in PlayerPrefs
    /// </summary>
    /// <param name="characterIndex"></param>
    public void SelectCharacter(int characterIndex)
    {
        PlayerPrefs.SetInt(GameKeys.SelectedCharacter, characterIndex);
        PlayerPrefs.Save();

        SceneManager.LoadScene(GameKeys.MenuScene);
    }
}
