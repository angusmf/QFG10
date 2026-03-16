using Mirror;
using UnityEngine;

namespace QFG10.Simulation
{
    [RequireComponent(typeof(KinematicBody))]
    [RequireComponent(typeof(QFGTag))]
    public class PusherComponent : MonoBehaviour
    {
        [SerializeField] private PushRuleSet pushRuleSet;

        private KinematicBody body;
        private QFGTag myTag;

        private void Awake()
        {
            body = GetComponent<KinematicBody>();
            myTag = GetComponent<QFGTag>();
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

            var pushable = hit.collider.GetComponent<PushableComponent>();
            if (pushable == null) return;

            var pusheeTag = hit.collider.GetComponent<QFGTag>();
            var rule = pushRuleSet.GetMatchingRule(myTag, pusheeTag);
            if (rule == null) return;

            var pusheeBody = hit.collider.GetComponent<KinematicBody>();
            if (pusheeBody == null) return;

            pusheeBody.Move(delta * rule.transferRatio);
        }
    }
}