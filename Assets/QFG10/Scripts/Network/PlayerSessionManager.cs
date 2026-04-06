using Mirror;
using System.Collections.Generic;
using QFG10.Simulation;
using UnityEngine;

namespace QFG10.Network
{
    public enum ReconnectResult
    {
        CharacterRestored,
        CharacterUnavailable,
        NoCharacterFound
    }

    public class PlayerSessionManager
    {
        private static PlayerSessionManager _instance;
        public static PlayerSessionManager Instance => _instance ??= new PlayerSessionManager();

        public static void ResetInstance() => _instance = new PlayerSessionManager();

        private readonly Dictionary<string, NetworkIdentity> _characterByGuid = new();
        private readonly Dictionary<NetworkConnectionToClient, string> _guidByConnection = new();

        public void RegisterConnection(string guid, NetworkConnectionToClient conn)
        {
            _guidByConnection[conn] = guid;
        }

        public bool IsKnownGuid(string guid)
        {
            return _characterByGuid.ContainsKey(guid);
        }

        public void TryRestoreCharacter(NetworkConnectionToClient conn)
        {
            ReconnectResult result;

            if (!_guidByConnection.TryGetValue(conn, out var guid))
            {
                result = ReconnectResult.NoCharacterFound;
            }
            else if (!_characterByGuid.TryGetValue(guid, out var identity) || identity == null)
            {
                result = ReconnectResult.NoCharacterFound;
            }
            else if (identity.connectionToClient != null)
            {
                result = ReconnectResult.CharacterUnavailable;
            }
            else
            {
                identity.AssignClientAuthority(conn);
                result = ReconnectResult.CharacterRestored;
            }

            conn.Send(new ReconnectResultMessage { result = result });
        }

        public void OnPlayerDisconnected(NetworkConnectionToClient conn)
        {
            if (!_guidByConnection.TryGetValue(conn, out var guid)) return;

            var owned = new List<NetworkIdentity>(conn.owned);
            foreach (var identity in owned)
            {
                if (identity.FindComponent<IControllable>() != null)
                {
                    _characterByGuid[guid] = identity;
                    identity.RemoveClientAuthority();
                    break;
                }
            }

            _guidByConnection.Remove(conn);
        }
    }
}