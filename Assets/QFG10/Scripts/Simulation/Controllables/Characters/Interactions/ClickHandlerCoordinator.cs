using System.Collections.Generic;
using Mirror;

namespace QFG10.Simulation.Characters.Interactions
{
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
                    return;
        }
    }
}