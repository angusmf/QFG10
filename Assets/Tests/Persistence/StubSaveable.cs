using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using QFG10.Persistence;

namespace QFG10.Tests
{
    public class StubSaveable : ISaveable
    {
        private readonly Dictionary<string, string> _state = new();

        public string SaveKey { get; }
        public string PrefabKey { get; }

        public StubSaveable(string saveKey, string prefabKey)
        {
            SaveKey = saveKey;
            PrefabKey = prefabKey;
        }

        public void SetState(string key, string value) => _state[key] = value;
        public string GetState(string key) => _state.TryGetValue(key, out var v) ? v : null;

        public JObject Save()
        {
            var obj = new JObject();
            foreach (var kvp in _state)
                obj[kvp.Key] = kvp.Value;
            return obj;
        }

        public void Load(JObject data)
        {
            _state.Clear();
            foreach (var prop in data.Properties())
                _state[prop.Name] = prop.Value.Value<string>();
        }
    }
}