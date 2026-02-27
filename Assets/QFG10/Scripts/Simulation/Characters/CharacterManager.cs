using System;
using Unity.Netcode;
using UnityEngine;
using QFG10.Network;
using System.Collections.Generic;

namespace QFG10.Simulation.Characters
{
    public static class CharacterManager
    {
        internal static void SwitchCharacters(ulong targetCharacterId, ulong requestingClientId)
        {
            if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(targetCharacterId, out NetworkObject newCharacter))
            {
                Debug.LogWarning($"Target character ID {targetCharacterId} not found.");
                return;
            }
            if (newCharacter.OwnerClientId != NetworkManager.ServerClientId)
            {
                Debug.LogWarning($"Target character ID {targetCharacterId} is owned by another player.");
                return;
            }
            if (NetworkManager.Singleton.ConnectedClients.Count > 0)
            {
                foreach (var ownedObj in NetworkManager.Singleton.ConnectedClients[requestingClientId].OwnedObjects)
                {
                    Debug.Log($"TAG {ownedObj.tag}");
                    if (ownedObj.CompareTag("Character") && !ownedObj.CompareTag("Player"))
                    {
                        Debug.Log("removing ownership");
                        ownedObj.RemoveOwnership();
                    }                       
                }
                Debug.Log("adding ownership");
                newCharacter.ChangeOwnership(requestingClientId);
            }
            else
                Debug.LogWarning("ConnectedClients doesn't contain any clients");
        }
    }
}