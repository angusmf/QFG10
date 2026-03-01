using Cysharp.Threading.Tasks;
using QFG10.Network;
using System;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Add this component to the same GameObject as
/// the NetworkManager component.
/// </summary>
public class StartMenu : MonoBehaviour
{
    ClientBootstrap clientBootstrap;
    ServerBootstrap serverBootstrap;
    HostBootstrap hostBootstrap;

    bool error = false;

    private void Awake()
    {
        hostBootstrap = GetComponent<HostBootstrap>();
        clientBootstrap = GetComponent<ClientBootstrap>();
        serverBootstrap = GetComponent<ServerBootstrap>();


        if (clientBootstrap == null && serverBootstrap == null && hostBootstrap == null)
        {
            error = true;
            Debug.LogException(new NullReferenceException("Must have client, server or host bootstrap or both"), this);
        }
    }

    private void OnGUI()
    {
        //both bootstraps are missing
        if (error) return;
        
        //client or server should be started by their bootstrap
        if (clientBootstrap == null || serverBootstrap == null) return;

        //Server or client is already started
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening) return;        

        GUILayout.BeginArea(new Rect(10, 10, 300, 300));

        if (NetworkManager.Singleton != null && !NetworkManager.Singleton.IsListening && !error)
        {
            StartButtons();
        }
        else
        {
            StatusLabels();
        }

        GUILayout.EndArea();
    }

    private void StartButtons()
    {
        //if (GUILayout.Button("Host"))
          //  GetComponent<HostBootstrap>().enabled = true;

        if (GUILayout.Button("Client"))
            GetComponent<ClientBootstrap>().enabled = true;
        
        if (GUILayout.Button("Server"))
            GetComponent<ServerBootstrap>().enabled = true;
        
    }

    private void StatusLabels()
    {
        if (NetworkManager.Singleton == null) return;
        string mode = "UNKNOWN";
        if (error) mode = "ERROR";
        else
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost)
                mode = "Host";
            else
                if (NetworkManager.Singleton.IsServer)
                    mode = "Server";
            else
                if (NetworkManager.Singleton.IsClient)
                    mode = "Client";
        }
        GUILayout.Label("Transport: " +
            NetworkManager.Singleton.NetworkConfig.NetworkTransport.GetType().Name);
        GUILayout.Label("Mode: " + mode);
    }
}