using Mirror;

namespace QFG10.Simulation.Characters.Interactions
{
    public class GetCharacterHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            // only handle controllable objects that aren't already claimed
            var controllable = target.GetComponent<IControllable>();
            if (controllable == null || !controllable.playerControllable) return false;
            if (target.connectionToClient != null) return false;

            // only handle if the sender doesn't already control an object
            foreach (var identity in sender.owned)
                if (identity.GetComponent<IControllable>() != null) return false;

            target.AssignClientAuthority(sender);
            return true;
        }
    }
}