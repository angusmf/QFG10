using Newtonsoft.Json.Linq;

namespace QFG10.Persistence
{
    public interface ISaveable
    {
        // Unique key for this component's save data, typically stableId:componentType
        string SaveKey { get; }

        // Prefab key for runtime-spawned objects, null for components that are not standalone spawnables
        string PrefabKey { get; }

        JObject Save();
        void Load(JObject data);
    }
}