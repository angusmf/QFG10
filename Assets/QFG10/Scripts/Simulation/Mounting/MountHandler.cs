using Mirror;
using QFG10.Network;
using QFG10.Simulation.Characters;
using QFG10.Simulation.Relationships;

namespace QFG10.Simulation.Characters.Interactions
{
    public class MountHandler : IClickHandler
    {
        private readonly RelationshipType _mountedType;

        public MountHandler(RelationshipType mountedType)
        {
            _mountedType = mountedType;
        }

        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            var mountComponent = target.FindComponent<MountComponent>();
            if (mountComponent == null || mountComponent.IsRidden) return false;

            var networkPlayer = sender.identity.FindComponent<QFGNetworkPlayer>();
            if (networkPlayer == null) return false;

            var controlledCharacter = networkPlayer.controlledCharacter;
            if (controlledCharacter == null) return false;

            var riderComponent = controlledCharacter.FindComponent<RiderComponent>();
            if (riderComponent == null || riderComponent.IsRiding) return false;

            var proximity = target.FindComponent<ProximityComponent>();
            if (proximity == null || !proximity.IsInRange(controlledCharacter.transform.position)) return false;

            // mount is parent (root), rider is child
            RelationshipManager.Instance.Link(target, controlledCharacter, _mountedType);
            AuthorityManager.Instance.AssignSubtreeAuthority(target, sender);

            networkPlayer.SetControlledCharacter(target);
            return true;
        }
    }
}
