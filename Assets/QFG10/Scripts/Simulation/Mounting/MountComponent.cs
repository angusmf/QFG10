using Mirror;
using UnityEngine;
using QFG10.Simulation.Relationships;

namespace QFG10.Simulation.Characters
{
    public class MountComponent : NetworkBehaviour
    {
        [SerializeField] private Transform seatTransform;

        public bool IsRidden => GetRider() != null;
        public Transform SeatTransform => seatTransform;

        public NetworkIdentity rider => GetRider();

        private NetworkIdentity GetRider()
        {
            var node = this.FindComponent<RelationshipNode>();
            if (node == null) return null;

            foreach (var child in node.Children)
            {
                if (child != null && child.FindComponent<RiderComponent>() != null)
                    return child;
            }
            return null;
        }

        private void OnDrawGizmos()
        {
            if (seatTransform == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(seatTransform.position, 0.15f);
            Gizmos.DrawWireCube(seatTransform.position, Vector3.one * 0.3f);
        }
    }
}