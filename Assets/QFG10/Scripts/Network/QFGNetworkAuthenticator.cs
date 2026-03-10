using Mirror;
using UnityEngine;

namespace QFG10.Network
{
    public class QFGNetworkAuthenticator : NetworkAuthenticator
    {
        public override void OnStartServer()
        {
            NetworkServer.RegisterHandler<AuthRequestMessage>(OnAuthRequest, false);
        }

        public override void OnClientAuthenticate()
        {
            NetworkClient.ReplaceHandler<AuthResponseMessage>(OnAuthResponse, false);
            NetworkClient.ReplaceHandler<ReconnectResultMessage>(OnReconnectResult, false);
            string guid = PlayerPrefs.GetString("PlayerGuid", string.Empty);
            NetworkClient.Send(new AuthRequestMessage { guid = guid });
        }

        public override void OnServerAuthenticate(NetworkConnectionToClient conn)
        {
            // wait for client to send AuthRequestMessage
        }

        private void OnAuthRequest(NetworkConnectionToClient conn, AuthRequestMessage msg)
        {
            bool isReconnect = !string.IsNullOrEmpty(msg.guid)
                && PlayerSessionManager.Instance.IsKnownGuid(msg.guid);

            string guid = isReconnect
                ? msg.guid
                : System.Guid.NewGuid().ToString();

            PlayerSessionManager.Instance.RegisterConnection(guid, conn);
            ServerAccept(conn);
            conn.Send(new AuthResponseMessage { guid = guid });

            if (isReconnect)
                PlayerSessionManager.Instance.TryRestoreCharacter(conn);
        }

        private void OnAuthResponse(AuthResponseMessage msg)
        {
            PlayerPrefs.SetString("PlayerGuid", msg.guid);
            PlayerPrefs.Save();
            ClientAccept();
        }

        private void OnReconnectResult(ReconnectResultMessage msg)
        {
            switch (msg.result)
            {
                case ReconnectResult.CharacterRestored:
                    // TODO: notify UI "resuming"
                    break;
                case ReconnectResult.CharacterUnavailable:
                    // TODO: notify UI "your previous character is unavailable, please select one"
                    break;
                case ReconnectResult.NoCharacterFound:
                    // TODO: notify UI "please select a character"
                    break;
            }
        }
    }
}