using Mirror;
using System.Collections.Generic;
using UnityEngine;
using QFG10.Input;

namespace QFG10.Simulation.Characters.Interactions
{
    public class CharacterInteractionHandler : NetworkBehaviour
    {
        private ClickHandlerCoordinator _coordinator;

        private void Start()
        {
            if (!isServer) return;
            _coordinator = new ClickHandlerCoordinator(new List<IClickHandler>
            {
                new GetCharacterHandler(),
                new SwitchCharacterHandler()
            });
        }

        public override void OnStartClient()
        {
            var clickHandler = FindFirstObjectByType<ClickHandler2D>();
            if (clickHandler != null)
                clickHandler.OnClickedGameObject += OnClickedGameObject;
        }

        private void OnDestroy()
        {
            var clickHandler = FindFirstObjectByType<ClickHandler2D>();
            if (clickHandler != null)
                clickHandler.OnClickedGameObject -= OnClickedGameObject;
        }

        private void OnClickedGameObject(GameObject clicked)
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