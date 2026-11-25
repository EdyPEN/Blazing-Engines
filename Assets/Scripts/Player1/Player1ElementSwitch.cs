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

    private void Start()
    {
        carOriginalMaterials = carMeshRenderer.materials;
    }

    // Update is called once per frame
    void Update()
    {
        HandleElementSwitching();
    }

    void HandleElementSwitching()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) player1CurrentElement = Elements.Fire;
            if (Keyboard.current.digit2Key.wasPressedThisFrame) player1CurrentElement = Elements.Ice;
            if (Keyboard.current.digit3Key.wasPressedThisFrame) player1CurrentElement = Elements.Lightning;
            if (Keyboard.current.digit4Key.wasPressedThisFrame) player1CurrentElement = Elements.Chaos;
            if (Keyboard.current.digit5Key.wasPressedThisFrame) player1CurrentElement = Elements.Ground;

            Debug.Log(carMeshRenderer.materials[0]);
            Debug.Log(carElementMaterials);
            carMeshRenderer.materials[0] = carElementMaterials[(int)player1CurrentElement];
        }
    }
}
