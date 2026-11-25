using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Draws every object of a scene during its first frames, so the browser compiles all the shaders at the start
/// instead of freezing the game the first time each object appears on screen (the WebGL hitches).
/// The view does not change: only the culling of the camera is widened for a few frames, so things outside
/// the screen are also drawn. It is created by itself in every scene, no need to place it.
/// </summary>
public class ShaderWarmup : MonoBehaviour
{
    [Header("Warmup Settings")]
    [SerializeField] private int warmupFrames = 3;
    [SerializeField] private float cullingSize = 1500f; // Half size of the box drawn around the camera

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        new GameObject("SYS_ShaderWarmup").AddComponent<ShaderWarmup>();
    }

    IEnumerator Start()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            for (int i = 0; i < warmupFrames; i++)
            {
                // A box around the camera instead of its frustum: everything in the level gets drawn
                cam.cullingMatrix = Matrix4x4.Ortho(-cullingSize, cullingSize, -cullingSize, cullingSize, -cullingSize, cullingSize)
                    * cam.worldToCameraMatrix;
                yield return null;
            }
            cam.ResetCullingMatrix();
            Debug.Log("Shader warmup done in " + SceneManager.GetActiveScene().name);
        }
        Destroy(gameObject);
    }
}
