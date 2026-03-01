using UnityEngine;
using Unity.Netcode;
using Cysharp.Threading.Tasks;
using QFG10.Input;

namespace QFG10.Simulation.Characters.Interactions
{
    public class InteractionGetCharacter : NetworkBehaviour
    {
        private async void Awake()
        {
            await UniTask.WaitWhile(()=> PlayerInputManager.Instance == null);
            PlayerInputManager.Instance.ActionClickGameObject += OnActionClickGameObject;
        }

        private void OnActionClickGameObject(GameObject gameObject)
        {
            if (!gameObject.TryGetComponent<QFGCharacterController>(out QFGCharacterController targetCharacter)) return;

            if (targetCharacter == null || targetCharacter.OwnerClientId != 0) return;

            GetCharacterRpc(targetCharacter.NetworkObjectId, NetworkManager.Singleton.LocalClientId);
        }


        [Rpc(SendTo.Server)]
        public void GetCharacterRpc(ulong targetCharacter, ulong clientID)
        {
            //GameManager.Instance.CharacterManager.GetCharacter(targetCharacter, clientID);
            Debug.Log($"GetCharacterRpc called with targetCharacter: {targetCharacter}, clientID: {clientID}");
             CharacterManager.SwitchCharacters(targetCharacter, clientID);
        }
    }
}
