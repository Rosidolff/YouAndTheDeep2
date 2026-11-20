using UnityEngine;
using TMPro;

/// <summary>
/// Turns the resources the submarine kept at the end of a level into points: each torpedo, each
/// second of battery and each point of health left are worth points. Shows the result and saves the best score of each level.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] GameObject scorePanel;

    [Header("Points")]
    [SerializeField] private int pointsPerTorpedo = 20;
    [SerializeField] private int pointsPerBatterySecond = 3;
    [SerializeField] private int pointsPerHealth = 50;

    public void ShowLevelScore(GameObject player, int level)
    {
        int torpedoes = player.GetComponent<PlayerShooting>().CurrentAmmo;
        int batterySeconds = Mathf.FloorToInt(player.GetComponent<PlayerBatteryManager>().SecondsLeft);
        int health = player.GetComponent<PlayerHealthManager>().CurrentHealth;
        int score = torpedoes * pointsPerTorpedo + batterySeconds * pointsPerBatterySecond + health * pointsPerHealth;

        // Save the best score of this level
        string key = "HighScore_Level" + level;
        int highScore = PlayerPrefs.GetInt(key, 0);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(key, highScore);
            PlayerPrefs.Save();
        }

        scorePanel.SetActive(true);
        scoreText.text = $"Torpedoes kept: {torpedoes} x {pointsPerTorpedo}\n"
            + $"Battery kept: {batterySeconds} s x {pointsPerBatterySecond}\n"
            + $"Health kept: {health} x {pointsPerHealth}\n\n"
            + $"SCORE {score:00000}\nBEST {highScore:00000}";
    }
}
