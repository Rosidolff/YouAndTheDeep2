using UnityEngine;

/// <summary>
/// Torpedo fired by the submarine. It damages what it hits, explodes with an impact sound and goes back to the pool,
/// or goes back on its own when its life time ends. Trigger zones and the invisible ceiling never stop it.
/// </summary>
public class BulletController : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float BulletlifeTime = 1f;
    [SerializeField] private ParticleSystem impactParticlesSystem;

    private int damage;
    private bool hasHit;

    void OnEnable()
    {
        hasHit = false;
        CancelInvoke(nameof(DeactivateBullet));
        Invoke(nameof(DeactivateBullet), BulletlifeTime);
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

        ObstacleHealthManager obstacleHealth = other.GetComponentInParent<ObstacleHealthManager>();

        if (obstacleHealth != null)
        {
            obstacleHealth.TakeDamage(damage);
        }

        ParticleSystem impact = Instantiate(impactParticlesSystem);
        impact.transform.position = transform.position;
        impact.Play();
        impact.GetComponent<AudioSource>().Play(); // The impact sound lives on the impact particles

        DeactivateBullet();
    }
}
