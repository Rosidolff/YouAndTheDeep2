using UnityEngine;
using TMPro;

/// <summary>
/// Turns the resources the submarine keeps into points: each torpedo and each second of battery left
/// are worth points. The HUD shows the score live, adding the points won in the previous levels.
/// At the end of a level it shows the result, keeps the total for the next level and saves the best
/// score of each level.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI hudScoreText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] GameObject scorePanel;

    [Header("Points")]
    [SerializeField] private int pointsPerTorpedo = 20;
    [SerializeField] private int pointsPerBatterySecond = 3;

    private static int previousLevelsScore; // Points won in the levels already finished in this game

    PlayerShooting playerShooting;
    PlayerBatteryManager playerBattery;
    bool levelFinished;

    /// <summary>
    /// Clears the total when Play starts in the Editor. Domain reload is off in this project,
    /// so static fields would otherwise keep the values of the previous play session.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => ResetTotalScore();

    void Start()
    {
        playerShooting = FindAnyObjectByType<PlayerShooting>();
        playerBattery = FindAnyObjectByType<PlayerBatteryManager>();
    }

    void Update()
    {
        if (levelFinished) return; // The level points are already added to the total

        hudScoreText.text = (previousLevelsScore + CalculateScore()).ToString("00000");
    }

    /// <summary>
    /// Forgets the points of the previous levels, so a new game starts from zero.
    /// </summary>
    public static void ResetTotalScore()
    {
        previousLevelsScore = 0;
    }

    /// <summary>
    /// Points of this level: the torpedoes and the seconds of battery the submarine has now.
    /// </summary>
    private int CalculateScore()
    {
        return playerShooting.CurrentAmmo * pointsPerTorpedo + BatterySeconds() * pointsPerBatterySecond;
    }

    private int BatterySeconds()
    {
        return Mathf.FloorToInt(playerBattery.SecondsLeft);
    }

    public void ShowLevelScore(int level)
    {
        int score = CalculateScore();
        previousLevelsScore += score;
        levelFinished = true;
        hudScoreText.text = previousLevelsScore.ToString("00000");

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
        scoreText.text = $"Torpedoes kept: {playerShooting.CurrentAmmo} x {pointsPerTorpedo}\n"
            + $"Battery kept: {BatterySeconds()} s x {pointsPerBatterySecond}\n\n"
            + $"SCORE {score:00000}\nBEST {highScore:00000}\n\nTOTAL {previousLevelsScore:00000}";
    }
}
