using Mirror;
using QFG10.Simulation.Relationships;
using UnityEngine;

namespace QFG10.Simulation.Carrying
{
    public class CarrierComponent : NetworkBehaviour
    {
        [SerializeField] private Transform attachPoint;

        public Transform AttachPoint => attachPoint;

        public bool IsCarrying => CarriedItem != null;

        public NetworkIdentity CarriedItem
        {
            get
            {
                var node = this.FindComponent<RelationshipNode>();
                if (node == null) return null;

                foreach (var child in node.Children)
                {
                    if (child != null && child.FindComponent<CarriableComponent>() != null)
                        return child;
                }
                return null;
            }
        }

        private void OnDrawGizmos()
        {
            if (attachPoint == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(attachPoint.position, 0.1f);
            Gizmos.DrawWireCube(attachPoint.position, Vector3.one * 0.2f);
        }
    }
}
