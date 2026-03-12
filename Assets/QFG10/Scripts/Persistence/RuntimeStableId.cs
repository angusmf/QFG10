using System;
using Mirror;

namespace QFG10.Persistence
{
    // For runtime-spawned objects. GUID and prefab key are assigned on the server when spawned.
    public class RuntimeStableId : NetworkBehaviour
    {
        public string StableId { get; private set; }
        public string PrefabKey { get; private set; }

        public void Initialize(string prefabKey)
        {
            StableId = Guid.NewGuid().ToString();
            PrefabKey = prefabKey;
        }
    }
}