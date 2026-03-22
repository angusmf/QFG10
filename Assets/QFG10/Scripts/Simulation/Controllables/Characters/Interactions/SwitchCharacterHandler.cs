using Mirror;
using QFG10.Network;

namespace QFG10.Simulation.Characters.Interactions
{
    public class SwitchCharacterHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            var controllable = target.GetComponent<IControllable>();
            if (controllable == null || !controllable.playerControllable) return false;
            if (target.connectionToClient != null) return false;

            NetworkIdentity current = null;
            foreach (var identity in sender.owned)
            {
                if (identity.GetComponent<IControllable>() != null)
                {
                    current = identity;
                    break;
                }
            }

            if (current == null) return false;

            var proximity = target.GetComponent<ProximityComponent>();
            if (proximity == null || !proximity.IsInRange(current.transform.position))
                return false;

            current.RemoveClientAuthority();
            target.AssignClientAuthority(sender);

            var playerObject = sender.identity.GetComponent<QFGNetworkPlayer>();
            if (playerObject != null)
                playerObject.SetControlledCharacter(target);

            return true;
        }
    }
}