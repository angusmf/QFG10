using UnityEngine;

namespace QFG10.Persistence
{
    [CreateAssetMenu(fileName = "PrefabRegistry", menuName = "QFG10/Prefab Registry")]
    public class PrefabRegistry : ScriptableObject
    {
        [System.Serializable]
        public struct Entry
        {
            public string key;
            public GameObject prefab;
        }

        public Entry[] entries;

        public GameObject GetPrefab(string key)
        {
            foreach (var entry in entries)
                if (entry.key == key)
                    return entry.prefab;

            Debug.LogWarning($"PrefabRegistry: no prefab found for key: {key}");
            return null;
        }
    }
}