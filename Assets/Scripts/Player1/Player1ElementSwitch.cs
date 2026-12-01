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

    private readonly NetworkVariable<Elements> currentElement = new NetworkVariable<Elements>(
        Elements.Fire,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        carOriginalMaterials = carMeshRenderer.sharedMaterials;
        currentElement.OnValueChanged += OnElementChanged;
        ApplyElement(currentElement.Value);
    }

    public override void OnNetworkDespawn()
    {
        currentElement.OnValueChanged -= OnElementChanged;
    }

    private void Update()
    {
        if (!IsOwner)
            return;

        HandleElementSwitching();
    }

    private void HandleElementSwitching()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) SetElementServerRpc(Elements.Fire);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SetElementServerRpc(Elements.Ice);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) SetElementServerRpc(Elements.Lightning);
        if (Keyboard.current.digit4Key.wasPressedThisFrame) SetElementServerRpc(Elements.Chaos);
        if (Keyboard.current.digit5Key.wasPressedThisFrame) SetElementServerRpc(Elements.Ground);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void SetElementServerRpc(Elements element)
    {
        if (!System.Enum.IsDefined(typeof(Elements), element))
            return;

        currentElement.Value = element;
    }

    private void OnElementChanged(Elements previousElement, Elements newElement)
    {
        ApplyElement(newElement);
    }

    private void ApplyElement(Elements element)
    {
        int elementIndex = (int)element;

        if (carMeshRenderer == null ||
            carElementMaterials == null ||
            elementIndex < 0 ||
            elementIndex >= carElementMaterials.Length ||
            carElementMaterials[elementIndex] == null)
        {
            return;
        }

        Material[] materials = carMeshRenderer.sharedMaterials;
        if (materials.Length == 0)
            return;

        materials[0] = carElementMaterials[elementIndex];
        carMeshRenderer.sharedMaterials = materials;
        player1CurrentElement = element;
    }
}
