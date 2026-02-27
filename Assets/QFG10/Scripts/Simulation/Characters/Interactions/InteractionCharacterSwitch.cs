using QFG10.Input;
using System;
using Unity.Netcode;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace QFG10.Simulation.Characters.Interactions
{
    public class InteractionCharacterSwitch : NetworkBehaviour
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

            SwitchCharacterRpc(targetCharacter.NetworkObjectId, NetworkManager.Singleton.LocalClientId);
        }


        [Rpc(SendTo.Server)]
        public void SwitchCharacterRpc(ulong targetCharacter, ulong prevCharacter)
        {
            CharacterManager.SwitchCharacters(targetCharacter, prevCharacter);
        }
    }
}
