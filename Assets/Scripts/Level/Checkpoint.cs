using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Respawn point. When the submarine goes through it, the position of its SpawnPoint child is kept,
/// so after dying the level starts again from there. Only a checkpoint further right than the saved one
/// counts, so going back never moves the respawn backwards. The checkpoint is forgotten when the game closes.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint; // Where the submarine appears; move it in the Scene view

    private static bool hasCheckpoint;
    private static Vector2 savedPosition;
    private static string savedScene;

    /// <summary>
    /// Clears the checkpoint when Play starts in the Editor. Domain reload is off in this project,
    /// so static fields would otherwise keep the values of the previous play session.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => ClearCheckpoint();

    void Start()
    {
        ProcessSpawn();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        ProcessSave();
    }

    /// <summary>
    /// Forgets the saved checkpoint, so the next level starts from the beginning.
    /// </summary>
    public static void ClearCheckpoint()
    {
        hasCheckpoint = false;
    }

    /// <summary>
    /// Saves this checkpoint if it is further right than the saved one in this level.
    /// </summary>
    void ProcessSave()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        bool sameScene = hasCheckpoint && savedScene == sceneName;

        if (sameScene && spawnPoint.position.x <= savedPosition.x) return; // Only move forward

        hasCheckpoint = true;
        savedPosition = spawnPoint.position;
        savedScene = sceneName;
    }

    /// <summary>
    /// If this is the saved checkpoint, moves the submarine to its SpawnPoint when the level loads.
    /// </summary>
    void ProcessSpawn()
    {
        if (!hasCheckpoint || savedScene != SceneManager.GetActiveScene().name) return;
        if ((Vector2)spawnPoint.position != savedPosition) return;

        Transform player = FindAnyObjectByType<PlayerMovement>().transform;
        Vector3 position = new Vector3(savedPosition.x, savedPosition.y, 0f);
        player.position = position;

        // Move the Rigidbody too, or the physics step can put the submarine back at the level start
        Rigidbody playerRigidbody = player.GetComponent<Rigidbody>();
        if (playerRigidbody != null) playerRigidbody.position = position;
        Debug.Log("Respawn at checkpoint " + position);
    }

    /// <summary>
    /// Draws the SpawnPoint in the Scene view so it can be placed without selecting it.
    /// </summary>
    void OnDrawGizmos()
    {
        if (spawnPoint == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(spawnPoint.position, 0.75f);
    }
}
