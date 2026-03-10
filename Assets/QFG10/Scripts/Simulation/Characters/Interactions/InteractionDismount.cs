//using Cysharp.Threading.Tasks;
//using Mirror;
//using QFG10.Input;
//using QFG10.Simulation.Characters.Relationships;
//using UnityEngine;

//namespace QFG10.Simulation.Characters.Interactions
//{
//    /// <summary>
//    /// Dismounts one level when the player clicks either the mount they're controlling
//    /// or the rider they most recently mounted from. Configure via dismountByClickingMount.
//    ///
//    /// Control returns to the passenger directly below the current mount.
//    /// For full chain unwind use PossessionManager.DismountAll directly.
//    ///
//    /// Attach to a standalone scene object alongside the other interactions.
//    /// </summary>
//    public class InteractionDismount : NetworkBehaviour
//    {
//        [Tooltip("True: player clicks the mount (the object they're controlling) to dismount.\n" +
//                 "False: player clicks the rider (the passenger below) to dismount.")]
//        [SerializeField] private bool dismountByClickingMount = true;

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
//            if (!clicked.TryGetComponent<RelationshipParticipant>(out var participant)) return;
//            if (!clicked.TryGetComponent<NetworkIdentity>(out var identity)) return;

//            if (dismountByClickingMount)
//            {
//                // Player clicks the object they currently control (the mount).
//                // isOwned is true on the local client for the object this connection controls.
//                if (!identity.isOwned) return;

//                // Must actually have a passenger — otherwise this is just a regular click
//                if (participant.Passengers.Count == 0) return;
//            }
//            else
//            {
//                // Player clicks a rider (a passenger on their current mount).
//                // The rider is server-owned (authority was removed when they mounted),
//                // so isOwned will be false. We identify it by it having a CurrentHost.
//                if (identity.isOwned) return;
//                if (participant.CurrentHost == null) return;
//            }

//            CmdDismount();
//        }

//        [Command(requiresAuthority = false)]
//        private void CmdDismount(NetworkConnectionToClient sender = null)
//        {
//            if (sender == null) return;
//            //PossessionManager.Instance.DismountOneLevel(sender);
//        }
//    }
//}
