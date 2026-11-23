using UnityEngine;

/// <summary>
/// Data of a power up: its type (Health, Ammo or Battery) and how much it gives.
/// </summary>
[CreateAssetMenu(fileName = "PowerUp", menuName = "PowerUps/PowerUp Data")]
public class PowerUpScriptableObject : ScriptableObject
{
    [SerializeField] private string powerUpType;
    [SerializeField] private int powerUpValue;

    public string PowerUpType { get => powerUpType; }
    public int PowerUpValue { get => powerUpValue; }
}
