using UnityEngine;

namespace QFG10.Simulation.Relationships
{
    [CreateAssetMenu(fileName = "RelationshipType", menuName = "QFG10/Relationship Type")]
    public class RelationshipType : ScriptableObject
    {
        [SerializeField] private string label;
        public string Label => label;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (string.IsNullOrEmpty(label))
            {
                Debug.LogError($"RelationshipType on {name} has an empty label.", this);
                return;
            }

            var guids = UnityEditor.AssetDatabase.FindAssets("t:RelationshipType");
            foreach (var guid in guids)
            {
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                var other = UnityEditor.AssetDatabase.LoadAssetAtPath<RelationshipType>(path);
                if (other == null || other == this) continue;
                if (other.label == label)
                    Debug.LogError($"Duplicate RelationshipType label '{label}' on {name} and {other.name}. Labels must be unique.", this);
            }
        }
#endif
    }
}
