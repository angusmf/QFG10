//using System.Collections.Generic;
//using Mirror;
//using UnityEngine;
//using QFG10.Simulation.Characters.Relationships;

//namespace QFG10.Simulation.Characters
//{
//    /// <summary>
//    /// Server-authoritative singleton that owns all control assignment:
//    /// getting a first character, switching characters, mounting, carrying, and all dismount/drop variants.
//    ///
//    /// All public methods are [Server] only. Interactions invoke them via
//    /// [Command(requiresAuthority = false)] on their own components.
//    ///
//    /// State model: one active NetworkIdentity per connection, plus the relationship
//    /// chain already tracked by RelationshipParticipant. PossessionManager only needs
//    /// to know the current top of each connection's chain to do its job.
//    /// </summary>
//    public class PossessionManager : NetworkBehaviour
//    {
//        public static PossessionManager Instance { get; private set; }

//        public Dictionary<NetworkConnectionToClient, NetworkIdentity> ActiveControlled => activeControlled;

//        // Server-only: who each connection is currently controlling
//        private readonly Dictionary<NetworkConnectionToClient, NetworkIdentity> activeControlled = new();

//        public override void OnStartServer()
//        {
//            if (Instance != null && Instance != this)
//            {
//                Debug.LogWarning("Multiple PossessionManagers in scene.");
//                return;
//            }
//            Instance = this;
//        }

//        public override void OnStopServer()
//        {
//            if (Instance == this) Instance = null;
//        }

//        // -------------------------------------------------------------------------
//        // Public API — called from interaction Commands
//        // -------------------------------------------------------------------------

//        /// <summary>
//        /// Assigns control of a server-owned character to a connection that currently
//        /// controls nothing. Typical use: first spawn, player selects their character.
//        /// </summary>
//        [Server]
//        public void GetOrSwitchCharacter(NetworkConnectionToClient conn, NetworkIdentity target)
//        {
//            if (!ValidateTarget(target, conn)) return;
//            if (activeControlled.ContainsKey(conn))
//            {
//                SwitchCharacter(conn, target);
//                return;
//            }

//            AssignControl(conn, target);
//            Debug.Log($"connection: {conn.connectionId} got new character");
//        }

//        /// <summary>
//        /// Transfers control from the connection's current character to a new server-owned character.
//        /// The previous character reverts to server/NPC control.
//        /// </summary>
//        [Server]
//        private void SwitchCharacter(NetworkConnectionToClient conn, NetworkIdentity target)
//        {
//            if (!ValidateTarget(target, conn)) return;

//            ReleaseCurrentControl(conn, revertToNPC: true);
//            AssignControl(conn, target);
//            Debug.Log($"connection: {conn.connectionId} switched characters");
//        }

//        /// <summary>
//        /// Mounts the connection's current character onto a target mount.
//        /// Control passes to the mount; the current character becomes a passenger.
//        /// Requires both characters to have RelationshipParticipant with compatible definitions.
//        /// </summary>
//        [Server]
//        public void Mount(NetworkConnectionToClient conn, NetworkIdentity mountTarget)
//        {
//            if (!activeControlled.TryGetValue(conn, out NetworkIdentity riderIdentity))
//            {
//                Debug.LogWarning("Mount: connection has no active character.");
//                return;
//            }

//            var mountParticipant = mountTarget.GetComponent<RelationshipParticipant>();
//            var riderParticipant = riderIdentity.GetComponent<RelationshipParticipant>();

//            if (mountParticipant == null || riderParticipant == null)
//            {
//                Debug.LogWarning("Mount: one or both objects lack a RelationshipParticipant.");
//                return;
//            }

//            if (!mountParticipant.CanAcceptPassenger(riderParticipant, RelationshipType.Mounter))
//            {
//                Debug.LogWarning("Mount: eligibility check failed.");
//                return;
//            }

//            // Remove player input from the rider — it becomes a passenger
//            SetControllerInput(riderIdentity, playerControlled: false);

//            // Revoke authority on the rider — server owns passengers, NT is disabled
//            riderIdentity.RemoveClientAuthority();
//            SetNetworkTransformEnabled(riderIdentity, false);

