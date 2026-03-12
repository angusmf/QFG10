using System;
using System.Collections.Generic;
using System.Linq;
using Mirror;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace QFG10.Persistence
{
    public class SaveManager
    {
        private static SaveManager _instance;
        public static SaveManager Instance => _instance ??= new SaveManager();

        // for unit testing only
        public static void ResetInstance() => _instance = new SaveManager();

        private readonly Dictionary<string, ISaveable> _saveables = new();
        private PrefabRegistry _prefabRegistry;
        private ISaveSerializer _serializer;
        private ISaveStorage _storage;

        public void Initialize(PrefabRegistry prefabRegistry, ISaveSerializer serializer, ISaveStorage storage)
        {
            _prefabRegistry = prefabRegistry;
            _serializer = serializer;
            _storage = storage;
        }

        public void Register(ISaveable saveable)
        {
            _saveables[saveable.SaveKey] = saveable;
        }

        public void Unregister(ISaveable saveable)
        {
            _saveables.Remove(saveable.SaveKey);
        }

        public void SaveGame(string key)
        {
            var snapshot = new JArray();

            foreach (var saveable in _saveables.Values)
            {
                var entry = new JObject
                {
                    ["saveKey"] = saveable.SaveKey,
                    ["prefabKey"] = saveable.PrefabKey,
                    ["state"] = saveable.Save()
                };
                snapshot.Add(entry);
            }

            _storage.Write(key, _serializer.Serialize(snapshot));
        }

        public void SpawnSaveables(JArray snapshot)
        {
            var spawned = new HashSet<string>();

            foreach (var entry in snapshot)
            {
                string prefabKey = entry["prefabKey"]?.Value<string>();
                if (prefabKey == null) continue;
                if (spawned.Contains(prefabKey)) continue;

                var prefab = _prefabRegistry.GetPrefab(prefabKey);
                if (prefab == null)
                {
                    Debug.LogWarning($"Prefab not found for key: {prefabKey}");
                    continue;
                }

                var spawnedObj = GameObject.Instantiate(prefab);
                NetworkServer.Spawn(spawnedObj);
                spawned.Add(prefabKey);
            }
        }

        public void RestoreState(JArray snapshot)
        {
            foreach (var entry in snapshot)
            {
                string saveKey = entry["saveKey"].Value<string>();
                var state = entry["state"] as JObject;

                if (_saveables.TryGetValue(saveKey, out var saveable))
                    saveable.Load(state);
                else
                    Debug.LogWarning($"No saveable found for saveKey: {saveKey}");
            }
        }

        public JArray ReadSave(string key)
        {
            if (!_storage.Exists(key))
            {
                Debug.LogWarning($"Save not found for key: {key}");
                return null;
            }

            return _serializer.Deserialize(_storage.Read(key));
        }
    }
}