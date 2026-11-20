using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Respawn point. When the submarine goes through it, it is saved in PlayerPrefs, so after dying,
/// or after closing the game, the level starts again from here.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private int checkpointId = 1; // Unique number inside the level
    [SerializeField] private ParticleSystem checkpointEffect;

    string saveKey;

    void Start()
    {
        saveKey = "Checkpoint_" + SceneManager.GetActiveScene().name;

        // If this is the saved checkpoint, the submarine starts here
        if (PlayerPrefs.GetInt(saveKey, 0) == checkpointId)
        {
            FindAnyObjectByType<PlayerMovement>().transform.position = new Vector3(transform.position.x, transform.position.y, 0f);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerPrefs.GetInt(saveKey, 0) != checkpointId)
        {
            PlayerPrefs.SetInt(saveKey, checkpointId);
            PlayerPrefs.Save();
            if (checkpointEffect != null) checkpointEffect.Play();
            Debug.Log("Checkpoint saved: " + checkpointId);
        }
    }
}
