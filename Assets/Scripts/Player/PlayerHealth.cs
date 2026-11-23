using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Health of the submarine. Each hit takes one point; then the submarine blinks for a moment and can't
/// be hurt while it blinks (like the player of the 2D platform project). At zero health the
/// CollisionManager destroys the submarine. Once the finish line is crossed nothing can hurt it.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;

    [Header("Blink Settings")]
    [SerializeField] private int numberOfBlinks = 5;
    [SerializeField] private float blinkDuration = 0.1f;

    [Header("Hit Feedback")]
    [SerializeField] private AudioSource hitAudioSource; // Not the engine source: the engine stops its own source when idle and would cut the hit
    [SerializeField] private AudioClip hitAudioClip;
    [SerializeField] private float hitShakeForce = 0.5f; // The camera shakes when the submarine is hit

    private int currentHealth;
    private bool isInvulnerable;
    private bool levelCompleted;

    private CollisionManager collisionManager;
    private CinemachineImpulseSource impulseSource;
    private Renderer[] modelRenderers;

    public int CurrentHealth { get => currentHealth; }
    public int MaxHealth { get => maxHealth; }

    void Start()
    {
        currentHealth = maxHealth;
        collisionManager = GetComponent<CollisionManager>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        modelRenderers = transform.Find("Pivot/Visual").GetComponentsInChildren<Renderer>(true);
    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable || levelCompleted || currentHealth <= 0) return;

        currentHealth -= damage;
        Debug.Log("Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            collisionManager.Die();
        }
        else
        {
            hitAudioSource.PlayOneShot(hitAudioClip);
            impulseSource.GenerateImpulseWithForce(hitShakeForce);
            StartCoroutine(Blink());
        }
    }

    /// <summary>
    /// Hides and shows the submarine model a few times; it can't be hurt until it stops blinking.
    /// </summary>
    private IEnumerator Blink()
    {
        isInvulnerable = true;

        for (int i = 0; i < numberOfBlinks; i++)
        {
            SetModelVisible(false);
            yield return new WaitForSeconds(blinkDuration);
            SetModelVisible(true);
            yield return new WaitForSeconds(blinkDuration);
        }

        isInvulnerable = false;
    }

    private void SetModelVisible(bool visible)
    {
        foreach (Renderer modelRenderer in modelRenderers) modelRenderer.enabled = visible;
    }

    /// <summary>
    /// Called by the finish line: the submarine can't be hurt until the next level loads.
    /// </summary>
    public void MakeInvulnerable()
    {
        levelCompleted = true;
    }

    public void RecoverHealth(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }
}
