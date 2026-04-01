using Mirror;
using QFG10.Network;
using QFG10.Simulation.Characters;
using QFG10.Simulation.Relationships;

namespace QFG10.Simulation.Characters.Interactions
{
    public class DismountHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            var networkPlayer = sender.identity.FindComponent<QFGNetworkPlayer>();
            if (networkPlayer == null) return false;

            var controlledCharacter = networkPlayer.controlledCharacter;
            if (controlledCharacter == null) return false;

            // Player controls the mount — must be clicking it to dismount
            if (controlledCharacter != target) return false;

            var mountComponent = controlledCharacter.FindComponent<MountComponent>();
            if (mountComponent == null || !mountComponent.IsRidden) return false;

            var riderIdentity = mountComponent.rider;

            // Unlink the rider (child) from the mount (parent)
            RelationshipManager.Instance.Unlink(riderIdentity);
            AuthorityManager.Instance.ReleaseAuthority(target);
            AuthorityManager.Instance.AssignAuthority(riderIdentity, sender);

            networkPlayer.SetControlledCharacter(riderIdentity);
            return true;
        }
    }
}
