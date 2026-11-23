using DG.Tweening;
using UnityEngine;

/// <summary>
/// Health of anything the torpedoes can destroy: breakable rocks and enemies. It shakes when hit,
/// and explodes when its health reaches zero.
/// </summary>
public class ObstacleHealth : MonoBehaviour
{
    [SerializeField] private int currentHealth = 3;
    [SerializeField] private ParticleSystem explosionParticleSystem;

    [Header("Hit Settings")]
    [SerializeField] private float shakeStrength = 0.15f;
    [SerializeField] private float shakeDuration = 0.2f;

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;

        if (currentHealth > 0)
        {
            // The model shakes, not the root, so it never fights the movement or the inflating of the creature
            Transform model = transform.childCount > 0 ? transform.GetChild(0) : transform;
            model.DOComplete();
            model.DOShakePosition(shakeDuration, shakeStrength);
        }
        else
        {
            ParticleSystem explosion = Instantiate(explosionParticleSystem);
            explosion.transform.position = transform.position;
            explosion.Play();

            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        transform.DOKill();
        if (transform.childCount > 0) transform.GetChild(0).DOKill(); // The hit shake runs on the model
    }
}
