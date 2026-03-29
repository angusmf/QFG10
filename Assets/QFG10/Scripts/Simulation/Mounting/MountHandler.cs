using Mirror;
using QFG10.Network;
using QFG10.Simulation.Characters;

namespace QFG10.Simulation.Characters.Interactions
{
    public class MountHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            var mountComponent = target.FindComponent<MountComponent>();
            if (mountComponent == null || mountComponent.IsRidden) return false;

            NetworkIdentity riderIdentity = null;
            RiderComponent riderComponent = null;
            foreach (var identity in sender.owned)
            {
                var rc = identity.FindComponent<RiderComponent>();
                if (rc != null)
                {
                    riderIdentity = identity;
                    riderComponent = rc;
                    break;
                }
            }

            if (riderIdentity == null) return false;
            if (riderComponent.IsRiding) return false;

            var proximity = target.FindComponent<ProximityComponent>();
            if (proximity == null || !proximity.IsInRange(riderIdentity.transform.position)) return false;

            target.AssignClientAuthority(sender);

            mountComponent.Mount(riderIdentity, sender);
            var networkPlayer = sender.identity.FindComponent<QFGNetworkPlayer>();
            networkPlayer?.SetControlledCharacter(target);
            return true;
        }
    }
}