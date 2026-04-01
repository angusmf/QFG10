using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Relationships
{
    /// <summary>
    /// Place in scene alongside NetworkManager.
    /// Drives RelationshipManager and AuthorityManager lifecycle.
    /// </summary>
    public class RelationshipManagerBehaviour : NetworkBehaviour
    {
        public override void OnStartServer()
        {
            RelationshipManager.ResetInstance();
            AuthorityManager.ResetInstance();
            AuthorityManager.Instance.Initialize();
        }

        public override void OnStopServer()
        {
            AuthorityManager.Instance.Teardown();
        }
    }
}
