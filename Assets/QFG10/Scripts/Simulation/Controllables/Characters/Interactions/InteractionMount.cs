//using Cysharp.Threading.Tasks;
//using Mirror;
//using QFG10.Input;
//using QFG10.Simulation.Characters.Relationships;
//using UnityEngine;

//namespace QFG10.Simulation.Characters.Interactions
//{
//    /// <summary>
//    /// Mounts the connection's current character onto a clicked mountable target.
//    /// The current character becomes a passenger; control passes to the mount.
//    ///
//    /// The clicked object must have a RelationshipParticipant supporting Mountable.
//    /// Eligibility is validated authoritatively on the server by PossessionManager.
//    ///
//    /// Attach to a standalone scene object alongside the other interactions.
//    /// </summary>
//    public class InteractionMount : NetworkBehaviour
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
//            // Client-side early out: target must have a RelationshipParticipant that
//            // supports Mountable. This is a courtesy check only — server validates fully.
//            if (!clicked.TryGetComponent<RelationshipParticipant>(out var participant)) return;
//            if (!participant.definition.SupportsRole(RelationshipType.Mountable)) return;

//            NetworkIdentity targetIdentity = clicked.GetComponent<NetworkIdentity>();
//            if (targetIdentity == null) return;

//            // Don't try to mount something we already control
//            if (targetIdentity.isOwned) return;

//            CmdMount(targetIdentity);
//        }

//        [Command(requiresAuthority = false)]
//        private void CmdMount(NetworkIdentity target, NetworkConnectionToClient sender = null)
//        {
//            if (sender == null) return;
//            //PossessionManager.Instance.Mount(sender, target);
//        }
//    }
//}
