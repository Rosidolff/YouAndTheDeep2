using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The lights of the submarine: the head light, which points towards the mouse, and the fill light that keeps
/// the hull readable. They turn on and off together with the right button and spend battery while on.
/// The small round position lights have an unlit material, so they always show flat in the dark.
/// When they go off, or the battery runs out, the whole scene slowly sinks into darkness: the level
/// keeps its own lighting settings, and this script only fades them out and back.
/// </summary>
public class PlayerLights : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction toggleLight;

    [Header("Head Light")]
    [SerializeField] private Light headLight;
    [SerializeField] private Renderer beam;
    [SerializeField] private float aimSpeed = 10f;

    [Header("Submarine Lights")]
    [SerializeField] private Light[] positionLights; // Lights that turn off with the head light

    [Header("Darkness Settings")]
    [SerializeField] private Color darkAmbient = new Color(0.008f, 0.012f, 0.016f);
    [SerializeField] private float fadeDuration = 1.5f;

    [Header("Position Settings")]
    [SerializeField] private float cameraOffset = 5f; // The light sits in front of the walls to light what the player sees
    [SerializeField] private float forwardOffset = 0.8f;
    [SerializeField] private float depthAim = 0.3f;

    PlayerBatteryManager playerBattery;
    PlayerMovement playerMovement;
    Vector3 beamBasePosition;
    Quaternion beamBaseRotation;
    Color litAmbient;
    Color litFog;
    float sunIntensity;
    float baseIntensity;
    float lightAngle;
    bool isOn = true;
    bool shining;

    public bool IsShining { get => shining; }

    void OnEnable()
    {
        toggleLight.Enable();
    }

    void OnDisable()
    {
        toggleLight.Disable();
    }

    void Start()
    {
        playerBattery = GetComponent<PlayerBatteryManager>();
        playerMovement = GetComponent<PlayerMovement>();

        baseIntensity = headLight.intensity;
        beamBasePosition = beam.transform.localPosition;
        beamBaseRotation = beam.transform.localRotation;

        // Remember how the level is lit, to bring it back when the lights turn on again
        litAmbient = RenderSettings.ambientLight;
        litFog = RenderSettings.fogColor;
        if (RenderSettings.sun != null) sunIntensity = RenderSettings.sun.intensity;
        shining = true;
    }

    void Update()
    {
        ProcessToggle();
        ProcessBattery();
        ProcessAim();
    }

    void OnDestroy()
    {
        DOTween.Kill(this);
    }

    /// <summary>
    /// Turns the lights on or off when the toggle button is pressed.
    /// </summary>
    private void ProcessToggle()
    {
        if (toggleLight.WasPressedThisFrame())
        {
            isOn = !isOn;
        }
    }

    /// <summary>
    /// Spends battery while the lights are on, makes the head light flicker when the battery in use is low
    /// and switches everything off when the lights are turned off, a battery is being changed or they run out.
    /// </summary>
    private void ProcessBattery()
    {
        bool shouldShine = isOn && !playerBattery.IsEmpty && !playerBattery.IsSwitching;
        if (shouldShine != shining)
        {
            SetLights(shouldShine);
        }
        if (!shining) return;

        playerBattery.UseBattery(Time.deltaTime);

        float flicker = 1f;
        if (playerBattery.IsLow)
        {
            flicker = Mathf.PerlinNoise(Time.time * 12f, 0f) > 0.35f ? 1f : 0.2f;
        }
        headLight.intensity = baseIntensity * flicker;
    }

    /// <summary>
    /// Switches on or off the head light, the beam and the submarine lights, and fades the ambient light of the scene.
    /// </summary>
    private void SetLights(bool on)
    {
        shining = on;
        headLight.enabled = on;
        beam.enabled = on;
        foreach (Light positionLight in positionLights) positionLight.enabled = on;

        // The ambient light, the fog and the light that comes from the surface fade together
        DOTween.Kill(this);
        DOTween.To(() => RenderSettings.ambientLight, color => RenderSettings.ambientLight = color, on ? litAmbient : darkAmbient, fadeDuration)
            .SetTarget(this);
        DOTween.To(() => RenderSettings.fogColor, color => RenderSettings.fogColor = color, on ? litFog : darkAmbient, fadeDuration)
            .SetTarget(this);
        if (RenderSettings.sun != null)
        {
            // Never down to exactly zero: a main light at intensity 0 breaks the post processing in URP,
            // so it fades to a minimum and then it is switched off
            Light sun = RenderSettings.sun;
            sun.enabled = true;
            DOTween.To(() => sun.intensity, value => sun.intensity = value, on ? sunIntensity : 0.02f, fadeDuration)
                .SetTarget(this)
                .OnComplete(() => sun.enabled = on);
        }
    }

    /// <summary>
    /// Turns the beam and the head light towards the mouse, within the arc in front of the submarine.
    /// </summary>
    private void ProcessAim()
    {
        lightAngle = Mathf.Lerp(lightAngle, playerMovement.GetMouseAngle(), aimSpeed * Time.deltaTime);

        // The pivot already flips the side, so in its local space the beam always turns upwards
        Quaternion turn = Quaternion.Euler(0f, 0f, lightAngle);
        beam.transform.localPosition = turn * beamBasePosition;
        beam.transform.localRotation = turn * beamBaseRotation;

        float side = playerMovement.IsFacingRight ? 1f : -1f;
        Vector3 forward = Quaternion.Euler(0f, 0f, lightAngle * side) * new Vector3(side, 0f, 0f);
        headLight.transform.position = transform.position + forward * forwardOffset + Vector3.back * cameraOffset;
        headLight.transform.rotation = Quaternion.LookRotation((forward + Vector3.forward * depthAim).normalized, Vector3.up);
    }
}
