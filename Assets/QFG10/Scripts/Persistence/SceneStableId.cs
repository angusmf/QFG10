using System;
using UnityEngine;

namespace QFG10.Persistence
{
    // For scene objects. GUID is auto-generated at design time and never changes.
    public class SceneStableId : MonoBehaviour
    {
        [SerializeField] private string stableId;

        public string StableId => stableId;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(stableId))
                stableId = Guid.NewGuid().ToString();
        }
    }
}