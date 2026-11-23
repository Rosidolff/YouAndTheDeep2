using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Projectile fired by the submarine (today, the torpedo). It damages what it hits, explodes with an impact sound and goes back to the pool,
/// or goes back on its own when its life time ends. Trigger zones and the invisible ceiling never stop it.
/// </summary>
public class ProjectileController : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float bulletLifeTime = 1f;
    [SerializeField] private ParticleSystem impactParticleSystem;
    [SerializeField] private float impactShakeForce = 0.15f; // Small camera shake where it hits

    private int damage;
    private CinemachineImpulseSource impulseSource;
    private bool hasHit;

    void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    void OnEnable()
    {
        hasHit = false;
        CancelInvoke(nameof(DeactivateBullet));
        Invoke(nameof(DeactivateBullet), bulletLifeTime);
    }

    public void SetDamage(int bulletDamage)
    {
        damage = bulletDamage;
    }

    private void DeactivateBullet()
    {
        gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;
        if (other.CompareTag("Player")) return;
        if (other.CompareTag("PowerUp")) return;
        if (other.isTrigger) return;
        if (other.name.StartsWith("CeilingLimit")) return; // the invisible ceiling only stops the submarine

        hasHit = true;

        ObstacleHealth obstacleHealth = other.GetComponentInParent<ObstacleHealth>();

        if (obstacleHealth != null)
        {
            obstacleHealth.TakeDamage(damage);
        }

        ParticleSystem impact = Instantiate(impactParticleSystem);
        impact.transform.position = transform.position;
        impact.Play();
        impact.GetComponent<AudioSource>().Play(); // The impact sound lives on the impact particles
        impulseSource.GenerateImpulseWithForce(impactShakeForce);

        DeactivateBullet();
    }
}
