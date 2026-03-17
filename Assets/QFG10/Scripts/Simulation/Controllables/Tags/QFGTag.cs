using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation
{
    public class QFGTag : MonoBehaviour
    {
        [SerializeField] private List<QFGTagDefinition> tags = new();

        public void AddTag(QFGTagDefinition tag)
        {
            if (!tags.Contains(tag))
                tags.Add(tag);
        }

        public void RemoveTag(QFGTagDefinition tag)
        {
            tags.Remove(tag);
        }

        public bool HasTag(QFGTagDefinition tag) => tags.Contains(tag);

        public bool HasAnyTag(IEnumerable<QFGTagDefinition> tagsToCheck)
        {
            foreach (var tag in tagsToCheck)
                if (tags.Contains(tag)) return true;
            return false;
        }
    }
}