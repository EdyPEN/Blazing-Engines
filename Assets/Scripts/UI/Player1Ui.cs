using System.Runtime.CompilerServices;
using Unity.Netcode;
using UnityEngine;

public class Player1Ui : NetworkBehaviour
{
    [Header("UI")]
    public Canvas player1Canvas;

    void Start()
    {
        if (IsHost)
            player1Canvas.enabled = true;
        else
            player1Canvas.enabled = false;
    }
}
