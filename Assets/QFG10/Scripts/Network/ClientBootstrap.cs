using UnityEngine;
using Cysharp.Threading.Tasks;
using Unity.Netcode;

namespace QFG10.Network
{
    public class ClientBootstrap : MonoBehaviour
    {

        [SerializeField]
        private GameObject GameInput;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        async void Start()
        {
            Debug.Log("Waiting for NetworkManager.Singleton");
            await UniTask.WaitUntil(() => NetworkManager.Singleton != null);
            Debug.Log("Starting client");
            NetworkManager.Singleton.StartClient();
            Debug.Log("Waiting for client to start");
            await UniTask.WaitUntil(() => NetworkManager.Singleton.IsListening);
            Debug.Log("client started");

            GameInput.SetActive(true);
        }
    }
}
