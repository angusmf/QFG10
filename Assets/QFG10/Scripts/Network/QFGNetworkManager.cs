using Mirror;
using UnityEngine;
using QFG10.Network;

public class QFGNetworkManager : NetworkManager
{
    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        PlayerSessionManager.Instance.OnPlayerDisconnected(conn);
        base.OnServerDisconnect(conn);
    }
}