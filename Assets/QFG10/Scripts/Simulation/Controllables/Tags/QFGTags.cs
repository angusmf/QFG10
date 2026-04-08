using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation
{
    public class QFGTags : MonoBehaviour
    {
        [SerializeField] private List<QFGTagDefinition> tags = new();
        private KinematicBody body;

        private void Awake()
        {
            body = GetComponentInParent<KinematicBody>();
        }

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

        public bool AnyHasAnyTag(IEnumerable<QFGTagDefinition> tagsToCheck)
        {
            var foundTags = body.GetComponentsInChildren<QFGTags>();

            foreach (var foundTag in foundTags)
            {
                if (foundTag.HasAnyTag(tagsToCheck))
                    return true;
            }
            return false;
        }

        public bool HasAnyTag(IEnumerable<QFGTagDefinition> tagsToCheck)
        {
            foreach (var tag in tagsToCheck)
                if (tags.Contains(tag)) return true;
            return false;
        }
    }
}