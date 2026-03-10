using Mirror;
using QFG10.Network;
using UnityEngine;
public class QFGNetworkManager : NetworkManager
{
    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        Debug.Log("QFGNetworkManager disconnect");
        PlayerSessionManager.Instance.OnPlayerDisconnected(conn);
        base.OnServerDisconnect(conn);
        
    }
}
