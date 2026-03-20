using Mirror;

public interface IClickHandler
    {
        bool TryHandle(NetworkIdentity target, NetworkConnectionToClient sender);
    }