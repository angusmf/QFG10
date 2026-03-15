using Newtonsoft.Json.Linq;
using QFG10.Persistence;
using UnityEngine;

namespace QFG10.Simulation
{
    public class PositionSaveComponent : MonoBehaviour, ISaveable
    {
        public string SaveKey => $"{GetComponent<RuntimeStableId>()?.StableId ?? GetComponent<SceneStableId>()?.StableId}:{GetType().Name}";
        public string PrefabKey => GetComponent<RuntimeStableId>()?.PrefabKey;

        private void Start()
        {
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