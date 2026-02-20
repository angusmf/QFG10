using Cysharp.Threading.Tasks;
using QFG10.Simulation.Characters;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace QFG10.Network {

    public class HostBootstrap : MonoBehaviour
    {
        private async void Start()
        {
            await StartHost();
            //new BootstrapUtil().Bootstrap();
            
        }

        private static async UniTask StartHost()
        {
            Debug.Log("Waiting for NetworkManager.Singleton");
            await UniTask.WaitUntil(() => NetworkManager.Singleton != null);
            Debug.Log("Starting host");
            NetworkManager.Singleton.StartHost();
            Debug.Log("Waiting for host to start");
            await UniTask.WaitUntil(() => NetworkManager.Singleton.IsListening);
            Debug.Log("host started");
        }
    }
}
