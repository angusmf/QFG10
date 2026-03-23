using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public class MountComponent : NetworkBehaviour
    {
        [SerializeField] private Transform seatTransform;

        [SyncVar] public NetworkIdentity rider;

        public bool IsRidden => rider != null;
        public Transform SeatTransform => seatTransform;

        public void Mount(NetworkIdentity newRider, NetworkConnectionToClient conn)
        {
            rider = newRider;
            var riderComponent = newRider.FindComponent<RiderComponent>();
            if (riderComponent != null)
                riderComponent.OnMounted(netIdentity, seatTransform, conn);
        }

        public void Dismount(NetworkConnectionToClient conn)
        {
            if (rider == null) return;

            var riderComponent = rider.FindComponent<RiderComponent>();
            if (riderComponent != null)
            {
                var kb = this.FindComponent<KinematicBody>();
                bool facingLeft = kb != null && kb.velocity.x < 0;
                riderComponent.OnDismounted(transform, facingLeft, conn);
            }

            rider = null;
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