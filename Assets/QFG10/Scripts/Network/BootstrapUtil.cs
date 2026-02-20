using QFG10.Simulation.Characters;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace QFG10.Network
{
    public class BootstrapUtil
    {
        private List<QFGCharacterController> characterList;

        public void Bootstrap()
        {
            GetCharacters();
            EnableCharacters();
        }

        private void EnableCharacters()
        {
            foreach (var character in characterList)
                character.gameObject.SetActive(true);
        }

        //Store a reference to all the characters already in the scene when it loads
        private void GetCharacters()
        {
            var characters = Object.FindObjectsByType<QFGCharacterController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            characterList = characters.ToList();
        }
    }
}