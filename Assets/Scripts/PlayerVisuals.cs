using UnityEngine;

/// <summary>
/// Gives life to the submarine model: shows the selected submarine colour, tilts it when it goes up or down,
/// moves the rudder, rocks it gently while idle and flashes the head light when it turns around (only while the lights are on).
/// </summary>
public class PlayerVisuals : MonoBehaviour
{
    [Header("Model")]
    [SerializeField] private Transform visual; // Parent of the submarine models, one child per colour

    [Header("Tilt Settings")]
    [SerializeField] private float maxPitch = 12f;
    [SerializeField] private float pitchSpeed = 6f;
    [SerializeField] private float idleBobAngle = 1.5f;
    [SerializeField] private float idleBobSpeed = 1.2f;

    [Header("Rudder Settings")]
    [SerializeField] private float rudderMaxAngle = 22f;
    [SerializeField] private float rudderSpeed = 5f;

    [Header("Turn Flare")]
    [SerializeField] private Renderer turnFlare;
    [SerializeField] private Renderer turnStreak;
    [SerializeField, ColorUsage(false, true)] private Color flareColor = new Color(4f, 3.2f, 2f);
    [SerializeField] private float flareSize = 13f;
    [SerializeField] private float flareFullAngle = 2f; // Light this close to the horizontal gives the full flare
    [SerializeField] private float flareFadeAngle = 15f; // From this angle up or down only the minimum flare is left
    [SerializeField, Range(0f, 1f)] private float flareMinStrength = 0.1f; // Flare left when the light points up or down

    PlayerMovement playerMovement;
    PlayerLights playerLights;
    Transform rudder;
    MaterialPropertyBlock flareBlock;
    float currentPitch;
    float currentRudder;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        playerLights = GetComponent<PlayerLights>();
        flareBlock = new MaterialPropertyBlock();

        // Activate the selected submarine model
        Transform model = visual.GetChild(PlayerPrefs.GetInt("SelectedCharacter", 0));
        model.gameObject.SetActive(true);
        rudder = model.Find("Rudder");
    }

    void Update()
    {
        ProcessTilt();
        ProcessRudder();
        ProcessTurnFlare();
    }

    /// <summary>
    /// Tilts the model up or down with the vertical input, and rocks it slowly when the submarine is idle.
    /// </summary>
    private void ProcessTilt()
    {
        Vector2 moveInput = playerMovement.MoveInput;
        bool idle = moveInput.magnitude < 0.1f;
        float bob = idle ? Mathf.Sin(Time.time * idleBobSpeed) * idleBobAngle : 0f;
        float targetPitch = moveInput.y * maxPitch + bob;

        currentPitch = Mathf.Lerp(currentPitch, targetPitch, pitchSpeed * Time.deltaTime);
        visual.localRotation = Quaternion.Euler(0f, 0f, currentPitch);
    }

    /// <summary>
    /// Turns the rudder against the vertical input, like a real diving plane.
    /// </summary>
    private void ProcessRudder()
    {
        if (rudder == null) return;

        float targetRudder = -playerMovement.MoveInput.y * rudderMaxAngle;
        currentRudder = Mathf.Lerp(currentRudder, targetRudder, rudderSpeed * Time.deltaTime);
        rudder.localRotation = Quaternion.Euler(currentRudder, 0f, 0f);
    }

    /// <summary>
    /// Halfway through a turn the head light points at the camera, so a flare grows and fades.
    /// It is full only when the light is aimed at the horizontal; aimed up or down it is just a small glow.
    /// </summary>
    private void ProcessTurnFlare()
    {
        float sine = Mathf.Sin(playerMovement.CurrentYaw * Mathf.Deg2Rad);
        float aimFade = Mathf.InverseLerp(flareFullAngle, flareFadeAngle, Mathf.Abs(playerLights.LightAngle));
        float aimStrength = Mathf.Lerp(1f, flareMinStrength, aimFade);
        float strength = playerLights.IsShining ? sine * sine * sine * aimStrength : 0f; // No flare with the lights off

        SetFlare(turnFlare, strength, new Vector3(flareSize, flareSize, 1f) * strength);
        SetFlare(turnStreak, strength, new Vector3(flareSize * 2.2f, flareSize * 0.12f, 1f) * strength);
    }

    /// <summary>
    /// Shows a flare quad with the given strength and scale, or hides it when it is too weak.
    /// </summary>
    private void SetFlare(Renderer flare, float strength, Vector3 scale)
    {
        if (flare == null) return;

        flare.enabled = strength > 0.01f;
        if (!flare.enabled) return;

        flare.transform.localScale = scale;
        Color color = flareColor * strength;
        color.a = strength;
        flare.GetPropertyBlock(flareBlock);
        flareBlock.SetColor(BaseColorId, color);
        flare.SetPropertyBlock(flareBlock);
    }
}
