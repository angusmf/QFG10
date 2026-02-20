using Cysharp.Threading.Tasks;
using QFG10.Simulation.Characters;
using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace QFG10.Network
{
    public class ServerBootstrap : MonoBehaviour
    {

        private async void Start()
        {
            await StartServer();
            //new BootstrapUtil().Bootstrap();
            
        }

        private static async UniTask StartServer()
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
}
