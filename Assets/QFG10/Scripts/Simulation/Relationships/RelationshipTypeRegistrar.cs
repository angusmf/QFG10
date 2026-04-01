using UnityEngine;

namespace QFG10.Simulation.Relationships
{
    /// <summary>
    /// Place in scene alongside NetworkManager. Populates RelationshipTypeRegistry
    /// with all configured RelationshipType assets at startup.
    /// </summary>
    public class RelationshipTypeRegistrar : MonoBehaviour
    {
        [SerializeField] private RelationshipType[] relationshipTypes;

        private void Awake()
        {
            RelationshipTypeRegistry.ResetInstance();
            foreach (var type in relationshipTypes)
            {
                if (type != null)
                    RelationshipTypeRegistry.Instance.Register(type);
            }
        }
    }
}
