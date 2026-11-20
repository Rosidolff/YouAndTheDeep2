using UnityEngine;

/// <summary>
/// Collectible that gives the submarine health, torpedoes or battery, depending on its PowerUp data.
/// </summary>
public class PowerUpManager : MonoBehaviour
{
    [SerializeField] private PowerUpScriptableObject powerUpData;
    [SerializeField] private AudioClip pickupClip;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (powerUpData.PowerUpType == "Health")
            {
                other.GetComponent<PlayerHealthManager>()
                    .RecoverHealth(powerUpData.PowerUpValue);
            }
            else if (powerUpData.PowerUpType == "Ammo")
            {
                other.GetComponent<PlayerShooting>()
                    .RecoverAmmo(powerUpData.PowerUpValue);
            }
            else if (powerUpData.PowerUpType == "Battery")
            {
                other.GetComponent<PlayerBatteryManager>()
                    .RecoverBattery(powerUpData.PowerUpValue);
            }

            if (pickupClip != null) AudioSource.PlayClipAtPoint(pickupClip, transform.position);

            Destroy(gameObject);
        }
    }
}
