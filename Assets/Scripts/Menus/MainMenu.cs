using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject quitPanel;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Animator cameraAnimator;
    [SerializeField] private Animator bulletAnimator;
    private const string BulletState = "BulletAnimation";
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private const string OptionsState = "OptionsAnimation";
    private const string QuitState = "QuitAnimation";

    void Start()
    {
        GlobalAudioSettings audioSettings = GlobalAudioSettings.Instance;

        if (audioSettings != null)
        {
            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.SetValueWithoutNotify(audioSettings.MusicVolume);
                musicVolumeSlider.onValueChanged.AddListener(audioSettings.SetMusicVolume);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.SetValueWithoutNotify(audioSettings.SfxVolume);
                sfxVolumeSlider.onValueChanged.AddListener(audioSettings.SetSfxVolume);
            }
        }

        ShowMain();
    }

    public void Play()
    {
        SceneManager.LoadScene("OnlineMenu");
    }

    public void OpenOptions()
    {
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);
        cameraAnimator.SetFloat(SpeedHash, 1f);
        cameraAnimator.Play(OptionsState, 0, 0f);
        bulletAnimator.SetFloat(SpeedHash, 1f);
        bulletAnimator.Play(BulletState, 0, 0f);
    }

    public void CloseOptions()
    {
        PlayerPrefs.Save();
        cameraAnimator.SetFloat(SpeedHash, -1f);
        cameraAnimator.Play(OptionsState, 0, 1f);
        bulletAnimator.SetFloat(SpeedHash, 0f);
        bulletAnimator.Play(BulletState, 0, 0f);
        ShowMain();
    }

    public void OpenQuit()
    {
        mainPanel.SetActive(false);
        quitPanel.SetActive(true);
        cameraAnimator.SetFloat(SpeedHash, 1f);
        cameraAnimator.Play(QuitState, 0, 0f);
    }

    public void ConfirmQuit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void CancelQuit()
    {
        cameraAnimator.SetFloat(SpeedHash, -1f);
        cameraAnimator.Play(QuitState, 0, 1f);
        ShowMain();
    }

    void ShowMain()
    {
        mainPanel.SetActive(true);
        optionsPanel.SetActive(false);
        quitPanel.SetActive(false);
    }
}