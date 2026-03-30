using Newtonsoft.Json.Linq;
using QFG10.Persistence;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public class CharacterNameComponent : MonoBehaviour, ISaveable
    {
        public string CharacterName { get; private set; }

        private string _saveKey;

        public string SaveKey => _saveKey;
        public string PrefabKey => null;

        private void Start()
        {
            var stableId = this.FindComponent<RuntimeStableId>()?.StableId
                        ?? this.FindComponent<SceneStableId>()?.StableId;
            _saveKey = $"{stableId}:{GetType().Name}";
            SaveManager.Instance.Register(this);
        }

        private void OnDestroy()
        {
            SaveManager.Instance.Unregister(this);
        }

        public void SetName(string name)
        {
            CharacterName = name;
        }

        public JObject Save()
        {
            return new JObject { ["name"] = CharacterName };
        }

        public void Load(JObject data)
        {
            CharacterName = data["name"].Value<string>();
        }
    }
}