using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public class CharacterNameNetwork : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnNameChanged))]
        private string characterName;

        private CharacterNameComponent nameComponent;

        private void Awake()
        {
            nameComponent = GetComponent<CharacterNameComponent>();
        }

        public void SetName(string name)
        {
            characterName = name;
            nameComponent.SetName(name);
        }

        private void OnNameChanged(string oldValue, string newValue)
        {
            nameComponent.SetName(newValue);
        }
    }
}