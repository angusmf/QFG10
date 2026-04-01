using Mirror;
using QFG10.Network;
using QFG10.Simulation.Relationships;

namespace QFG10.Simulation.Characters.Interactions
{
    public class SwitchCharacterHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            var controllable = target.GetComponent<IControllable>();
            if (controllable == null || !controllable.playerControllable) return false;
            if (target.connectionToClient != null) return false;

            var networkPlayer = sender.identity.GetComponent<QFGNetworkPlayer>();
            if (networkPlayer == null) return false;

            var current = networkPlayer.controlledCharacter;
            if (current == null) return false;

            var proximity = target.GetComponent<ProximityComponent>();
            if (proximity == null || !proximity.IsInRange(current.transform.position)) return false;

            AuthorityManager.Instance.ReleaseSubtreeAuthority(current);
            AuthorityManager.Instance.AssignSubtreeAuthority(target, sender);

            networkPlayer.SetControlledCharacter(target);
            return true;
        }
    }
}
