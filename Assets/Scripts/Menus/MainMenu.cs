using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject quitPanel;
    [SerializeField] private Slider volumeSlider;

    void Start()
    {
        float volume = PlayerPrefs.GetFloat("volume", 1f);
        volumeSlider.SetValueWithoutNotify(volume);
        AudioListener.volume = volume;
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
    }

    public void CloseOptions()
    {
        PlayerPrefs.Save();
        ShowMain();
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("volume", volume);
    }

    public void OpenQuit()
    {
        mainPanel.SetActive(false);
        quitPanel.SetActive(true);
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
        ShowMain();
    }

    void ShowMain()
    {
        mainPanel.SetActive(true);
        optionsPanel.SetActive(false);
        quitPanel.SetActive(false);
    }
}