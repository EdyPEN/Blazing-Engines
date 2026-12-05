using UnityEngine;
using Unity.Netcode;

public class Player1CameraMovement : NetworkBehaviour
{
    [SerializeField] GameObject player1;
    [SerializeField] Vector3 cameraOffset;
    [SerializeField] int minFOV;
    [SerializeField] int maxFOV;

    Player1Movement player1Script;
    new Camera camera;

    private void Start()
    {
        camera = GetComponent<Camera>();
        player1Script = player1.GetComponent<Player1Movement>();
    }

    private void LateUpdate()
    {
        float targetFOV = MapSpeedToRange(minFOV, maxFOV);
        camera.fieldOfView = targetFOV;
        if (player1Script.isFalling) return;

        transform.position = new Vector3
        (
            player1Script.roadOffset,
            player1.transform.position.y + cameraOffset.y,
            player1.transform.position.z + cameraOffset.z
        );
    }
    public float MapSpeedToRange(float outputMin, float outputMax)
    {
        float speedRatio = Mathf.InverseLerp(player1Script.minSpeed, player1Script.maxBoostedSpeed, player1Script.currentSpeed);

        return Mathf.Lerp(outputMin, outputMax, speedRatio);
    }
}
