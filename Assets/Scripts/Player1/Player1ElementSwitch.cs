using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using static ElementsScript;

public class Player1ElementSwitch : NetworkBehaviour
{
    public Material[] carElementMaterials;
    public Material[] carOriginalMaterials;

    public MeshRenderer carMeshRenderer;


    public static Elements player1CurrentElement;
    public static Elements player1ElementResistance;
    public static Elements player1ElementWeakness;

    private Elements player1PreviousElement;

    private void Start()
    {
        carOriginalMaterials = carMeshRenderer.sharedMaterials;
        ApplyElementMaterial();
    }

    private void Update()
    {
        HandleElementSwitching();

        if (player1PreviousElement != player1CurrentElement)
        {
            ApplyElementMaterial();
        }
    }

    private void ApplyElementMaterial()
    {
        int elementIndex = (int)player1CurrentElement;

        Material[] materials = carMeshRenderer.sharedMaterials;

        materials[0] = carElementMaterials[elementIndex];
        carMeshRenderer.sharedMaterials = materials;

        player1PreviousElement = player1CurrentElement;
    }

    private void HandleElementSwitching()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame) player1CurrentElement = Elements.Fire;
        if (Keyboard.current.digit2Key.wasPressedThisFrame) player1CurrentElement = Elements.Ice;
        if (Keyboard.current.digit3Key.wasPressedThisFrame) player1CurrentElement = Elements.Lightning;
        if (Keyboard.current.digit4Key.wasPressedThisFrame) player1CurrentElement = Elements.Chaos;
        if (Keyboard.current.digit5Key.wasPressedThisFrame) player1CurrentElement = Elements.Ground;
    }
}
