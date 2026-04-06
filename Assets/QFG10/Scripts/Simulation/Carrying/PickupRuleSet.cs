using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation.Carrying
{
    [CreateAssetMenu(fileName = "PickupRuleSet", menuName = "QFG10/Carry/Pickup Rule Set")]
    public class PickupRuleSet : ScriptableObject
    {
        public List<PickupRule> rules = new();

        public bool CanPickUp(QFGTags carrier, QFGTags item)
        {
            if (carrier == null || item == null) return false;

            foreach (var rule in rules)
                if (carrier.AnyHasAnyTag(rule.carrierTags) && item.HasAnyTag(rule.itemTags))
                    return true;

            return false;
        }
    }
}
