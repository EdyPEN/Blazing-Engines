using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class LeaveMenu : MonoBehaviour
{
    [SerializeField] private GameObject leavePanel;
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private EndScreen endScreen;

    private bool leaving;

    void Start()
    {
        leavePanel.SetActive(false);
        confirmPanel.SetActive(false);
    }

    void Update()
    {
        if (leaving) return;

        ScoreManager score = ScoreManager.Instance;
        if (EndScreen.Showing || (score != null && score.GameOver.Value))
        {
            leavePanel.SetActive(false);
            confirmPanel.SetActive(false);
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame) return;

        if (leavePanel.activeSelf || confirmPanel.activeSelf)
        {
            leavePanel.SetActive(false);
            confirmPanel.SetActive(false);
        }
        else
        {
            leavePanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void Quit()
    {
        leavePanel.SetActive(false);
        confirmPanel.SetActive(true);
    }

    public void No()
    {
        confirmPanel.SetActive(false);
        leavePanel.SetActive(true);
    }

    public async void Yes()
    {
        leaving = true;
        EndScreen.Leaving = true;
        leavePanel.SetActive(false);
        confirmPanel.SetActive(false);

        ScoreManager.LeaveMatch();
        await Task.Delay(800);

        endScreen.Back();
    }
}