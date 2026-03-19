using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace QFG10.Simulation
{
    [RequireComponent(typeof(KinematicBody))]
    [RequireComponent(typeof(QFGTag))]
    public class PushableComponent : MonoBehaviour
    {
        private static readonly Dictionary<Collider2D, PushableComponent> ColliderRegistry = new();
        private static readonly Dictionary<NetworkIdentity, PushableComponent> IdentityRegistry = new();

        public QFGTag Tag { get; private set; }
        public NetworkIdentity Identity { get; private set; }
        public KinematicBody Body { get; private set; }
        public Collider2D Collider { get; private set; }

        private void Awake()
        {
            Tag = GetComponent<QFGTag>();
            Identity = GetComponent<NetworkIdentity>();
            Body = GetComponent<KinematicBody>();
            Collider = GetComponent<Collider2D>();

            if (Collider != null)
                ColliderRegistry[Collider] = this;
            if (Identity != null)
                IdentityRegistry[Identity] = this;
        }

        private void OnDestroy()
        {
            if (Collider != null)
                ColliderRegistry.Remove(Collider);
            if (Identity != null)
                IdentityRegistry.Remove(Identity);
        }

        public static PushableComponent GetByCollider(Collider2D col)
        {
            ColliderRegistry.TryGetValue(col, out var pushable);
            return pushable;
        }

        public static PushableComponent GetByIdentity(NetworkIdentity identity)
        {
            IdentityRegistry.TryGetValue(identity, out var pushable);
            return pushable;
        }
    }
}