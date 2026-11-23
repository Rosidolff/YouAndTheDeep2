using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Keeps the menu music playing between scenes. It goes on the music object of the Menu scene and survives
/// the scene changes: if the next scene plays the same song on the music mixer group, that copy is silenced
/// and this one goes on without starting again. If the next scene has another song, or no music, it stops.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    private static MusicPlayer current;

    AudioSource audioSource;

    /// <summary>
    /// Forgets the player when Play starts in the Editor. Domain reload is off in this project,
    /// so static fields would otherwise keep the values of the previous play session.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => current = null;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (current != null && current.audioSource.clip == audioSource.clip)
        {
            Destroy(gameObject); // The same song is already playing
            return;
        }
        if (current != null) Destroy(current.gameObject);

        current = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Subscribed here and not in Awake, so the scene where it was born is not checked
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (current == this) current = null;
    }

    /// <summary>
    /// Looks at the music of the new scene: the same song is silenced, so this one keeps playing;
    /// another song, or no music at all, stops this one.
    /// </summary>
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (current != this) return;

        bool sameSong = false;
        foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (source == audioSource || source.outputAudioMixerGroup != audioSource.outputAudioMixerGroup) continue;

            if (source.clip != audioSource.clip)
            {
                Destroy(gameObject); // The new scene has its own song
                return;
            }
            source.Stop();
            sameSong = true;
        }

        if (!sameSong) Destroy(gameObject);
    }
}
