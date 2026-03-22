using Mirror;
using QFG10.Network;

namespace QFG10.Simulation.Characters.Interactions
{
    public class GetCharacterHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            var controllable = target.GetComponent<IControllable>();
            if (controllable == null || !controllable.playerControllable) return false;
            if (target.connectionToClient != null) return false;

            foreach (var identity in sender.owned)
                if (identity.GetComponent<IControllable>() != null) return false;

            target.AssignClientAuthority(sender);

            var playerObject = sender.identity.GetComponent<QFGNetworkPlayer>();
            if (playerObject != null)
                playerObject.SetControlledCharacter(target);

            return true;
        }
    }
}