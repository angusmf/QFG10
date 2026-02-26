using Unity.Netcode;
using UnityEngine;

namespace QFG10.Network.Player {
    public class QFGNetworkPlayer : NetworkBehaviour
    {
        public override void OnNetworkSpawn()
        {
            Debug.Log($"Player {NetworkObjectId}");
        }
    } 
}
