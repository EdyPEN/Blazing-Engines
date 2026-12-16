using System.Runtime.CompilerServices;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class Player1Ui : NetworkBehaviour
{
    [Header("UI")]
    public Canvas player1Canvas;
    public TMP_Text speedText;
    public Player1Movement player1Movement;

    void Start()
    {
        if (IsHost)
            player1Canvas.enabled = true;
        else
            player1Canvas.enabled = false;
    }

    void Update()
    {
        if (!player1Canvas.enabled || speedText == null || player1Movement == null) return;

        speedText.text = "SPEED: " + Mathf.RoundToInt(player1Movement.Velocity.z * 4f);
    }
}