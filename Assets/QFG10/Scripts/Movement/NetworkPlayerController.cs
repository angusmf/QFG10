using Unity.Netcode;
using UnityEngine;

public class NetworkPlayerController : NetworkBehaviour
{
    private KinematicPlayerController playerController;

    private void Awake()
    {
        playerController = GetComponent<KinematicPlayerController>();
        if (!IsOwner) playerController.enabled = false;
    }
}
