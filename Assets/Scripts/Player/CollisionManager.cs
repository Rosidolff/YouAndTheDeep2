using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles what the submarine touches: enemies and dangerous objects tagged "Explosion" take one point
/// of health. When the submarine dies it explodes, stops responding and the level restarts from the
/// beginning after a short delay.
/// </summary>
public class CollisionManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip explosionAudioClip;

    [Header("Particle Systems")]
    [SerializeField] private ParticleSystem explosionParticleSystem;

    [Header("Death Settings")]
    [SerializeField] private float reloadDelay = 2.5f;
    [SerializeField] private float deathShakeForce = 1.2f; // The camera shakes hard when the submarine explodes

    AudioSource audioSource;
    private PlayerHealth playerHealth;

    bool isControllable = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        playerHealth = GetComponent<PlayerHealth>();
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

        ManageCollision(explosionAudioClip, explosionParticleSystem);
        GetComponent<CinemachineImpulseSource>().GenerateImpulseWithForce(deathShakeForce);
        Invoke(nameof(ReloadScene), reloadDelay);
    }

    /// <summary>
    /// Manages the collision response by disabling player control, stopping any ongoing audio,
    /// playing the specified audio clip and particle system, and disabling the PlayerMovement script to prevent further movement.
    /// </summary>
    void ManageCollision(AudioClip audioClip, ParticleSystem particleSystem)
    {
        isControllable = false;
        // Movement first: when it is disabled it stops the engine sound on this same AudioSource,
        // which would also cut the explosion if it were already playing
        GetComponent<PlayerMovement>().enabled = false;
        audioSource.Stop();
        audioSource.PlayOneShot(audioClip);
        particleSystem.Play();
    }

    void ReloadScene()
    {
        // Stop the running tweens so they don't point to objects of the scene being unloaded
        DOTween.KillAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
