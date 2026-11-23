using DG.Tweening;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;
using TMPro;

/// <summary>
/// Turns the resources the submarine keeps into points: each torpedo and each second of battery left
/// are worth points. The HUD shows the score live, adding the points won in the previous levels.
/// At the end of a level it opens the score window with the result (the score counts up from zero),
/// keeps the total for the next level and saves the best score of each level.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hudScoreText;

    [Header("Score Panel")]
    [SerializeField] private GameObject scorePanel;
    [SerializeField] private RectTransform scoreWindow; // Pops in when the panel opens
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI torpedoesText;
    [SerializeField] private TextMeshProUGUI batteryText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI bestText;
    [SerializeField] private TextMeshProUGUI totalText;
    [SerializeField] private GameObject newBestBadge;
    [SerializeField] private float countDuration = 1.2f; // Seconds the score takes to count up

    [Header("Points")]
    [SerializeField] private int pointsPerTorpedo = 20;
    [SerializeField] private int pointsPerBatterySecond = 3;

    private static int previousLevelsScore; // Points won in the levels already finished in this game

    PlayerShooting playerShooting;
    PlayerBattery playerBattery;
    bool levelFinished;
    int shownScore = -1;

    /// <summary>
    /// Clears the total when Play starts in the Editor. Domain reload is off in this project,
    /// so static fields would otherwise keep the values of the previous play session.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => ResetTotalScore();

    void Start()
    {
        playerShooting = FindAnyObjectByType<PlayerShooting>();
        playerBattery = FindAnyObjectByType<PlayerBattery>();
    }

    void OnDestroy()
    {
        DOTween.Kill(this);
    }

    void Update()
    {
        if (levelFinished) return; // The level points are already added to the total

        // Only write the text when the score changes, so no new text is made every frame
        int score = previousLevelsScore + CalculateScore();
        if (score == shownScore) return;

        shownScore = score;
        hudScoreText.text = score.ToString("00000");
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

    /// <summary>
    /// A word of the score window in the language chosen in the settings ("UI" table of the Localization package).
    /// If the languages are not loaded (or not set up), the English word is used, so the score always shows.
    /// </summary>
    private static string Word(string key, string english)
    {
        var languages = LocalizationSettings.InitializationOperation;
        if (!languages.IsDone || languages.Status != AsyncOperationStatus.Succeeded) return english;

        return LocalizationSettings.StringDatabase.GetLocalizedString("UI", key);
    }

    public void ShowLevelScore(int level)
    {
        int score = CalculateScore();
        previousLevelsScore += score;
        levelFinished = true;
        hudScoreText.text = previousLevelsScore.ToString("00000");

        // Save the best score of this level
        string key = GameKeys.HighScore(level);
        int highScore = PlayerPrefs.GetInt(key, 0);
        bool isNewBest = score > highScore;
        if (isNewBest)
        {
            highScore = score;
            PlayerPrefs.SetInt(key, highScore);
            PlayerPrefs.Save();
        }

        int torpedoes = playerShooting.CurrentAmmo;
        int batterySeconds = BatterySeconds();

        scorePanel.SetActive(true);
        levelText.text = $"{Word("SCORE_LEVEL", "LEVEL")} {level}";
        torpedoesText.text = $"{torpedoes} x {pointsPerTorpedo}    <color=#FFC740>{torpedoes * pointsPerTorpedo}</color>";
        batteryText.text = $"{batterySeconds} s x {pointsPerBatterySecond}    <color=#FFC740>{batterySeconds * pointsPerBatterySecond}</color>";
        bestText.text = $"<color=#8CE6F2>{Word("SCORE_BEST", "BEST")}</color>   {highScore:00000}";
        totalText.text = $"<color=#8CE6F2>{Word("SCORE_TOTAL", "TOTAL")}</color>   {previousLevelsScore:00000}";
        newBestBadge.SetActive(isNewBest);

        // The window pops in and the score counts up from zero
        scoreWindow.localScale = Vector3.one * 0.85f;
        scoreWindow.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetTarget(this);
        scoreText.text = "00000";
        DOTween.To(() => 0, value => scoreText.text = value.ToString("00000"), score, countDuration)
            .SetDelay(0.3f).SetTarget(this);
    }
}
