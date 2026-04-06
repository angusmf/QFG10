using System;
using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation.Carrying
{
    [Serializable]
    public class PickupRule
    {
        public string name;

        [Tooltip("Any of these tags on the carrier will match")]
        public List<QFGTagDefinition> carrierTags = new();

        [Tooltip("Any of these tags on the item will match")]
        public List<QFGTagDefinition> itemTags = new();
    }
}