//            // Parent rider to mount in the hierarchy so the mount's NT carries it
//            riderIdentity.transform.SetParent(mountTarget.transform);
//            riderIdentity.transform.localPosition = GetRidingOffset(mountTarget);

//            // Update relationship state
//            mountParticipant.AddPassenger(riderParticipant);

//            // Give the connection authority over the mount
//            AssignControl(conn, mountTarget);
//        }

//        /// <summary>
//        /// Dismounts one level: control returns to the passenger directly below the current mount.
//        /// The mount reverts to server/NPC control.
//        /// </summary>
//        [Server]
//        public void DismountOneLevel(NetworkConnectionToClient conn)
//        {
//            if (!activeControlled.TryGetValue(conn, out NetworkIdentity currentIdentity))
//            {
//                Debug.LogWarning("Dismount: connection has no active character.");
//                return;
//            }

//            var currentParticipant = currentIdentity.GetComponent<RelationshipParticipant>();
//            if (currentParticipant == null || currentParticipant.Passengers.Count == 0)
//            {
//                Debug.LogWarning("Dismount: current character has no passengers.");
//                return;
//            }

//            // The most recent passenger is the one that mounted last — they get control back
//            var passengerParticipant = currentParticipant.Passengers[currentParticipant.Passengers.Count - 1];
//            NetworkIdentity passengerIdentity = passengerParticipant.GetComponent<NetworkIdentity>();

//            // Detach passenger from hierarchy
//            passengerIdentity.transform.SetParent(null);

//            // Restore passenger's NT and re-enable simulation
//            SetNetworkTransformEnabled(passengerIdentity, true);

//            // Update relationship state
//            currentParticipant.RemovePassenger(passengerParticipant);

//            // Revert mount to NPC control
//            ReleaseCurrentControl(conn, revertToNPC: true);

//            // Give the connection authority over the passenger (now the new active character)
//            AssignControl(conn, passengerIdentity);
//        }

//        /// <summary>
//        /// Dismounts all the way back to the bottom of the chain.
//        /// </summary>
//        [Server]
//        public void DismountAll(NetworkConnectionToClient conn)
//        {
//            if (!activeControlled.TryGetValue(conn, out NetworkIdentity currentIdentity)) return;

//            var currentParticipant = currentIdentity.GetComponent<RelationshipParticipant>();
//            if (currentParticipant == null) return;

//            // Walk down the passenger chain to find the original character
//            RelationshipParticipant bottom = currentParticipant;
//            while (bottom.Passengers.Count > 0)
//                bottom = bottom.Passengers[bottom.Passengers.Count - 1];

//            if (bottom == currentParticipant) return; // Already at the bottom

//            // Unwind the entire chain
//            UnwindChain(currentParticipant);

//            // Revert the top mount to NPC
//            ReleaseCurrentControl(conn, revertToNPC: true);

//            // Give the connection back to the original character
//            AssignControl(conn, bottom.GetComponent<NetworkIdentity>());
//        }

//        /// <summary>
//        /// Has the connection's current character pick up a carryable object.
//        /// Requires the target to have a RelationshipParticipant supporting Carryable.
//        /// </summary>
//        [Server]
//        public void PickUp(NetworkConnectionToClient conn, NetworkIdentity target)
//        {
//            if (!activeControlled.TryGetValue(conn, out NetworkIdentity carrierIdentity))
//            {
//                Debug.LogWarning("PickUp: connection has no active character.");
//                return;
//            }

//            var carrierParticipant = carrierIdentity.GetComponent<RelationshipParticipant>();
//            var carryableParticipant = target.GetComponent<RelationshipParticipant>();

//            if (carrierParticipant == null || carryableParticipant == null)
//            {
//                Debug.LogWarning("PickUp: one or both objects lack a RelationshipParticipant.");
//                return;
//            }

//            if (!carrierParticipant.CanAcceptPassenger(carryableParticipant, RelationshipType.Carrier))
//            {
//                Debug.LogWarning("PickUp: eligibility check failed.");
//                return;
//            }

