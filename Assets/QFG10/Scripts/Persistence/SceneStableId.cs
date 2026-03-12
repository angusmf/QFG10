using System;
using UnityEngine;

namespace QFG10.Persistence
{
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