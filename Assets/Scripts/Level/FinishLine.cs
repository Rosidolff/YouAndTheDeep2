using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// End of a level. When the submarine reaches it, a victory sound plays, nothing can hurt it any more,
/// the resources it kept are turned into the level score and the next level is unlocked. After a moment
/// the next level loads, and the last level goes to the credits.
/// </summary>
public class FinishLine : MonoBehaviour
{
    [SerializeField] private int currentLevel = 1; // Number of this level
    [SerializeField] private int lastLevel = 3; // Number of the last level of the game

    [SerializeField] private float reloadDelay = 4f; // Delay before loading the next scene
    [SerializeField] private ParticleSystem finishEffect; // Particle effect to play when the player crosses the finish line
    [SerializeField] private AudioClip victoryAudioClip;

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
            other.GetComponent<PlayerHealth>().MakeInvulnerable();
            other.GetComponent<AudioSource>().PlayOneShot(victoryAudioClip);
            scoreManager.ShowLevelScore(currentLevel);
            Checkpoint.ClearCheckpoint(); // The next level starts from the beginning
            UnlockNextLevel(); // Saved now, so it counts even if the game is closed on the score screen

            Invoke(nameof(NextLevel), reloadDelay); // Load the next level after the specified delay
        }
    }

    void UnlockNextLevel()
    {
        int unlockedLevel = PlayerPrefs.GetInt(GameKeys.UnlockedLevel, 1);

        if (currentLevel + 1 > unlockedLevel)
        {
            PlayerPrefs.SetInt(GameKeys.UnlockedLevel, currentLevel + 1); // Unlock the next level
        }
        PlayerPrefs.Save();
    }

    void NextLevel()
    {
        if (currentLevel >= lastLevel) // If the player has completed the last level, go back to the main menu
        {
            SceneManager.LoadScene(GameKeys.CreditsScene);
        }
        else
        {
            SceneManager.LoadScene(GameKeys.LevelScene(currentLevel + 1)); // Load the next level
        }
    }
}
