using Unity.Netcode;
using UnityEngine;

namespace QFG10.Simulation.Network
{
    public class NetworkPlayerController : NetworkBehaviour
    {
        private QFGCharacterController controller;

        private void Awake()
        {
            controller = GetComponent<QFGCharacterController>();
            if (!IsOwner) controller.enabled = false;            
        }        
    }
}