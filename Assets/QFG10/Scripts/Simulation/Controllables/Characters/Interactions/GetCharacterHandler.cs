using Mirror;
using QFG10.Network;
using QFG10.Simulation.Relationships;

namespace QFG10.Simulation.Characters.Interactions
{
    public class GetCharacterHandler : IClickHandler
    {
        public bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            var controllable = target.GetComponent<IControllable>();
            if (controllable == null || !controllable.playerControllable) return false;
            if (target.connectionToClient != null) return false;

            var networkPlayer = sender.identity.GetComponent<QFGNetworkPlayer>();
            if (networkPlayer == null) return false;

            if (networkPlayer.controlledCharacter != null) return false;

            AuthorityManager.Instance.AssignSubtreeAuthority(target, sender);
            networkPlayer.SetControlledCharacter(target);
            return true;
        }
    }
}
