using Newtonsoft.Json.Linq;
using QFG10.Persistence;
using UnityEngine;

namespace QFG10.Simulation
{
    public class PositionSaveComponent : MonoBehaviour, ISaveable
    {
        private string _saveKey;
        private string _prefabKey;

        public string SaveKey => _saveKey;
        public string PrefabKey => _prefabKey;

        private void Awake()
        {
            _prefabKey = GetComponent<RuntimeStableId>()?.PrefabKey;
        }

        private void Start()
        {
            var stableId = GetComponent<RuntimeStableId>()?.StableId
                        ?? GetComponent<SceneStableId>()?.StableId;
            _saveKey = $"{stableId}:{GetType().Name}";
            _prefabKey = GetComponent<RuntimeStableId>()?.PrefabKey;
            SaveManager.Instance.Register(this);
        }

        private void OnDestroy()
        {
            SaveManager.Instance.Unregister(this);
        }

        public JObject Save()
        {
            return new JObject
            {
                ["position"] = new JObject
                {
                    ["x"] = transform.position.x,
                    ["y"] = transform.position.y,
                    ["z"] = transform.position.z
                }
            };
        }

        public void Load(JObject data)
        {
            var pos = data["position"];
            transform.position = new Vector3(
                pos["x"].Value<float>(),
                pos["y"].Value<float>(),
                pos["z"].Value<float>()
            );
        }
    }
}