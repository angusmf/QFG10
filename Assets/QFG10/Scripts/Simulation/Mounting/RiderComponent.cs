using Mirror;
using QFG10.Simulation.Characters.Abilities;
using QFG10.Simulation.Relationships;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public class RiderComponent : NetworkBehaviour
    {
        [SerializeField] private Collider2D unmountedCollider;
        [SerializeField] private Collider2D mountedCollider;

        public const string RiderLayer = "Rider";

        public bool IsRiding { get; private set; }
        public NetworkIdentity CurrentMount { get; private set; }

        private KinematicBody body;
        private Rigidbody2D rb2D;
        private GravityComponent gravity;
        private RelationshipNode relationshipNode;

        private void Awake()
        {
            body = this.FindComponent<KinematicBody>();
            rb2D = this.FindComponent<Rigidbody2D>();
            gravity = this.FindComponent<GravityComponent>();
            relationshipNode = body.FindComponent<RelationshipNode>();
            gameObject.layer = LayerMask.NameToLayer(RiderLayer);
        }

        private void OnEnable()
        {
            if (relationshipNode != null)
                relationshipNode.OnParentChangedEvent += HandleParentChanged;
        }

        private void OnDisable()
        {
            if (relationshipNode != null)
                relationshipNode.OnParentChangedEvent -= HandleParentChanged;
        }

        private void HandleParentChanged(NetworkIdentity oldParent, NetworkIdentity newParent, RelationshipType type)
        {
            if (newParent != null)
            {
                var mountComponent = newParent.FindComponent<MountComponent>();
                if (mountComponent != null)
                {
                    CurrentMount = newParent;
                    IsRiding = true;
                    ConfigureMount(newParent);
                }
            }
            else
            {
                var mountComponent = oldParent?.FindComponent<MountComponent>();
                if (mountComponent != null)
                {
                    ConfigureDismount(CalculateDismountPosition(mountComponent));
                    CurrentMount = null;
                    IsRiding = false;
                }
            }
        }

        private Vector3 CalculateDismountPosition(MountComponent mountComponent)
        {
            // Use the rider's own flip state, not the mount's
            var flipped = this.FindComponent<AbilityFlip>()?.Flipped ?? false;
            float behindOffset = flipped ? 2f : -2f;
            return mountComponent.transform.position + new Vector3(behindOffset, 1f, 0f);
        }

        private void ConfigureMount(NetworkIdentity mount)
        {
            var nt = this.FindComponent<NetworkTransformBase>();
            if (nt != null) nt.enabled = false;

            body.transform.SetParent(mount.transform);
            body.transform.localPosition = mount.FindComponent<MountComponent>().SeatTransform.localPosition;

            if (unmountedCollider != null) unmountedCollider.enabled = false;
            if (mountedCollider != null) mountedCollider.enabled = true;

            body.enabled = false;
            if (gravity != null) gravity.enabled = false;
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
