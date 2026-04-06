using Mirror;
using QFG10.Simulation.Relationships;
using UnityEngine;

namespace QFG10.Simulation.Carrying
{
    [RequireComponent(typeof(KinematicBody))]
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(RelationshipNode))]
    [RequireComponent(typeof(GravityComponent))]
    public class CarriableComponent : NetworkBehaviour
    {
        [SerializeField] private Collider2D itemCollider;

        private KinematicBody body;
        private Rigidbody2D rb2D;
        private GravityComponent gravity;
        private RelationshipNode relationshipNode;

        private void Awake()
        {
            body = this.FindComponent<KinematicBody>();
            rb2D = this.FindComponent<Rigidbody2D>();
            gravity = this.FindComponent<GravityComponent>();
            relationshipNode = this.FindComponent<RelationshipNode>();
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
                var carrier = newParent.FindComponent<CarrierComponent>();
                if (carrier != null)
                    ConfigurePickup(carrier);
            }
            else
            {
                var carrier = oldParent?.FindComponent<CarrierComponent>();
                if (carrier != null)
                    ConfigureDrop(oldParent.transform.position);
            }
        }

        private void ConfigurePickup(CarrierComponent carrier)
        {
            var nt = this.FindComponent<NetworkTransformBase>();
            if (nt != null) nt.enabled = false;

            body.transform.SetParent(carrier.AttachPoint);
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.identity;


            body.enabled = false;
            if (gravity != null) gravity.enabled = false;
        }

        private void ConfigureDrop(Vector3 carrierPosition)
        {
            var nt = this.FindComponent<NetworkTransformBase>();
            if (nt != null) nt.enabled = true;

            body.transform.SetParent(null);
            body.transform.position = carrierPosition + new Vector3(0f, -0.5f, 0f);
            rb2D.position = body.transform.position;


            body.enabled = true;
            if (gravity != null) gravity.enabled = true;
        }
    }
}
