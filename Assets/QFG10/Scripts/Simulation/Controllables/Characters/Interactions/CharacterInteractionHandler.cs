using Mirror;
using System.Collections.Generic;
using UnityEngine;
using QFG10.Input;
using QFG10.Simulation.Relationships;

namespace QFG10.Simulation.Characters.Interactions
{
    public class CharacterInteractionHandler : NetworkBehaviour
    {
        [SerializeField] private RelationshipType mountedRelationshipType;

        private ClickHandlerCoordinator _coordinator;

        public override void OnStartServer()
        {
            _coordinator = new ClickHandlerCoordinator(new List<IClickHandler>
            {
                new DismountHandler(),
                new MountHandler(mountedRelationshipType),
                new GetCharacterHandler(),
                new SwitchCharacterHandler()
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
            if (target.FindComponent<IControllable>() == null)
                return;
            _coordinator.Handle(target, sender);
        }
    }
}