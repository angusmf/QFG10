using Mirror;
using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation.Characters.Interactions
{
    public interface IClickHandler
    {
        bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender);
    }
    public class ClickHandlerCoordinator
    {
        private readonly List<IClickHandler> _handlers;

        public ClickHandlerCoordinator(List<IClickHandler> handlers)
        {
            _handlers = handlers;
        }

        public void Handle(NetworkIdentity target, NetworkConnectionToClient sender)
        {
            foreach (var handler in _handlers)
                if (handler.TryHandle(target, sender)) 
                {
                    Debug.Log($"Click handler {handler.GetType()} succeeded");
                    return;
                }
        }
    }
}