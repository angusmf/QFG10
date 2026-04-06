using Mirror;
using QFG10.Simulation.Characters;
using UnityEngine;

namespace QFG10.Simulation
{
    [RequireComponent(typeof(QFGTags))]
    public class PusherComponent : NetworkBehaviour
    {
        [SerializeField] private PushRuleSet pushRuleSet;

        private KinematicBody body;
        private QFGTags myTag;
        private int groundLayer;

        private void Awake()
        {
            body = this.FindComponent<KinematicBody>();
            myTag = this.FindComponent<QFGTags>();
            groundLayer = LayerMask.NameToLayer("Ground");
            body.OnCollisionHit += HandleCollisionHit;
        }

        private void OnDestroy()
        {
            if (body != null)
                body.OnCollisionHit -= HandleCollisionHit;
        }

        public void SetPushRuleSet(PushRuleSet ruleSet)
        {
            pushRuleSet = ruleSet;
        }

        private void HandleCollisionHit(RaycastHit2D hit, Vector2 delta)
        {
            if (pushRuleSet == null) return;
            if (hit.collider.gameObject.layer == groundLayer) return;

            var pushable = PushableComponent.GetByCollider(hit.collider);
            if (pushable == null) return;

            var rule = pushRuleSet.GetMatchingRule(myTag, pushable.Tag);
            if (rule == null) return;

            CmdPush(pushable.Identity, delta * rule.transferRatio);
        }

        [Command]
        private void CmdPush(NetworkIdentity pushee, Vector2 delta)
        {
            var pushable = PushableComponent.GetByIdentity(pushee);
            if (pushable == null) return;
            pushable.Body.Move(delta);
        }
    }
}