using System;
using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Relationships
{
    public class RelationshipManager
    {
        private static RelationshipManager _instance;
        public static RelationshipManager Instance => _instance ??= new RelationshipManager();
        public static void ResetInstance() => _instance = new RelationshipManager();

        public event Action<NetworkIdentity, NetworkIdentity, RelationshipType> OnLinked;
        public event Action<NetworkIdentity, NetworkIdentity, RelationshipType> OnUnlinked;

        /// <summary>
        /// Links child to parent with the given relationship type.
        /// Parent and child must both have RelationshipNode components.
        /// Server-side only.
        /// </summary>
        public void Link(NetworkIdentity parent, NetworkIdentity child, RelationshipType type)
        {
            if (parent == null) { Debug.LogError("RelationshipManager.Link: parent is null."); return; }
            if (child == null) { Debug.LogError("RelationshipManager.Link: child is null."); return; }
            if (type == null) { Debug.LogError("RelationshipManager.Link: type is null."); return; }

            var parentNode = parent.FindComponent<RelationshipNode>();
            var childNode = child.FindComponent<RelationshipNode>();

            if (parentNode == null) { Debug.LogError($"RelationshipManager.Link: {parent.name} has no RelationshipNode."); return; }
            if (childNode == null) { Debug.LogError($"RelationshipManager.Link: {child.name} has no RelationshipNode."); return; }

            if (!childNode.IsRoot)
            {
                Debug.LogError($"RelationshipManager.Link: {child.name} already has a parent. Unlink first.");
                return;
            }

            if (WouldCreateCycle(parent, child))
            {
                Debug.LogError($"RelationshipManager.Link: linking {child.name} to {parent.name} would create a cycle.");
                return;
            }

            childNode.SetParent(parent, type);
            parentNode.AddChild(child);

            OnLinked?.Invoke(parent, child, type);
        }

        /// <summary>
        /// Unlinks child from its current parent.
        /// Server-side only.
        /// </summary>
        public void Unlink(NetworkIdentity child)
        {
            if (child == null) { Debug.LogError("RelationshipManager.Unlink: child is null."); return; }

            var childNode = child.FindComponent<RelationshipNode>();
            if (childNode == null) { Debug.LogError($"RelationshipManager.Unlink: {child.name} has no RelationshipNode."); return; }
            if (childNode.IsRoot) { Debug.LogWarning($"RelationshipManager.Unlink: {child.name} has no parent to unlink from."); return; }

            var parent = childNode.Parent;
            var type = childNode.ParentRelationship;

            var parentNode = parent?.FindComponent<RelationshipNode>();
            parentNode?.RemoveChild(child);

            childNode.ClearParent();

            OnUnlinked?.Invoke(parent, child, type);
        }

        private bool WouldCreateCycle(NetworkIdentity parent, NetworkIdentity child)
        {
            var current = parent;
            while (current != null)
            {
                if (current == child) return true;
                var node = current.FindComponent<RelationshipNode>();
                current = node?.Parent;
            }
            return false;
        }
    }
}
