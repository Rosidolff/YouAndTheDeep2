using UnityEngine;

/// <summary>
/// Batteries of the submarine lights, the fuel of the game. The light time is split into batteries
/// of the same size: the lights drain one battery at a time, and when one runs out the lights go dark
/// for a moment while the next one connects. There is no limit of batteries, and the light time left
/// at the end of a level adds to the score.
/// </summary>
public class PlayerBatteryManager : MonoBehaviour
{
    [Header("Battery Settings")]
    [SerializeField] private float secondsPerBattery = 45f;
    [SerializeField] private int startBatteries = 2;
    [SerializeField] private float switchDarkness = 0.5f; // Seconds in the dark while the next battery connects
    [SerializeField] private float lowBatterySeconds = 20f;

    float secondsLeft;
    float switchEndTime;

    public float SecondsLeft { get => secondsLeft; }
    public float SecondsPerBattery { get => secondsPerBattery; }
    public bool IsEmpty { get => secondsLeft <= 0f; }
    public bool IsSwitching { get => Time.time < switchEndTime; }

    /// <summary>Number of batteries with some charge, including the one in use.</summary>
    public int BatteryCount { get => Mathf.CeilToInt(secondsLeft / secondsPerBattery); }

    /// <summary>Seconds left in the battery in use.</summary>
    public float CurrentBatterySeconds { get => secondsLeft - (BatteryCount - 1) * secondsPerBattery; }

    /// <summary>The battery in use is about to run out.</summary>
    public bool IsLow { get => !IsEmpty && CurrentBatterySeconds < lowBatterySeconds; }

    void Start()
    {
        secondsLeft = startBatteries * secondsPerBattery;
    }

    /// <summary>
    /// Spends light time from the battery in use. When it runs out, the next one takes a moment to connect.
    /// </summary>
    public void UseBattery(float seconds)
    {
        if (IsSwitching || IsEmpty) return;

        int batteriesBefore = BatteryCount;
        secondsLeft = Mathf.Max(0f, secondsLeft - seconds);

        if (BatteryCount < batteriesBefore && !IsEmpty)
        {
            switchEndTime = Time.time + switchDarkness;
        }
    }

    public void RecoverBattery(float seconds)
    {
        secondsLeft += seconds;
        Debug.Log("Battery: " + secondsLeft + " s");
    }
}
