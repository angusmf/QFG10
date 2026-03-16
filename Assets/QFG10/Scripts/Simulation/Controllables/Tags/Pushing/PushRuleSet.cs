using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation
{
    [CreateAssetMenu(fileName = "PushRuleSet", menuName = "QFG10/Push Rule Set")]
    public class PushRuleSet : ScriptableObject
    {
        public List<PushRule> rules = new();

        // returns the first matching rule, or null if none match
        public PushRule GetMatchingRule(QFGTag pusher, QFGTag pushee)
        {
            if (pusher == null || pushee == null) return null;

            foreach (var rule in rules)
            {
                if (pusher.HasAnyTag(rule.pusherTags) && pushee.HasAnyTag(rule.pusheeTags))
                    return rule;
            }

            return null;
        }
    }
}