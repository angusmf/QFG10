using Mirror;
using QFG10.Network;
using QFG10.Simulation.Characters;

namespace QFG10.Simulation.Characters.Interactions
{
    public class DismountHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            RiderComponent riderComponent = null;
            NetworkIdentity riderIdentity = null;
            foreach (var identity in sender.owned)
            {
                var rc = identity.FindComponent<RiderComponent>();
                if (rc != null && rc.IsRiding)
                {
                    riderComponent = rc;
                    riderIdentity = identity;
                    break;
                }
            }

            if (riderComponent == null) return false;
            if (riderComponent.CurrentMount != target) return false;

            var mountComponent = target.FindComponent<MountComponent>();
            if (mountComponent == null) return false;

            mountComponent.Dismount(sender);

            target.RemoveClientAuthority();
            var networkPlayer = sender.identity.FindComponent<QFGNetworkPlayer>();
            networkPlayer?.SetControlledCharacter(riderIdentity);

            return true;
        }
    }
}