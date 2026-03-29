using Mirror;
using QFG10.Simulation.Characters.Abilities;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public class RiderComponent : NetworkBehaviour
    {
        [SerializeField] private Collider2D unmountedCollider;
        [SerializeField] private Collider2D mountedCollider;

        [SyncVar(hook = nameof(OnCurrentMountChanged))]
        private NetworkIdentity currentMount;

        public const string RiderLayer = "Rider";

        public bool IsRiding => currentMount != null;
        public NetworkIdentity CurrentMount => currentMount;

        private KinematicBody body;
        private Rigidbody2D rb2D;
        private GravityComponent gravity;

        private void Awake()
        {
            body = this.FindComponent<KinematicBody>();
            rb2D = this.FindComponent<Rigidbody2D>();
            gravity = this.FindComponent<GravityComponent>();
            gameObject.layer = LayerMask.NameToLayer(RiderLayer);
        }

        // Fires on all clients (non-owning) when currentMount SyncVar changes
        private void OnCurrentMountChanged(NetworkIdentity oldValue, NetworkIdentity newValue)
        {
            if (newValue != null)
            {
                var mountComponent = newValue.FindComponent<MountComponent>();
                if (mountComponent != null)
                    ConfigureMount(newValue);
            }
            else
            {
                var mountComponent = oldValue.FindComponent<MountComponent>();
                if (mountComponent != null)
                    ConfigureDismount(CalculateDismountPosition(mountComponent));
            }
        }

        private Vector3 CalculateDismountPosition(MountComponent mountComponent)
        {
            var flipped = mountComponent.FindComponent<NetworkIdentity>().FindComponent<AbilityFlip>().Flipped;
            float behindOffset = flipped ? 2f : -2f;
            Vector3 dismountPosition = mountComponent.transform.position + new Vector3(behindOffset, 1f, 0f);
            return dismountPosition;
        }


        public void OnMounted(NetworkIdentity mount, Transform seatTransform, NetworkConnectionToClient conn)
        {
            currentMount = mount;
            ConfigureMount(mount);
        }

        private void ConfigureMount(NetworkIdentity mount)
        {

            body.transform.localPosition = mount.FindComponent<MountComponent>().SeatTransform.position;
            body.transform.SetParent(mount.transform);

            if (unmountedCollider != null) unmountedCollider.enabled = false;
            if (mountedCollider != null) mountedCollider.enabled = true;

            body.enabled = false;
            if (gravity != null) gravity.enabled = false;
        }

        public void OnDismounted(Transform mountTransform, bool mountFacingLeft, NetworkConnectionToClient conn)
        {
            float behindOffset = mountFacingLeft ? 2f : -2f;
            Vector3 dismountPosition = mountTransform.position + new Vector3(behindOffset, 1f, 0f);

            ConfigureDismount(dismountPosition);
            currentMount = null;
        }
        private void ConfigureDismount(Vector3 dismountPosition)
        {
            var nt = this.FindComponent<NetworkTransformBase>();
            if (nt != null) nt.enabled = true;

            body.transform.SetParent(null);
            body.transform.position = dismountPosition;
            rb2D.position = dismountPosition;

            if (unmountedCollider != null) unmountedCollider.enabled = true;
            if (mountedCollider != null) mountedCollider.enabled = false;

            body.enabled = true;
            if (gravity != null) gravity.enabled = true;
        }
    }
}