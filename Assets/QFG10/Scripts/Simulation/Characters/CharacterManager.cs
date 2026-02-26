using System;
using Unity.Netcode;
using UnityEngine;
using QFG10.Network;
using System.Collections.Generic;

namespace QFG10.Simulation.Characters
{
    public static class CharacterManager
    {
        private static NetworkObject currentCharacter;
        private static bool initialized;

        public static void RegisterLocalPlayer(NetworkObject currentCharacter)
        {
            if (initialized) return;
            initialized = true;
            CharacterManager.currentCharacter = currentCharacter;
        }

        internal static void SwitchCharacters(ulong targetCharacter, ulong previousCharacter)
        {
            throw new NotImplementedException();

            //if (targetChar.RequestOwnership() == NetworkObject.OwnershipRequestStatus.RequestSent)
            //    currentCharacter.RemoveOwnership();
            //else
            //    Debug.LogError($"{typeof(CharacterManager)}.{nameof(SwitchChars)}" +
            //        $" RequestOwnership failed. Current character is still assigned to the player");
        }
    }
}