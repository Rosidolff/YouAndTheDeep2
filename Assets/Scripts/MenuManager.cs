using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Loads the menu scenes and the levels from the menu buttons, and saves the selected submarine.
/// </summary>
public class MenuManager : MonoBehaviour
{

    [SerializeField] private int lastLevel = 3; // Number of the last level of the game

    /// <summary>
    /// Load the highest level reached when the Play button is clicked. It starts from the beginning
    /// of that level: between games only the level is saved, not the checkpoint inside it.
    /// </summary>
    public void PlayGame()
    {
        Checkpoint.ClearCheckpoint();
        ScoreManager.ResetTotalScore();

        // After the last level UnlockedLevel is one more than the levels there are, so keep it in range
        int level = Mathf.Min(PlayerPrefs.GetInt("UnlockedLevel", 1), lastLevel);
        SceneManager.LoadScene($"Level{level}");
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
        SceneManager.LoadScene("Menu");        
    }

    /// <summary>
    /// Load the character selection scene when the Select Character button is clicked
    /// </summary>
    public void GoToSelectCharacter()
    {        
        SceneManager.LoadScene("SelectCharacter");
    }

    /// <summary>
    /// Load the credits scene when the Credits button is clicked
    /// </summary>
    public void GoToCredits()
    {
        SceneManager.LoadScene("Credits");
    }

    /// <summary>
    /// Load the level selection scene when the Select Level button is clicked
    /// </summary>
    public void GoToSelectLevel()
    {
        SceneManager.LoadScene("SelectLevel");
    }

    /// <summary>
    /// Load the specified level scene when the Select Level button is clicked
    /// </summary>
    /// <param name="level"></param>
    public void GoToLevel(int level)
    {
        Checkpoint.ClearCheckpoint();
        ScoreManager.ResetTotalScore();
        SceneManager.LoadScene($"Level{level}");
    }


    /// <summary>
    /// Store the selected character index in PlayerPrefs
    /// </summary>
    /// <param name="characterIndex"></param>
    public void SelectCharacter(int characterIndex)
    {        
        PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
        PlayerPrefs.Save();
        
        SceneManager.LoadScene("Menu");
    }


}
