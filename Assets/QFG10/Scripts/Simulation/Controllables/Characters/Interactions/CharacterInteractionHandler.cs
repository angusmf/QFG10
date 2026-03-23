using Mirror;
using System.Collections.Generic;
using UnityEngine;
using QFG10.Input;

namespace QFG10.Simulation.Characters.Interactions
{
    public class CharacterInteractionHandler : NetworkBehaviour
    {
        private ClickHandlerCoordinator _coordinator;

        public override void OnStartServer()
        {
            _coordinator = new ClickHandlerCoordinator(new List<IClickHandler>
            {
                new DismountHandler(),
                new MountHandler(),
                new GetCharacterHandler(),
                new SwitchCharacterHandler()
                //new ClaimSecondCharacterHandler() //for testing with two characters
            });
        }

        public override void OnStartClient()
        {
            var clickHandler = FindFirstObjectByType<ClickHandler2D>();
            if (clickHandler != null)
                clickHandler.OnClickedObject += OnClickedObject;
        }

        private void OnDestroy()
        {
            var clickHandler = FindFirstObjectByType<ClickHandler2D>();
            if (clickHandler != null)
                clickHandler.OnClickedObject -= OnClickedObject;
        }

        private void OnClickedObject(GameObject clicked)
        {
            if (!clicked.TryGetComponent<NetworkIdentity>(out var identity)) return;
            CmdHandleClick(identity);
        }

        [Command(requiresAuthority = false)]
        private void CmdHandleClick(NetworkIdentity target, NetworkConnectionToClient sender = null)
        {
            if (sender == null) return;
            _coordinator.Handle(target, sender);
        }
    }
}