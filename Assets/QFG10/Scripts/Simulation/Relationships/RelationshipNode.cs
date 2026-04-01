using System;
using System.Collections.Generic;
using System.Linq;
using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Relationships
{
    public class RelationshipNode : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnParentChanged))]
        private NetworkIdentity _parent;

        [SyncVar]
        private string _parentRelationshipLabel;

        private readonly SyncList<NetworkIdentity> _children = new();

        public NetworkIdentity Parent => _parent;
        public string ParentRelationshipLabel => _parentRelationshipLabel;
        public IReadOnlyList<NetworkIdentity> Children => _children;

        public bool IsRoot => _parent == null;

        public NetworkIdentity Root
        {
            get
            {
                var current = netIdentity;
                while (true)
                {
                    var node = current.GetComponent<RelationshipNode>();
                    if (node == null || node._parent == null) return current;
                    current = node._parent;
                }
            }
        }

        public RelationshipType ParentRelationship =>
            RelationshipTypeRegistry.Instance.Get(_parentRelationshipLabel);

        // Fires on all clients when parent changes
        public event Action<NetworkIdentity, NetworkIdentity, RelationshipType> OnParentChangedEvent;

        private void OnParentChanged(NetworkIdentity oldValue, NetworkIdentity newValue)
        {
            var type = RelationshipTypeRegistry.Instance.Get(_parentRelationshipLabel);
            OnParentChangedEvent?.Invoke(oldValue, newValue, type);
        }

        public IEnumerable<NetworkIdentity> GetChildrenByRelationship(RelationshipType type)
        {
            return _children.Where(child =>
            {
                var node = child?.GetComponent<RelationshipNode>();
                return node != null && node._parentRelationshipLabel == type.Label;
            });
        }

        public void SetParent(NetworkIdentity parent, RelationshipType type)
        {
            var old = _parent;
            _parent = parent;
            _parentRelationshipLabel = type != null ? type.Label : string.Empty;
            if (isServer)
                OnParentChangedEvent?.Invoke(old, parent, type);
        }

        public void ClearParent()
        {
            var old = _parent;
            var oldType = ParentRelationship;
            _parent = null;
            _parentRelationshipLabel = string.Empty;
            if (isServer)
                OnParentChangedEvent?.Invoke(old, null, oldType);
        }

        public void AddChild(NetworkIdentity child)
        {
            if (!_children.Contains(child))
                _children.Add(child);
        }

        public void RemoveChild(NetworkIdentity child)
        {
            _children.Remove(child);
        }
    }
}