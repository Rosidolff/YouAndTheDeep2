using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawn zone for sea creatures. When the submarine enters the zone, it spawns enemies at its spawn
/// points one after another, keeping a maximum alive at the same time, until it has spawned them all.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxAlive = 3;
    [SerializeField] private int totalEnemies = 6;

    List<GameObject> aliveEnemies = new List<GameObject>();
    int spawnedCount;
    bool isActive;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isActive)
        {
            isActive = true;
            InvokeRepeating(nameof(SpawnEnemy), 0f, spawnInterval);
        }
    }

    /// <summary>
    /// Spawns one enemy at a random spawn point, if there is room for it.
    /// </summary>
    private void SpawnEnemy()
    {
        aliveEnemies.RemoveAll(enemy => enemy == null); // Destroyed enemies leave the list

        if (spawnedCount >= totalEnemies)
        {
            CancelInvoke(nameof(SpawnEnemy));
            return;
        }
        if (aliveEnemies.Count >= maxAlive) return;

        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject enemy = Instantiate(enemyPrefab, point.position, enemyPrefab.transform.rotation);
        aliveEnemies.Add(enemy);
        spawnedCount++;
    }
}
