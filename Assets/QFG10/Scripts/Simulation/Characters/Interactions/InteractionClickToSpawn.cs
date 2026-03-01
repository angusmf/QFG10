using UnityEngine;
using Unity.Netcode;
using Cysharp.Threading.Tasks;
using QFG10.Input;

namespace QFG10.Simulation.Characters.Interactions
{
    public class InteractionClickToSpawn: NetworkBehaviour
    {
        public NetworkObject myNewPlayer;
        private async void Awake()
        {
            await UniTask.WaitWhile(()=> PlayerInputManager.Instance == null);
            PlayerInputManager.Instance.ActionClickGameObject += OnActionClickGameObject;
            Debug.Log("Init InteractionClickToSpawn");
        }

        private void OnActionClickGameObject(GameObject gameObject)
        {
            Debug.Log("CLICK TO SPAWN OnActionClickedGameObject");
            ClickToSpawnRpc(NetworkManager.Singleton.LocalClientId);
        }


        [Rpc(SendTo.Server)]
        public void ClickToSpawnRpc(ulong requestingClientId)
        {
            Debug.LogWarning("ClickToSpawnRpc");
            NetworkManager.Singleton.SpawnManager.InstantiateAndSpawn(myNewPlayer, requestingClientId, isPlayerObject: true, position: new Vector3(-5, 4, 0));
        }
    }
}