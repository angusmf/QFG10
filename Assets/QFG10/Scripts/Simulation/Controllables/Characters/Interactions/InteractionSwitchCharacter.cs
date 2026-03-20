//using Cysharp.Threading.Tasks;
//using Mirror;
//using QFG10.Input;
//using UnityEngine;

//namespace QFG10.Simulation.Characters.Interactions
//{
//    /// <summary>
//    /// Transfers control from the connection's current character to a clicked
//    /// server-owned QFGCharacterController. The previous character reverts to NPC control.
//    ///
//    /// Attach to a standalone scene object alongside the other interactions.
//    /// </summary>
//    public class InteractionSwitchCharacter : NetworkBehaviour
//    {
//        private async void Awake()
//        {
//            await UniTask.WaitUntil(() => PlayerInputManager.Instance != null);
//            PlayerInputManager.Instance.ActionClickGameObject += OnClickGameObject;
//        }

//        private void OnDestroy()
//        {
//            if (PlayerInputManager.Instance != null)
//                PlayerInputManager.Instance.ActionClickGameObject -= OnClickGameObject;
//        }

//        private void OnClickGameObject(GameObject clicked)
//        {
//            if (!clicked.TryGetComponent<QFGCharacterController>(out _)) return;

//            NetworkIdentity targetIdentity = clicked.GetComponent<NetworkIdentity>();
//            if (targetIdentity == null) return;

//            // Don't switch to something we already control
//            if (targetIdentity.isOwned) return;

//            CmdSwitchCharacter(targetIdentity);
//        }

//        [Command(requiresAuthority = false)]
//        private void CmdSwitchCharacter(NetworkIdentity target, NetworkConnectionToClient sender = null)
//        {
//            if (sender == null) return;
//            PossessionManager.Instance.SwitchCharacter(sender, target);
//        }
//    }
//}
