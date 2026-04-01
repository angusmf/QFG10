using System.Collections.Generic;
using QFG10.Simulation.Relationships;
using UnityEngine;

namespace QFG10.Simulation.Relationships
{
    public class RelationshipTypeRegistry
    {
        private static RelationshipTypeRegistry _instance;
        public static RelationshipTypeRegistry Instance => _instance ??= new RelationshipTypeRegistry();
        public static void ResetInstance() => _instance = new RelationshipTypeRegistry();

        private readonly Dictionary<string, RelationshipType> _types = new();

        public void Register(RelationshipType type)
        {
            if (string.IsNullOrEmpty(type.Label))
            {
                Debug.LogError($"RelationshipType '{type.name}' has an empty label and cannot be registered.");
                return;
            }

            if (_types.ContainsKey(type.Label))
            {
                Debug.LogError($"Duplicate RelationshipType label '{type.Label}'. Already registered.");
                return;
            }

            _types[type.Label] = type;
        }

        public void Unregister(RelationshipType type)
        {
            if (type != null)
                _types.Remove(type.Label);
        }

        public RelationshipType Get(string label)
        {
            if (string.IsNullOrEmpty(label)) return null;
            _types.TryGetValue(label, out var type);
            return type;
        }
    }
}
