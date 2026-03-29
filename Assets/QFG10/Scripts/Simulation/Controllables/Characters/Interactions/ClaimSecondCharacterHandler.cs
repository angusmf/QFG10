using Mirror;
using QFG10.Simulation;

namespace QFG10.Simulation.Characters.Interactions
{
    public class ClaimSecondCharacterHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            var controllable = target.GetComponent<IControllable>();
            if (controllable == null || !controllable.playerControllable) return false;
            if (target.connectionToClient != null) return false;

            target.AssignClientAuthority(sender);
            return true;
        }
    }
}