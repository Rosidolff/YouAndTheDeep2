using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The lights of the submarine: the head light, which points towards the mouse, and the fill light that keeps
/// the hull readable. They turn on and off together with the right button and spend battery while on.
/// The head light object is placed by hand in the prefab, inside the front lamp; this script only turns it.
/// It shines out of the lamp through a window of about 100 degrees: the beam can turn
/// up and down inside that window, and when it reaches the edge the hull cuts it with a hard border.
/// The small round position lights have an unlit material, so they always show flat in the dark.
/// When the lights go off, or the battery runs out, the whole scene slowly sinks into darkness: the level
/// keeps its own lighting settings, and this script only fades them out and back.
/// Each switch makes a click, and the ring lights hum while they are on (an AudioSource with a loop
/// on the ring lights object, so it plays and stops with them) to warn that they spend more battery.
/// </summary>
public class PlayerLights : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction toggleLight;
    [SerializeField] private InputAction toggleRingLights;

    [Header("Head Light")]
    [SerializeField] private Light headLight;
    [SerializeField] private MeshFilter lightBeam; // Soft visible beam drawn from the lamp
    [SerializeField] private float aimSpeed = 10f;
    [SerializeField] private float depthAim = 0.1f; // A little towards the background, so the light also reaches the cave wall

    [Header("Beam Settings")]
    [SerializeField] private float lampWindow = 50f; // Up and down limit the visor lets the light out: 100 degrees in total
    [SerializeField] private float beamHalfAngle = 25f; // Half the opening of the beam
    [SerializeField] private float beamLength = 16f;
    [SerializeField] private int beamSegments = 16;

    [Header("Ring Lights")]
    [SerializeField] private GameObject ringLights; // Fixed beams all around the hull and a light that fills them
    [SerializeField] private float ringLightsDrain = 1f; // Extra battery per second: 1 spends twice as fast

    [Header("Submarine Lights")]
    [SerializeField] private Light[] positionLights; // Lights that turn off with the head light

    [Header("Audio Settings")]
    [SerializeField] private AudioSource lightsAudioSource; // Its own source, so the engine sound never cuts the clicks
    [SerializeField] private AudioClip lightOnAudioClip;
    [SerializeField] private AudioClip lightOffAudioClip;
    [SerializeField] private AudioClip ringLightsAudioClip;

    [Header("Darkness Settings")]
    [SerializeField] private Color darkAmbient = new Color(0.008f, 0.012f, 0.016f);
    [SerializeField] private float fadeDuration = 1.5f;

    PlayerBatteryManager playerBattery;
    PlayerMovement playerMovement;
    Renderer beamRenderer;
    Mesh beamMesh;
    Vector3[] beamVertices;
    Vector2[] beamUVs;
    Color litAmbient;
    Color litFog;
    float sunIntensity;
    float baseIntensity;
    float lightAngle;
    bool isOn = true;
    bool isRingOn;
    bool shining;

    public bool IsShining { get => shining && !isRingOn; } // The head light is shining

    void OnEnable()
    {
        toggleLight.Enable();
        toggleRingLights.Enable();
    }

    void OnDisable()
    {
        toggleLight.Disable();
        toggleRingLights.Disable();
    }

    void Start()
    {
        playerBattery = GetComponent<PlayerBatteryManager>();
        playerMovement = GetComponent<PlayerMovement>();
        beamRenderer = lightBeam.GetComponent<Renderer>();
        CreateBeamMesh();

        baseIntensity = headLight.intensity;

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
    /// Turns the lights on or off when the toggle buttons are pressed, with a click.
    /// </summary>
    private void ProcessToggle()
    {
        if (toggleLight.WasPressedThisFrame())
        {
            isOn = !isOn;
            lightsAudioSource.PlayOneShot(isOn ? lightOnAudioClip : lightOffAudioClip);
        }
        if (toggleRingLights.WasPressedThisFrame())
        {
            isRingOn = !isRingOn;
            lightsAudioSource.PlayOneShot(isRingOn ? ringLightsAudioClip : lightOffAudioClip);
        }
    }

    /// <summary>
    /// Spends battery while the lights are on, makes the head light flicker when the battery in use is low
    /// and switches everything off when the lights are turned off, a battery is being changed or they run out.
    /// The ring lights replace the head light while they are on, and spend extra battery.
    /// </summary>
    private void ProcessBattery()
    {
        bool shouldShine = isOn && !playerBattery.IsEmpty && !playerBattery.IsSwitching;
        if (shouldShine != shining)
        {
            SetLights(shouldShine);
        }

        bool ringShining = shining && isRingOn;
        ringLights.SetActive(ringShining);
        if (!shining) return;

        float drain = ringShining ? 1f + ringLightsDrain : 1f;
        playerBattery.UseBattery(Time.deltaTime * drain);

        float flicker = 1f;
        if (playerBattery.IsLow)
        {
            flicker = Mathf.PerlinNoise(Time.time * 12f, 0f) > 0.35f ? 1f : 0.2f;
        }
        headLight.intensity = baseIntensity * flicker;
        headLight.enabled = !ringShining;
        beamRenderer.enabled = !ringShining && flicker > 0.5f; // The visible beam blinks with the light
    }

    /// <summary>
    /// Switches on or off the head light and the submarine lights, and fades the ambient light of the scene.
    /// </summary>
    private void SetLights(bool on)
    {
        shining = on;
        headLight.enabled = on;
        beamRenderer.enabled = on;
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
    /// Turns the head light towards the mouse. The beam keeps inside the window of the visor: near the edge
    /// the part that would go into the hull is cut, and the real light narrows to match the visible beam.
    /// When the submarine turns, the visible beam shrinks to nothing and grows again on the other side.
    /// </summary>
    private void ProcessAim()
    {
        float wantedAngle = Mathf.Clamp(playerMovement.GetMouseAngle(), -lampWindow, lampWindow);
        lightAngle = Mathf.Lerp(lightAngle, wantedAngle, aimSpeed * Time.deltaTime);

        // Edges of the beam, cut by the visor
        float low = Mathf.Max(lightAngle - beamHalfAngle, -lampWindow);
        float high = Mathf.Min(lightAngle + beamHalfAngle, lampWindow);
        float middle = (low + high) * 0.5f;

        float side = playerMovement.IsFacingRight ? 1f : -1f;
        Vector3 lampPosition = headLight.transform.position; // Placed in the prefab, inside the front lamp
        Vector3 forward = AimDirection(middle, side);

        headLight.transform.rotation = Quaternion.LookRotation((forward + Vector3.forward * depthAim).normalized, Vector3.up);
        headLight.spotAngle = high - low;
        headLight.innerSpotAngle = (high - low) * 0.8f;

        // 1 facing right or left, 0 halfway through a turn
        float turnFade = Mathf.Abs(Mathf.Cos(playerMovement.CurrentYaw * Mathf.Deg2Rad));
        UpdateBeamMesh(lampPosition - transform.position, low, high, side, beamLength * turnFade);
    }

    private Vector3 AimDirection(float angle, float side)
    {
        return Quaternion.Euler(0f, 0f, angle * side) * new Vector3(side, 0f, 0f);
    }

    /// <summary>
    /// Creates the fan of triangles of the visible beam; its vertices are moved every frame.
    /// </summary>
    private void CreateBeamMesh()
    {
        beamMesh = new Mesh { name = "LightBeam" };
        beamMesh.MarkDynamic();
        beamVertices = new Vector3[(beamSegments + 1) * 2];
        beamUVs = new Vector2[beamVertices.Length];
        var triangles = new int[beamSegments * 6];
        for (int i = 0; i < beamSegments; i++)
        {
            int v = i * 2;
            triangles[i * 6] = v; triangles[i * 6 + 1] = v + 1; triangles[i * 6 + 2] = v + 3;
            triangles[i * 6 + 3] = v; triangles[i * 6 + 4] = v + 3; triangles[i * 6 + 5] = v + 2;
        }
        beamMesh.vertices = beamVertices;
        beamMesh.uv = beamUVs;
        beamMesh.triangles = triangles;
        lightBeam.sharedMesh = beamMesh;
    }

    /// <summary>
    /// Shapes the beam as a fan from the lamp between the two edges. UV x marks where each ray sits inside
    /// the full beam, so the shader softens the free edges and leaves hard the edges cut by the visor.
    /// </summary>
    private void UpdateBeamMesh(Vector3 lampLocal, float low, float high, float side, float length)
    {
        float fullLow = lightAngle - beamHalfAngle;
        for (int i = 0; i <= beamSegments; i++)
        {
            float angle = Mathf.Lerp(low, high, i / (float)beamSegments);
            Vector3 direction = AimDirection(angle, side);
            float across = (angle - fullLow) / (beamHalfAngle * 2f);

            beamVertices[i * 2] = lampLocal + direction * 0.05f;
            beamVertices[i * 2 + 1] = lampLocal + direction * length;
            beamUVs[i * 2] = new Vector2(across, 0f);
            beamUVs[i * 2 + 1] = new Vector2(across, 1f);
        }
        beamMesh.vertices = beamVertices;
        beamMesh.uv = beamUVs;
        beamMesh.RecalculateBounds();
    }
}
