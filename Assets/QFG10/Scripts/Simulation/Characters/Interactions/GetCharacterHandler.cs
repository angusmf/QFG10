using Mirror;

namespace QFG10.Simulation.Characters.Interactions
{
    public class GetCharacterHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            // Only handle controllable characters that aren't already claimed
            if (!target.TryGetComponent<QFGCharacterController>(out var controller)) return false;
            if (!controller.playerControllable) return false;
            if (controller.connectionToClient != null) return false;

            // Only handle if the sender doesn't already control a character
            foreach (var identity in sender.owned)
                if (identity.TryGetComponent<QFGCharacterController>(out _)) return false;

            // Assigning authority causes the owning client's physics loop to start running,
            // picking up PlayerCharacterInput automatically. The server loop stops for this object.
            target.AssignClientAuthority(sender);
            return true;
        }
    }
}