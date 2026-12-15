using UnityEngine;
using UnityEngine.Audio;

public class GlobalAudioSettings : MonoBehaviour
{
    private const string MusicVolumeKey = "musicVolume";
    private const string SfxVolumeKey = "sfxVolume";
    private const string MusicParameter = "MusicVolume";
    private const string SfxParameter = "SfxVolume";

    public static GlobalAudioSettings Instance { get; private set; }

    [SerializeField] private AudioMixer audioMixer;

    public float MusicVolume => PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
    public float SfxVolume => PlayerPrefs.GetFloat(SfxVolumeKey, 1f);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ApplyVolume(MusicParameter, MusicVolume);
        ApplyVolume(SfxParameter, SfxVolume);
    }

    public void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MusicVolumeKey, volume);
        ApplyVolume(MusicParameter, volume);
    }

    public void SetSfxVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(SfxVolumeKey, volume);
        ApplyVolume(SfxParameter, volume);
    }

    private void ApplyVolume(string parameter, float volume)
    {
        if (audioMixer == null)
            return;

        float decibels = volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f;
        audioMixer.SetFloat(parameter, decibels);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}