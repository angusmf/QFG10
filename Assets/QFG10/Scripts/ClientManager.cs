using Mirror;
using System;
using UnityEngine;

public class ClientManager : NetworkBehaviour
{
    public Action ClientStarted;

    public static ClientManager Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public override void OnStartClient()
    {
        ClientStarted();
    }
}
