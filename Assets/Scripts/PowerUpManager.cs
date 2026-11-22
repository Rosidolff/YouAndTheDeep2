using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Collectible that gives the submarine health, torpedoes or battery, depending on its PowerUp data.
/// </summary>
public class PowerUpManager : MonoBehaviour
{
    [SerializeField] private PowerUpScriptableObject powerUpData;
    [SerializeField] private AudioClip pickupClip;
    [SerializeField] private AudioMixerGroup sfxGroup; // So the pickup sound follows the SFX volume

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

            if (pickupClip != null) PlayPickupSound();

            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Plays the pickup sound on a temporary audio source routed to the SFX group,
    /// because the power up is destroyed right away.
    /// </summary>
    private void PlayPickupSound()
    {
        GameObject sound = new GameObject("PickupSound");
        AudioSource source = sound.AddComponent<AudioSource>();
        source.outputAudioMixerGroup = sfxGroup;
        source.PlayOneShot(pickupClip);
        Destroy(sound, pickupClip.length);
    }
}
