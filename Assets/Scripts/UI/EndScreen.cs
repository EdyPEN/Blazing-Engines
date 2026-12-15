using System.Threading.Tasks;
using Unity.Netcode;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text hazardsText;

    private bool shown;

    public static bool Showing;
    public static bool Leaving;

    void Start()
    {
        panel.SetActive(false);
        Showing = false;
        Leaving = false;
    }

    void Update()
    {
        ScoreManager score = ScoreManager.Instance;
        if (score == null || !score.GameOver.Value || Leaving) return;

        if (!shown)
        {
            shown = true;
            Showing = true;
            panel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        Refresh(score);
    }

    void Refresh(ScoreManager score)
    {
        int minutes = Mathf.FloorToInt(score.FinalTime.Value / 60f);
        int seconds = Mathf.FloorToInt(score.FinalTime.Value % 60f);

        scoreText.text = "Score: " + score.Score.Value;
        timeText.text = "Time: " + minutes.ToString("00") + ":" + seconds.ToString("00");

        bool isPlayer1 = NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost;
        hazardsText.text = isPlayer1
            ? "Hazards destroyed: " + score.HazardsDestroyed.Value
            : "Hazards deployed: " + score.HazardsSent.Value;
    }

    public async void Back()
    {
        NetworkManager net = NetworkManager.Singleton;

        if (net != null)
        {
            OnlineSession online = net.GetComponent<OnlineSession>();
            if (online != null && online.InSession)
                await online.Leave();

            if (net != null && net.IsListening)
                net.Shutdown();

            while (net != null && net.ShutdownInProgress)
                await Task.Yield();

            if (net != null)
                Destroy(net.gameObject);
        }

        SceneManager.LoadScene("OnlineMenu");
    }
}