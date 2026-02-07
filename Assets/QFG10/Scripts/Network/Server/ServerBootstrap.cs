using Cysharp.Threading.Tasks;
using Unity.Multiplayer;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ServerBootstrap : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {

        Debug.Log("Waiting for NetworkManager.Singleton");
        await UniTask.WaitUntil(() => NetworkManager.Singleton != null);
        Debug.Log("Starting server");
        NetworkManager.Singleton.StartServer();
        Debug.Log("Waiting for server to start");
        await UniTask.WaitUntil(() => NetworkManager.Singleton.IsListening);
        Debug.Log("server started");
    }
}
