using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation
{
    public class QFGTag : MonoBehaviour
    {
        [SerializeField] private List<string> tags = new();

        public void AddTag(string tag)
        {
            if (!tags.Contains(tag))
                tags.Add(tag);
        }

        public void RemoveTag(string tag)
        {
            tags.Remove(tag);
        }

        public bool HasTag(string tag) => tags.Contains(tag);

        public bool HasAnyTag(IEnumerable<string> tagsToCheck)
        {
            foreach (var tag in tagsToCheck)
                if (tags.Contains(tag)) return true;
            return false;
        }
    }
}