using System;
using Mirror;
using QFG10.Network;
using QFG10.Simulation.Characters.Abilities;
using QFG10.Simulation.Relationships;
using UnityEngine;

namespace QFG10.Simulation.Carrying
{
    public class CarryNetworkHandler : NetworkBehaviour
    {
        [SerializeField] private PickupRuleSet pickupRuleSet;
        [SerializeField] private TransferRuleSet transferRuleSet;
        [SerializeField] private RelationshipType carriedRelationshipType;

        [Tooltip("How far behind the carrier an item can be and still be picked up. 0 = must be directly in front, 0.5 = slight behind tolerance.")]
        [SerializeField] private float pickupBehindTolerance = 0.5f;

        public static event Action<NetworkIdentity, NetworkIdentity> OnTransferFailed;

        [Command(requiresAuthority = false)]
        public void CmdPickup(NetworkIdentity item, NetworkConnectionToClient sender = null)
        {
            if (sender == null) return;

            var networkPlayer = sender.identity.FindComponent<QFGNetworkPlayer>();
            if (networkPlayer == null) return;

            var carrier = networkPlayer.controlledCharacter;
            if (carrier == null) return;

            var carrierComponent = carrier.FindComponent<CarrierComponent>();
            if (carrierComponent == null || carrierComponent.IsCarrying) return;

            var carriable = item.FindComponent<CarriableComponent>();
            if (carriable == null) return;

            var itemNode = item.FindComponent<RelationshipNode>();
            if (itemNode != null && !itemNode.IsRoot) return;

            var proximity = item.FindComponent<ProximityComponent>();
            if (proximity == null || !proximity.IsInRange(carrier.transform.position)) return;

            // Facing check — item must be in front of carrier within tolerance
            var flip = carrier.FindComponent<AbilityFlipNetwork>();
            if (flip != null)
            {
                float dx = item.transform.position.x - carrier.transform.position.x;
                float signedDistance = flip.Flipped ? -dx : dx;
                if (signedDistance < -pickupBehindTolerance) return;
            }

            var carrierTags = carrier.FindComponent<QFGTags>();
            var itemTags = item.FindComponent<QFGTags>();
            if (!pickupRuleSet.CanPickUp(carrierTags, itemTags)) return;

            RelationshipManager.Instance.Link(carrier, item, carriedRelationshipType);
            AuthorityManager.Instance.AssignSubtreeAuthority(carrier, sender);
        }

        [Command(requiresAuthority = false)]
        public void CmdDrop(NetworkIdentity item, NetworkConnectionToClient sender = null)
        {
            if (sender == null) return;

            var networkPlayer = sender.identity.FindComponent<QFGNetworkPlayer>();
            if (networkPlayer == null) return;

            var carrier = networkPlayer.controlledCharacter;
            if (carrier == null) return;

            var carrierComponent = carrier.FindComponent<CarrierComponent>();
            if (carrierComponent == null || carrierComponent.CarriedItem != item) return;

            RelationshipManager.Instance.Unlink(item);
            AuthorityManager.Instance.ReleaseAuthority(item);
        }

        [Command(requiresAuthority = false)]
        public void CmdAttemptTransfer(NetworkIdentity item, NetworkIdentity recipient, NetworkConnectionToClient sender = null)
        {
            if (sender == null) return;

            var networkPlayer = sender.identity.FindComponent<QFGNetworkPlayer>();
            if (networkPlayer == null) return;

            var carrier = networkPlayer.controlledCharacter;
            if (carrier == null) return;

            var carrierComponent = carrier.FindComponent<CarrierComponent>();
            if (carrierComponent == null || carrierComponent.CarriedItem != item)
            {
                OnTransferFailed?.Invoke(carrier, recipient);
                return;
            }

            var recipientCarrier = recipient.FindComponent<CarrierComponent>();
            if (recipientCarrier == null || recipientCarrier.IsCarrying)
            {
                OnTransferFailed?.Invoke(carrier, recipient);
                return;
            }

            var proximity = recipient.FindComponent<ProximityComponent>();
            if (proximity == null || !proximity.IsInRange(carrier.transform.position))
            {
                OnTransferFailed?.Invoke(carrier, recipient);
                return;
            }

            var carrierTag = carrier.FindComponent<QFGTags>();
            var recipientTag = recipient.FindComponent<QFGTags>();
            var itemTag = item.FindComponent<QFGTags>();

            if (!transferRuleSet.CanTransfer(carrierTag, recipientTag, itemTag))
            {
                OnTransferFailed?.Invoke(carrier, recipient);
                return;
            }

            RelationshipManager.Instance.Unlink(item);
            RelationshipManager.Instance.Link(recipient, item, carriedRelationshipType);
            AuthorityManager.Instance.ReleaseAuthority(item);
        }
    }
}