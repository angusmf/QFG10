using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Characters.Interactions
{
    public class SwitchCharacterHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            // Only handle controllable characters that aren't already claimed
            if (!target.TryGetComponent<QFGCharacterController>(out var controller)) return false;
            if (!controller.playerControllable) return false;
            if (controller.connectionToClient != null) return false;

            // Only handle if the sender already controls a character
            QFGCharacterController currentCharacter = null;
            foreach (var identity in sender.owned)
            {
                if (identity.TryGetComponent<QFGCharacterController>(out var owned))
                {
                    currentCharacter = owned;
                    break;
                }
            }

            if (currentCharacter == null) return false;

            // Removing authority returns the old character to server control, restarting
            // the server physics loop and reverting it to NpcInput automatically.
            Debug.Log($"Before Remove currentCharacter.connectionToClient == null: {currentCharacter.connectionToClient == null}");
            currentCharacter.GetComponent<NetworkIdentity>().RemoveClientAuthority();
            Debug.Log($"After Remove currentCharacter.connectionToClient == null: {currentCharacter.connectionToClient == null}");

            // Assigning authority to the new character starts the owning client's physics
            // loop and switches it to PlayerCharacterInput automatically.
            target.AssignClientAuthority(sender);
            return true;
        }
    }
}