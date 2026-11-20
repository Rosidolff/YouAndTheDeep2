using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Warns the player that the battery in use is running out: the dark vignette around the screen pulses
/// while the battery is low. It goes on the Global Volume and works on its own copy of the profile,
/// so the saved post processing settings never change.
/// </summary>
public class LowLightVignette : MonoBehaviour
{
    [SerializeField] private float normalIntensity = 0.38f;
    [SerializeField] private float warningIntensity = 0.6f;
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private Color warningColor = Color.black;

    PlayerBatteryManager playerBattery;
    Vignette vignette;
    Color normalColor;

    void Start()
    {
        playerBattery = FindAnyObjectByType<PlayerBatteryManager>();
        Volume volume = GetComponent<Volume>();
        volume.profile.TryGet(out vignette); // 'profile' makes a copy for this scene, 'sharedProfile' is the asset
        normalColor = vignette.color.value;
    }

    void Update()
    {
        if (playerBattery == null || vignette == null) return;

        if (playerBattery.IsLow)
        {
            float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            vignette.intensity.value = Mathf.Lerp(normalIntensity, warningIntensity, pulse);
            vignette.color.value = warningColor;
        }
        else
        {
            vignette.intensity.value = normalIntensity;
            vignette.color.value = normalColor;
        }
    }
}