//            // Carryable objects have no controller input to worry about — just parent and disable NT
//            SetNetworkTransformEnabled(target, false);
//            target.transform.SetParent(carrierIdentity.transform);
//            target.transform.localPosition = GetCarryOffset(carrierIdentity);

//            carrierParticipant.AddPassenger(carryableParticipant);
//        }

//        /// <summary>
//        /// Drops the most recently picked up carryable object.
//        /// </summary>
//        [Server]
//        public void Drop(NetworkConnectionToClient conn)
//        {
//            if (!activeControlled.TryGetValue(conn, out NetworkIdentity carrierIdentity)) return;

//            var carrierParticipant = carrierIdentity.GetComponent<RelationshipParticipant>();
//            if (carrierParticipant == null || carrierParticipant.Passengers.Count == 0) return;

//            // Drop the last picked-up passenger that is a carryable (not a character)
//            for (int i = carrierParticipant.Passengers.Count - 1; i >= 0; i--)
//            {
//                var passenger = carrierParticipant.Passengers[i];
//                // Carryables have no QFGCharacterController
//                if (passenger.GetComponent<QFGCharacterController>() != null) continue;

//                NetworkIdentity objectIdentity = passenger.GetComponent<NetworkIdentity>();
//                objectIdentity.transform.SetParent(null);
//                SetNetworkTransformEnabled(objectIdentity, true);
//                carrierParticipant.RemovePassenger(passenger);
//                return;
//            }

//            Debug.LogWarning("Drop: no carryable object found in passenger list.");
//        }

//        // -------------------------------------------------------------------------
//        // Internal helpers
//        // -------------------------------------------------------------------------

//        [Server]
//        private void AssignControl(NetworkConnectionToClient conn, NetworkIdentity target)
//        {
//            target.AssignClientAuthority(conn);
//            activeControlled[conn] = target;
//            SetControllerInput(target, playerControlled: true);
//        }

//        [Server]
//        private void ReleaseCurrentControl(NetworkConnectionToClient conn, bool revertToNPC)
//        {
//            if (!activeControlled.TryGetValue(conn, out NetworkIdentity current)) return;

//            current.RemoveClientAuthority();
//            activeControlled.Remove(conn);

//            if (revertToNPC)
//                SetControllerInput(current, playerControlled: false);
//        }

//        /// <summary>
//        /// Recursively detaches and resets all passengers below a given participant.
//        /// </summary>
//        [Server]
//        private void UnwindChain(RelationshipParticipant participant)
//        {
//            // Work on a copy since RemovePassenger mutates the list
//            var snapshot = new List<RelationshipParticipant>(participant.Passengers);
//            foreach (var passenger in snapshot)
//            {
//                UnwindChain(passenger); // depth first

//                NetworkIdentity passengerIdentity = passenger.GetComponent<NetworkIdentity>();
//                passengerIdentity.transform.SetParent(null);
//                SetNetworkTransformEnabled(passengerIdentity, true);
//                SetControllerInput(passengerIdentity, playerControlled: false);
//                participant.RemovePassenger(passenger);
//            }
//        }

//        [Server]
//        private static void SetNetworkTransformEnabled(NetworkIdentity identity, bool enabled)
//        {
//            var nt = identity.GetComponent<NetworkTransformBase>();
//            if (nt != null) nt.enabled = enabled;
//        }

//        [Server]
//        private bool ValidateTarget(NetworkIdentity target, NetworkConnectionToClient conn)
//        {
//            if (target == null)
//            {
//                Debug.LogWarning("PossessionManager: target is null.");
//                return false;
//            }
//            if (target.connectionToClient != null)
//            {
//                Debug.LogWarning($"PossessionManager: target is already owned by a client.");
//                return false;
//            }
//            return true;
//        }

//        // Placeholder offsets — replace with data from RelationshipDefinition or
//        // a mount point Transform on the character prefab
//        private static Vector3 GetRidingOffset(NetworkIdentity mount)
//            => new Vector3(0f, 1f, 0f);

//        private static Vector3 GetCarryOffset(NetworkIdentity carrier)
//            => new Vector3(0.5f, 0.5f, 0f);
//    }
//}
