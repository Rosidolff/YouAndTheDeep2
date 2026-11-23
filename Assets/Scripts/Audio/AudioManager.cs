using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/// <summary>
/// Volume board: connects the Master, Music and SFX sliders to the audio mixer and saves each value
/// in PlayerPrefs, so the volume is kept between games.
/// </summary>
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    [Header("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    void Start()
    {
        // Read the saved values and apply them to the sliders and the mixer
        masterSlider.value = PlayerPrefs.GetFloat(GameKeys.MasterVolume, 1f);
        musicSlider.value = PlayerPrefs.GetFloat(GameKeys.MusicVolume, 0.8f);
        sfxSlider.value = PlayerPrefs.GetFloat(GameKeys.SFXVolume, 1f);

        SetMasterVolume(masterSlider.value);
        SetMusicVolume(musicSlider.value);
        SetSFXVolume(sfxSlider.value);
    }

    public void SetMasterVolume(float value)
    {
        SetVolume(GameKeys.MasterVolume, value);
    }

    public void SetMusicVolume(float value)
    {
        SetVolume(GameKeys.MusicVolume, value);
    }

    public void SetSFXVolume(float value)
    {
        SetVolume(GameKeys.SFXVolume, value);
    }

    /// <summary>
    /// Converts a slider value from 0 to 1 into decibels, sets it on the exposed mixer parameter and saves it.
    /// </summary>
    private void SetVolume(string parameter, float value)
    {
        float decibels = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
        audioMixer.SetFloat(parameter, decibels);
        PlayerPrefs.SetFloat(parameter, value);
    }
}
