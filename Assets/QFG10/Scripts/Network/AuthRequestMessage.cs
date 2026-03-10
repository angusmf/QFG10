using Mirror;

namespace QFG10.Network
{
    public struct AuthRequestMessage : NetworkMessage
    {
        public string guid;
    }

    public struct AuthResponseMessage : NetworkMessage
    {
        public string guid;
    }

    public struct ReconnectResultMessage : NetworkMessage
    {
        public ReconnectResult result;
    }
}