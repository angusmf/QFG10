using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Mirror;
using UnityEngine;

namespace QFG10.Persistence
{
    public class SaveManagerBehaviour : NetworkBehaviour
    {
        private const string LastSaveKey = "QFG10 Last Save Key";
        [SerializeField] private PrefabRegistry prefabRegistry;
        [SerializeField] private float autoSaveInterval = 300f;
        [SerializeField] private int maxSnapshots = 20;
        [SerializeField] private string saveDirectory = "Saves";
        [SerializeField] private string saveDataPath;
        [SerializeField] private bool loadOnServerStart = true;

        private float _autoSaveTimer;
        private ISaveStorage _storage;

        public override void OnStartServer()
        {
            if (string.IsNullOrWhiteSpace(saveDataPath) || !Directory.Exists(saveDataPath))
                saveDataPath = Application.persistentDataPath;
            string directory = Path.Combine(saveDataPath, saveDirectory);
            _storage = new FileSaveStorage(directory);

            SaveManager.Instance.Initialize(
                prefabRegistry,
                new JsonSaveSerializer(),
                _storage
            );

            LoadConfig();

            if (loadOnServerStart)
                TriggerLoad(GetLastKey());

        }

        private string GetLastKey()
        {
            return PlayerPrefs.GetString(LastSaveKey);
        }

        private void SaveKey(string key)
        {
            PlayerPrefs.SetString(LastSaveKey, key);
        }

        private void Update()
        {
            if (!isServer) return;

            _autoSaveTimer += Time.deltaTime;
            if (_autoSaveTimer >= autoSaveInterval)
            {
                _autoSaveTimer = 0f;
                TriggerSave();
            }
        }

        public void TriggerSave()
        {
            string timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd_HH-mm-ss");
            string key = $"save_{timestamp}.json";

            SaveManager.Instance.SaveGame(key);
            SaveKey(key);
            RotateSnapshots();
        }

        public void TriggerLoad(string key)
        {
            LoadAsync(key).Forget();
        }

        private async UniTaskVoid LoadAsync(string key)
        {
            var snapshot = SaveManager.Instance.ReadSave(key);
            if (snapshot == null) return;

            // pass 1: spawn all runtime objects
            SaveManager.Instance.SpawnSaveables(snapshot);

            // wait a frame for Awake/Start to run on spawned objects
            await UniTask.NextFrame();

            // pass 2: restore state for all objects
            SaveManager.Instance.RestoreState(snapshot);
        }

        private void RotateSnapshots()
        {
            var keys = _storage.List();
            while (keys.Length > maxSnapshots)
            {
                _storage.Delete(keys[0]);
                keys = _storage.List();
            }
        }

        private void LoadConfig()
        {
            // TODO: load autoSaveInterval and maxSnapshots from config file,
            // falling back to inspector values if not present
        }
    }
}