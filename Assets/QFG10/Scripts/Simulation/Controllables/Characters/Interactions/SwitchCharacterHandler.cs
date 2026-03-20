using Mirror;

namespace QFG10.Simulation.Characters.Interactions
{
    public class SwitchCharacterHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            // only handle controllable objects that aren't already claimed
            var controllable = target.GetComponent<IControllable>();
            if (controllable == null || !controllable.playerControllable) return false;
            if (target.connectionToClient != null) return false;

            // only handle if the sender already controls an object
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

            // proximity check against current character's position
            var proximity = target.GetComponent<ProximityComponent>();
            if (proximity == null || !proximity.IsInRange(current.transform.position))
                return false;

            current.RemoveClientAuthority();
            target.AssignClientAuthority(sender);
            return true;
        }
    }
}