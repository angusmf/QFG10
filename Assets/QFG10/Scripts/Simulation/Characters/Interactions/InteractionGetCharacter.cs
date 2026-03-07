using Cysharp.Threading.Tasks;
using Mirror;
using QFG10.Input;
using UnityEngine;

namespace QFG10.Simulation.Characters.Interactions
{
    /// <summary>
    /// Handles the case where a player connection has no active character yet.
    /// Clicking a server-owned QFGCharacterController assigns it as their character.
    ///
    /// Attach to a standalone scene object alongside the other interactions.
    /// </summary>
    public class InteractionGetCharacter : NetworkBehaviour
    {
        private async void Awake()
        {
            await UniTask.WaitUntil(() => PlayerInputManager.Instance != null);
            PlayerInputManager.Instance.ActionClickGameObject += OnClickGameObject;
        }

        private void OnDestroy()
        {
            if (PlayerInputManager.Instance != null)
                PlayerInputManager.Instance.ActionClickGameObject -= OnClickGameObject;
        }

        private void OnClickGameObject(GameObject clicked)
        {
            // Only act if the clicked object is a character controller
            if (!clicked.TryGetComponent<QFGCharacterController>(out _)) return;

            NetworkIdentity targetIdentity = clicked.GetComponent<NetworkIdentity>();
            if (targetIdentity == null) return;

            CmdGetOrSwitchCharacter(targetIdentity);
        }

        [Command(requiresAuthority = false)]
        private void CmdGetOrSwitchCharacter(NetworkIdentity target, NetworkConnectionToClient sender = null)
        {
            if (sender == null) return;
            //PossessionManager.Instance.GetOrSwitchCharacter(sender, target);
        }
    }
}
