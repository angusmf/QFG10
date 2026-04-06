using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation.Carrying
{
    [CreateAssetMenu(fileName = "TransferRuleSet", menuName = "QFG10/Carry/Transfer Rule Set")]
    public class TransferRuleSet : ScriptableObject
    {
        public List<TransferRule> rules = new();

        public bool CanTransfer(QFGTags carrier, QFGTags recipient, QFGTags item)
        {
            if (carrier == null || recipient == null || item == null) return false;

            foreach (var rule in rules)
                if (carrier.AnyHasAnyTag(rule.carrierTags) &&
                    recipient.AnyHasAnyTag(rule.recipientTags) &&
                    item.HasAnyTag(rule.itemTags))
                    return true;

            return false;
        }
    }
}
