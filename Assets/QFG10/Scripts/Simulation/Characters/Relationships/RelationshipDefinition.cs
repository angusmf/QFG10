using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation.Characters.Relationships
{
    /// <summary>
    /// ScriptableObject that defines the relationship rules for a character type.
    /// Create one per character type (e.g. HorseDefinition, CatDefinition) and assign
    /// it to that character prefab's RelationshipParticipant component.
    ///
    /// Type-level compatibility is defined here. Per-character overrides live on
    /// RelationshipParticipant so they can differ per instance without a new asset.
    /// </summary>
    [CreateAssetMenu(fileName = "NewRelationshipDefinition", menuName = "QFG10/Relationship Definition")]
    public class RelationshipDefinition : ScriptableObject
    {
        [Tooltip("Which relationship roles this character type can take on.")]
        public RelationshipType supportedRoles;

        [Header("Mount / Follow Rules")]
        [Tooltip("Which other definitions are allowed to mount or follow this character. " +
                 "Empty means no type-level restrictions — use RelationshipParticipant.allowedPartners " +
                 "for per-instance restrictions if needed.")]
        public List<RelationshipDefinition> allowedPassengerDefinitions = new();

        [Tooltip("Maximum simultaneous passengers (riders or followers). 0 = unlimited.")]
        public int maxPassengers = 1;

        [Tooltip("If true, this character can be a passenger on another while also carrying passengers. " +
                 "E.g. a dog can be mounted by a cat while itself mounted on a horse.")]
        public bool canSimultaneouslyGiveAndReceive = true;

        [Tooltip("Maximum distance for the interaction to be valid. 0 = no range check.")]
        public float interactionRange = 3f;

        // --- Queries ---

        public bool SupportsRole(RelationshipType role)
            => (supportedRoles & role) != 0;

        /// <summary>
        /// Returns true if <paramref name="passengerDefinition"/> is allowed to board
        /// a character of this definition, at the type level.
        /// Per-instance overrides are checked separately in RelationshipParticipant.
        /// </summary>
        public bool AllowsPassenger(RelationshipDefinition passengerDefinition)
        {
            // Empty list = no type restrictions
            if (allowedPassengerDefinitions.Count == 0) return true;
            return allowedPassengerDefinitions.Contains(passengerDefinition);
        }
    }
}
