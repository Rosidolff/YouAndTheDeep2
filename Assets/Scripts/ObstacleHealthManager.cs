using DG.Tweening;
using UnityEngine;

/// <summary>
/// Health of anything the torpedoes can destroy: breakable rocks and enemies. It shakes when hit,
/// and explodes when its health reaches zero.
/// </summary>
public class ObstacleHealthManager : MonoBehaviour
{
    [SerializeField] private int currentHealth = 3;
    [SerializeField] private ParticleSystem explosionParticlesSystem;

    [Header("Hit Settings")]
    [SerializeField] private float shakeStrength = 0.15f;
    [SerializeField] private float shakeDuration = 0.2f;

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;

        if (currentHealth > 0)
        {
            transform.DOComplete();
            transform.DOShakePosition(shakeDuration, shakeStrength);
        }
        else
        {
            ParticleSystem explosion = Instantiate(explosionParticlesSystem);
            explosion.transform.position = transform.position;
            explosion.Play();

            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
