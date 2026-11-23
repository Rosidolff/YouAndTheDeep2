using UnityEngine;

/// <summary>
/// Fires torpedoes taken from the object pool. Ammo has no upper limit, because the torpedoes left
/// at the end of a level add to the score. Only one torpedo can be in the water at a time, and an
/// empty tube slowly gets one back so the player never gets stuck in front of a rock to break.
/// </summary>
public class PlayerShooting : MonoBehaviour
{
    [Header("Ammo Settings")]
    [SerializeField] private int currentAmmo = 10;
    [SerializeField] private bool infiniteAmmo = false;
    [SerializeField] private float emptyReloadSeconds = 6f;

    [Header("Shooting Settings")]
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private float bulletRate = 0.25f;
    [SerializeField] private int bulletDamage = 1;
    [SerializeField] private bool singleTorpedo = true;

    [SerializeField] private Transform bulletSpawnPoint;

    private ObjectPool bulletPool;
    private GameObject activeBullet;
    private Vector3 spawnPointOffset; // Position of the spawn point at the bow, facing right

    private float lastShotTime = 0f;
    private float emptySince = -1f;

    public int CurrentAmmo { get => currentAmmo; }

    /// <summary>There is ammo and no torpedo in the water.</summary>
    public bool IsTorpedoLoaded { get => (currentAmmo > 0 || infiniteAmmo) && !IsTorpedoInWater(); }

    void Start()
    {
        bulletPool = GetComponent<ObjectPool>();
        spawnPointOffset = bulletSpawnPoint.localPosition;
    }

    void Update()
    {
        ProcessEmptyReload();
    }

    public void RecoverAmmo(int amount)
    {
        currentAmmo += amount;
        Debug.Log("Ammo: " + currentAmmo);
    }

    public bool CanShoot()
    {
        // A torpedo is loaded and the shot rate allows it
        return IsTorpedoLoaded && Time.time - lastShotTime >= bulletRate;
    }

    /// <summary>
    /// Points the spawn point at the given angle from the bow and shoots a torpedo from the object pool in that direction.
    /// </summary>
    public void Shoot(float angle, bool facingRight)
    {
        if (CanShoot())
        {
            AimSpawnPoint(angle, facingRight);
            // Update last shot time.
            lastShotTime = Time.time;
            // Reduce the ammo.
            if (!infiniteAmmo) currentAmmo--;
            // Get a torpedo from the object pool.
            GameObject bullet = bulletPool.GetObjectFromPool();
            activeBullet = bullet;
            bullet.GetComponent<ProjectileController>().SetDamage(bulletDamage);
            // Set the torpedo's position and rotation to the spawn point.
            bullet.transform.position = bulletSpawnPoint.position;
            bullet.transform.rotation = bulletSpawnPoint.rotation;

            // Set the torpedo's velocity to move it forward.
            Rigidbody bulletRigidbody = bullet.GetComponent<Rigidbody>();
            bulletRigidbody.linearVelocity = bulletSpawnPoint.up * bulletSpeed;
        }
    }

    /// <summary>
    /// Places the spawn point at the bow, rotated by the given angle, always on the side the submarine faces.
    /// </summary>
    private void AimSpawnPoint(float angle, bool facingRight)
    {
        float side = facingRight ? 1f : -1f;
        Quaternion turn = Quaternion.Euler(0f, 0f, angle * side);

        bulletSpawnPoint.position = transform.position + turn * new Vector3(spawnPointOffset.x * side, spawnPointOffset.y, 0f);
        bulletSpawnPoint.rotation = turn * Quaternion.Euler(0f, 0f, -90f * side);
    }

    private bool IsTorpedoInWater()
    {
        return singleTorpedo && activeBullet != null && activeBullet.activeInHierarchy;
    }

    /// <summary>
    /// With the ammo at zero, gives back one torpedo every few seconds.
    /// </summary>
    private void ProcessEmptyReload()
    {
        if (infiniteAmmo || emptyReloadSeconds <= 0f) return;

        if (currentAmmo > 0)
        {
            emptySince = -1f;
            return;
        }

        if (emptySince < 0f) emptySince = Time.time;
        if (Time.time - emptySince >= emptyReloadSeconds) currentAmmo = 1;
    }
}
