using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// End of a level. When the submarine reaches it, the resources it kept are turned into the level score,
/// the next level is unlocked and loaded, and the last level goes back to the menu.
/// </summary>
public class FinishLine : MonoBehaviour
{
    [SerializeField] private int currentLevel = 1; // Number of this level
    [SerializeField] private int lastLevel = 3; // Number of the last level of the game

    [SerializeField] private float reloadDelay = 4f; // Delay before loading the next scene
    [SerializeField] private ParticleSystem finishEffect; // Particle effect to play when the player crosses the finish line

    ScoreManager scoreManager;
    bool finished;

    void Start()
    {
        // The finish line is a prefab, so it finds the score panel of the scene instead of keeping a reference
        scoreManager = FindAnyObjectByType<ScoreManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !finished)
        {
            finished = true;
            Debug.Log("Player has crossed the finish line!");
            finishEffect.Play(); // Play the finish effect particles

            other.GetComponent<PlayerMovement>().enabled = false;
            scoreManager.ShowLevelScore(other.gameObject, currentLevel);
            Checkpoint.ClearCheckpoint(); // The next level starts from the beginning

            Invoke(nameof(NextLevel), reloadDelay); // Load the next level after the specified delay
        }
    }

    void NextLevel()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (currentLevel + 1 > unlockedLevel)
        {
            PlayerPrefs.SetInt("UnlockedLevel", currentLevel + 1); // Unlock the next level
        }
        PlayerPrefs.Save();

        if (currentLevel >= lastLevel) // If the player has completed the last level, go back to the main menu
        {
            SceneManager.LoadScene("Credits");
        }
        else
        {
            SceneManager.LoadScene($"Level{currentLevel + 1}"); // Load the next level
        }
    }
}
