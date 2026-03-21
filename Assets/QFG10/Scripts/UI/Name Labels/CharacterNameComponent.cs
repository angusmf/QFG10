using Newtonsoft.Json.Linq;
using QFG10.Persistence;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public class CharacterNameComponent : MonoBehaviour, ISaveable
    {


        public string CharacterName { get; private set; }

        public string SaveKey => $"{GetComponentInParent<RuntimeStableId>()?.StableId ?? GetComponentInParent<SceneStableId>()?.StableId}:{GetType().Name}";
        public string PrefabKey => null;

        private void Start()
        {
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