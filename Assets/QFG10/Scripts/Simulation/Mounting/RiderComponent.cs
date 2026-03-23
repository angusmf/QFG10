using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public class RiderComponent : NetworkBehaviour
    {
        [SerializeField] private Collider2D unmountedCollider;
        [SerializeField] private Collider2D mountedCollider;

        [SyncVar(hook = nameof(OnCurrentMountChanged))]
        private NetworkIdentity currentMount;

        public NetworkIdentity CurrentMount => currentMount;
        public bool IsRiding => currentMount != null;

        private KinematicBody body;

        private void Awake()
        {
            body = this.FindComponent<KinematicBody>();
        }

        private void OnCurrentMountChanged(NetworkIdentity oldValue, NetworkIdentity newValue)
        {
            var nt = this.FindComponent<NetworkTransformBase>();
            if (nt != null)
                nt.enabled = newValue == null;
        }

        public void OnMounted(NetworkIdentity mount, Transform seatTransform, NetworkConnectionToClient conn)
        {
            currentMount = mount;

            body.transform.SetParent(mount.transform);
            body.transform.localPosition = mount.transform.InverseTransformPoint(seatTransform.position);

            if (unmountedCollider != null) unmountedCollider.enabled = false;
            if (mountedCollider != null) mountedCollider.enabled = true;

            body.enabled = false;

            TargetOnMounted(conn, mount, body.transform.localPosition);
        }

        [TargetRpc]
        private void TargetOnMounted(NetworkConnectionToClient conn, NetworkIdentity mount, Vector3 localPosition)
        {
            body.transform.SetParent(mount.transform);
            body.transform.localPosition = localPosition;

            if (unmountedCollider != null) unmountedCollider.enabled = false;
            if (mountedCollider != null) mountedCollider.enabled = true;

            body.enabled = false;
        }

        public void OnDismounted(Transform mountTransform, bool mountFacingLeft, NetworkConnectionToClient conn)
        {
            body.transform.SetParent(null);

            float behindOffset = mountFacingLeft ? 1f : -1f;
            body.transform.position = mountTransform.position + new Vector3(behindOffset, 0f, 0f);

            currentMount = null;

            body.enabled = true;

            if (unmountedCollider != null) unmountedCollider.enabled = true;
            if (mountedCollider != null) mountedCollider.enabled = false;

            TargetOnDismounted(conn, mountTransform.position, mountFacingLeft);
        }

        [TargetRpc]
        private void TargetOnDismounted(NetworkConnectionToClient conn, Vector3 mountPosition, bool mountFacingLeft)
        {
            body.transform.SetParent(null);

            float behindOffset = mountFacingLeft ? 1f : -1f;
            body.transform.position = mountPosition + new Vector3(behindOffset, 0f, 0f);

            body.enabled = true;

            if (unmountedCollider != null) unmountedCollider.enabled = true;
            if (mountedCollider != null) mountedCollider.enabled = false;
        }
    }
}