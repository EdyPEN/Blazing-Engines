using UnityEngine;
using Unity.Netcode;

public class CameraPicker : NetworkBehaviour
{
    [SerializeField] private Camera camera1;
    [SerializeField] private AudioListener audioListener1;

    [SerializeField] private Camera camera2;
    [SerializeField] private AudioListener audioListener2;
    public override void OnNetworkSpawn()
    {
        if (IsHost)
        {
            camera1.gameObject.SetActive(true);
            audioListener1.enabled = true;

            camera2.gameObject.SetActive(false);
            audioListener2.enabled = false;
        }
        else
        {
            camera2.gameObject.SetActive(true);
            audioListener2.enabled = true;

            camera1.gameObject.SetActive(false);
            audioListener1.enabled = false;
        }
    }
}
