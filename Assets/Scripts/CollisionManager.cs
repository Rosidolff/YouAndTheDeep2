using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles what the submarine touches: enemies and dangerous objects tagged "Explosion" take one point
/// of health. When the submarine dies it explodes, stops responding and the level reloads from the
/// last checkpoint after a short delay.
/// </summary>
public class CollisionManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip explosionAudioClip;

    [Header("Particle Systems")]
    [SerializeField] private ParticleSystem explosionParticlesSystem;

    [Header("Death Settings")]
    [SerializeField] private float reloadDelay = 2.5f;

    AudioSource audioSource;
    private PlayerHealthManager playerHealth;

    bool isControllable = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        playerHealth = GetComponent<PlayerHealthManager>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isControllable) return;

        switch (collision.gameObject.tag)
        {
            case "Explosion":
                playerHealth.TakeDamage(1);
                break;
            default:
                break;
        }
    }

    public void Die()
    {
        if (!isControllable) return;

        manageCollision(explosionAudioClip, explosionParticlesSystem);
        Invoke(nameof(ReloadScene), reloadDelay);
    }

    /// <summary>
    /// Manages the collision response by disabling player control, stopping any ongoing audio,
    /// playing the specified audio clip and particle system, and disabling the PlayerMovement script to prevent further movement.
    /// </summary>
    void manageCollision(AudioClip audioClip, ParticleSystem particleSystem)
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(audioClip);
        particleSystem.Play();
        GetComponent<PlayerMovement>().enabled = false;
    }

    void ReloadScene()
    {
        // Stop the running tweens so they don't point to objects of the scene being unloaded
        DOTween.KillAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
