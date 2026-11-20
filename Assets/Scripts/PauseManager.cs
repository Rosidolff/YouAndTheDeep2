using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Pauses the game with the Escape key: time stops and the pause panel opens, with buttons to resume,
/// change the volume or go back to the menu. Both panels are saved hidden in the scene.
/// </summary>
public class PauseManager : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction pause;

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;

    bool isPaused;

    void OnEnable()
    {
        pause.Enable();
    }

    void OnDisable()
    {
        pause.Disable();
    }

    void Update()
    {
        if (pause.WasPressedThisFrame())
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    /// <summary>
    /// Closes the pause and settings panels and lets time run again.
    /// </summary>
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    /// <summary>
    /// Lets time run again before leaving, so the menu is not frozen.
    /// </summary>
    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
