using System.Collections;
using UnityEngine;

/// <summary>
/// Health of the submarine. Each hit takes one point; then the submarine blinks for a moment and can't
/// be hurt while it blinks (like the player of the 2D platform project). At zero health the
/// CollisionManager destroys the submarine. Once the finish line is crossed nothing can hurt it.
/// </summary>
public class PlayerHealthManager : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;

    [Header("Blink Settings")]
    [SerializeField] private int numberOfBlinks = 5;
    [SerializeField] private float blinkDuration = 0.1f;

    private int currentHealth;
    private bool isInvulnerable;
    private bool levelCompleted;

    private CollisionManager collisionManager;
    private Renderer[] modelRenderers;

    public int CurrentHealth { get => currentHealth; }
    public int MaxHealth { get => maxHealth; }

    void Start()
    {
        currentHealth = maxHealth;
        collisionManager = GetComponent<CollisionManager>();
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
