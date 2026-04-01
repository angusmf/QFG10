using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Relationships
{
    public class AuthorityManager
    {
        private static AuthorityManager _instance;
        public static AuthorityManager Instance => _instance ??= new AuthorityManager();
        public static void ResetInstance() => _instance = new AuthorityManager();

        public void Initialize()
        {
            RelationshipManager.Instance.OnLinked += HandleLinked;
            RelationshipManager.Instance.OnUnlinked += HandleUnlinked;
        }

        public void Teardown()
        {
            RelationshipManager.Instance.OnLinked -= HandleLinked;
            RelationshipManager.Instance.OnUnlinked -= HandleUnlinked;
        }

        private void HandleLinked(NetworkIdentity parent, NetworkIdentity child, RelationshipType type)
        {
            // Find the root of the tree and assign authority of the whole subtree to its owner
            var root = parent.FindComponent<RelationshipNode>()?.Root ?? parent;
            var conn = root.connectionToClient;
            if (conn != null)
                AssignSubtreeAuthority(root, conn);
        }

        private void HandleUnlinked(NetworkIdentity parent, NetworkIdentity child, RelationshipType type)
        {
            // Re-assign root's subtree (excluding the unlinked child's subtree)
            var root = parent.FindComponent<RelationshipNode>()?.Root ?? parent;
            var conn = root.connectionToClient;
            if (conn != null)
                AssignSubtreeAuthority(root, conn);

            // Release authority from the unlinked child's subtree
            ReleaseSubtreeAuthority(child);
        }

        /// <summary>
        /// Assigns client authority to every node in the subtree rooted at identity.
        /// </summary>
        public void AssignSubtreeAuthority(NetworkIdentity root, NetworkConnectionToClient conn)
        {
            if (root == null || conn == null) return;
            AssignAuthority(root, conn);

            var node = root.FindComponent<RelationshipNode>();
            if (node == null) return;

            foreach (var child in node.Children)
                AssignSubtreeAuthority(child, conn);
        }

        /// <summary>
        /// Releases client authority from every node in the subtree rooted at identity.
        /// </summary>
        public void ReleaseSubtreeAuthority(NetworkIdentity root)
        {
            if (root == null) return;
            ReleaseAuthority(root);

            var node = root.FindComponent<RelationshipNode>();
            if (node == null) return;

            foreach (var child in node.Children)
                ReleaseSubtreeAuthority(child);
        }

        /// <summary>
        /// Assigns client authority to a single identity, releasing existing authority first if needed.
        /// </summary>
        public void AssignAuthority(NetworkIdentity identity, NetworkConnectionToClient conn)
        {
            if (identity == null) { Debug.LogError("AuthorityManager.AssignAuthority: identity is null."); return; }
            if (conn == null) { Debug.LogError("AuthorityManager.AssignAuthority: conn is null."); return; }

            if (identity.connectionToClient == conn) return; // already correct
            if (identity.connectionToClient != null)
                identity.RemoveClientAuthority();

            identity.AssignClientAuthority(conn);
        }

        /// <summary>
        /// Releases client authority from a single identity.
        /// </summary>
        public void ReleaseAuthority(NetworkIdentity identity)
        {
            if (identity == null) { Debug.LogError("AuthorityManager.ReleaseAuthority: identity is null."); return; }
            if (identity.connectionToClient == null) return; // already no authority

            identity.RemoveClientAuthority();
        }
    }
}
