using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Moves the submarine freely on the XY plane with forces, as if it floated in water.
/// It turns the submarine around when it changes direction and fires a torpedo towards the mouse click.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction horizontal;
    [SerializeField] private InputAction vertical;
    [SerializeField] private InputAction shoot;

    [Header("Movement Settings")]
    [SerializeField] private float horizontalForce = 14f;
    [SerializeField] private float verticalForce = 10f;
    [SerializeField] private float maxSpeed = 7f;

    [Header("Rotation Settings")]
    [SerializeField] private Transform pivot; // Holds everything that turns around: model, light, shoot point and engines
    [SerializeField] private float turnDuration = 0.25f;

    [Header("Shooting Settings")]
    [SerializeField] private float aimHalfAngle = 60f; // Degrees the torpedo can deviate up or down from the bow

    [Header("Particle Systems")]
    [SerializeField] private ParticleSystem mainEngineParticles;
    [SerializeField] private ParticleSystem topThrusterParticles;
    [SerializeField] private ParticleSystem bottomThrusterParticles;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip thrustAudioClip;

    Rigidbody rb;
    AudioSource audioSource;
    PlayerShooting playerShooting;
    Transform shootPoint;
    Vector3 shootPointOffset;
    Vector2 moveInput;
    float currentYaw;

    const float DeadZone = 0.1f;

    public Vector2 MoveInput { get => moveInput; }
    public bool IsFacingRight { get => currentYaw < 90f; }
    public float CurrentYaw { get => currentYaw; }

    void OnEnable()
    {
        horizontal.Enable();
        vertical.Enable();
        shoot.Enable();
    }

    void OnDisable()
    {
        horizontal.Disable();
        vertical.Disable();
        shoot.Disable();
        moveInput = Vector2.zero;
        StopThrusting();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        playerShooting = GetComponent<PlayerShooting>();
        shootPoint = pivot.Find("ShootPoint");
        shootPointOffset = shootPoint.localPosition;

        rb.useGravity = false; // Neutral buoyancy: the submarine stays where you leave it
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        ProcessThrust();
    }

    void Update()
    {
        ProcessRotation();
        ProcessShooting();
    }

    /// <summary>
    /// Reads the movement input and pushes the submarine on the XY plane, limiting its top speed.
    /// </summary>
    private void ProcessThrust()
    {
        moveInput = new Vector2(horizontal.ReadValue<float>(), vertical.ReadValue<float>());

        if (moveInput.magnitude > DeadZone)
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }

    /// <summary>
    /// Applies the force, plays the engine particles that match the direction and the thrust sound.
    /// </summary>
    private void StartThrusting()
    {
        rb.AddForce(new Vector3(moveInput.x * horizontalForce, moveInput.y * verticalForce, 0f));
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);

        SetParticles(mainEngineParticles, Mathf.Abs(moveInput.x) > DeadZone);
        SetParticles(bottomThrusterParticles, moveInput.y > DeadZone);
        SetParticles(topThrusterParticles, moveInput.y < -DeadZone);

        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(thrustAudioClip);
        }
    }

    /// <summary>
    /// Stops the engine particles and the thrust sound.
    /// </summary>
    private void StopThrusting()
    {
        SetParticles(mainEngineParticles, false);
        SetParticles(bottomThrusterParticles, false);
        SetParticles(topThrusterParticles, false);
        if (audioSource != null) audioSource.Stop();
    }

    /// <summary>
    /// Turns the pivot 180 degrees on the Y axis to face left or right, so the submarine is never upside down.
    /// </summary>
    private void ProcessRotation()
    {
        if (Mathf.Abs(moveInput.x) > DeadZone)
        {
            float wantedYaw = moveInput.x > 0f ? 0f : 180f;
            currentYaw = Mathf.MoveTowards(currentYaw, wantedYaw, 180f / turnDuration * Time.deltaTime);
        }

        pivot.localRotation = Quaternion.Euler(0f, currentYaw, 0f);
    }

    /// <summary>
    /// When the shoot button is pressed, points the shoot point towards the mouse and fires a torpedo.
    /// </summary>
    private void ProcessShooting()
    {
        if (shoot.WasPressedThisFrame())
        {
            AimShootPoint(GetMouseAngle());
            playerShooting.Shoot();
        }
    }

    /// <summary>
    /// Returns the angle between the bow and the mouse, limited to the aiming arc.
    /// </summary>
    public float GetMouseAngle()
    {
        Camera view = Camera.main;
        if (view == null || Mouse.current == null) return 0f;

        // Point where the mouse ray crosses the play plane (z = 0)
        Ray ray = view.ScreenPointToRay(Mouse.current.position.ReadValue());
        Vector3 point = ray.origin + ray.direction * (-ray.origin.z / ray.direction.z);
        Vector2 toMouse = point - transform.position;

        float side = IsFacingRight ? 1f : -1f;
        float angle = Mathf.Atan2(toMouse.y, toMouse.x * side) * Mathf.Rad2Deg;
        return Mathf.Clamp(angle, -aimHalfAngle, aimHalfAngle);
    }

    /// <summary>
    /// Places the shoot point at the bow, rotated by the given angle, always on the side the submarine faces.
    /// </summary>
    private void AimShootPoint(float angle)
    {
        float side = IsFacingRight ? 1f : -1f;
        Quaternion turn = Quaternion.Euler(0f, 0f, angle * side);

        shootPoint.position = transform.position + turn * new Vector3(shootPointOffset.x * side, shootPointOffset.y, 0f);
        shootPoint.rotation = turn * Quaternion.Euler(0f, 0f, -90f * side);
    }

    /// <summary>
    /// Plays or stops a particle system only when its state has to change.
    /// </summary>
    private void SetParticles(ParticleSystem particles, bool active)
    {
        if (particles == null) return;
        if (active && !particles.isPlaying) particles.Play();
        else if (!active && particles.isPlaying) particles.Stop();
    }
}
