using Mirror;
using System;
using UnityEngine;

namespace QFG10.Network
{
    public class QFGNetworkPlayer : NetworkBehaviour
    {
        [SyncVar(hook = nameof(HandleControlledCharacterSyncVar))]
        public NetworkIdentity controlledCharacter;

        public static event Action<NetworkIdentity, NetworkIdentity> OnControlledCharacterChanged;

        private void HandleControlledCharacterSyncVar(NetworkIdentity oldValue, NetworkIdentity newValue)
        {
            OnControlledCharacterChanged?.Invoke(oldValue, newValue);
        }

        public void SetControlledCharacter(NetworkIdentity character)
        {
            controlledCharacter = character;
        }
    }
}