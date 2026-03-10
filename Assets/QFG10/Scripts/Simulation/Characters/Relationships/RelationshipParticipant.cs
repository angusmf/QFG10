using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation.Characters.Relationships
{
    /// <summary>
    /// Attach to any character that can participate in relationships (mounting, following, etc.)
    /// Holds the character's RelationshipDefinition (type-level rules) and all runtime state.
    ///
    /// All relationship state changes should go through CharacterManager on the server,
    /// which calls the Set* methods here. This component is intentionally dumb — it stores
    /// state and answers eligibility queries but does not initiate anything.
    /// </summary>
    public class RelationshipParticipant : MonoBehaviour
    {
        [Tooltip("The ScriptableObject defining this character's relationship rules.")]
        public RelationshipDefinition definition;

        [Header("Per-Instance Overrides")]
        [Tooltip("Optional: specific characters this instance can accept as passengers, " +
                 "regardless of their definition type. Extends (does not replace) the " +
                 "definition's allowedPassengerDefinitions. Leave empty to use type rules only.")]
        public List<RelationshipParticipant> allowedPartners = new();

        [Tooltip("Runtime toggle. Uncheck to temporarily disable all relationships " +
                 "for this character (e.g. during a cutscene or while KO'd).")]
        public bool relationshipsEnabled = true;

        // --- Runtime state (server-authoritative, set by CharacterManager) ---

        /// <summary>The character currently carrying this one, if any.</summary>
        public RelationshipParticipant CurrentHost { get; private set; }

        /// <summary>
        /// Ordered list of passengers currently on this character.
        /// Ordered by mount time so the chain can be traversed or unwound.
        /// </summary>
        public IReadOnlyList<RelationshipParticipant> Passengers => passengers;
        private List<RelationshipParticipant> passengers = new();

        // --- Eligibility queries ---

        /// <summary>
        /// Full eligibility check: can <paramref name="candidate"/> board this character
        /// as a passenger right now, given all rules and current runtime state?
        /// </summary>
        public bool CanAcceptPassenger(RelationshipParticipant candidate, RelationshipType relationshipType)
        {
            if (!relationshipsEnabled || candidate == null || candidate == this) return false;

            // This character must support the host role
            RelationshipType hostRole = HostRoleFor(relationshipType);
            if (!definition.SupportsRole(hostRole)) return false;

            // Candidate must support the passenger role
            if (!candidate.definition.SupportsRole(relationshipType)) return false;

            // Simultaneous give-and-receive check
            if (CurrentHost != null && !definition.canSimultaneouslyGiveAndReceive) return false;

            // Passenger capacity
            int max = definition.maxPassengers;
            if (max > 0 && passengers.Count >= max) return false;

            // Range check
            float range = definition.interactionRange;
            if (range > 0f && Vector2.Distance(transform.position, candidate.transform.position) > range) return false;

            // Type-level partner check (definition), then per-instance override
            bool typeAllowed = definition.AllowsPassenger(candidate.definition);
            bool instanceAllowed = allowedPartners.Count > 0 && allowedPartners.Contains(candidate);
            if (!typeAllowed && !instanceAllowed) return false;

            return true;
        }

        /// <summary>Returns true if this character currently has no host (is the top of its chain).</summary>
        public bool IsFreeAgent => CurrentHost == null;

        /// <summary>Walks up the host chain and returns the topmost character.</summary>
        public RelationshipParticipant GetChainTop()
        {
            var current = this;
            while (current.CurrentHost != null)
                current = current.CurrentHost;
            return current;
        }

        // --- State mutation (call from server-side CharacterManager only) ---

        public void AddPassenger(RelationshipParticipant passenger)
        {
            if (passengers.Contains(passenger)) return;
            passengers.Add(passenger);
            passenger.CurrentHost = this;
        }

        public void RemovePassenger(RelationshipParticipant passenger)
        {
            if (!passengers.Contains(passenger)) return;
            passengers.Remove(passenger);
            passenger.CurrentHost = null;
        }

        public void ClearAllPassengers()
        {
            foreach (var p in passengers)
                p.CurrentHost = null;
            passengers.Clear();
        }

        // --- Helpers ---

        private static RelationshipType HostRoleFor(RelationshipType passengerRole) => passengerRole switch
        {
            RelationshipType.Mounter   => RelationshipType.Mountable,
            RelationshipType.Follower  => RelationshipType.Followable,
            _                          => RelationshipType.None
        };
    }
}
