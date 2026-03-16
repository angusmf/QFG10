using System;
using System.Collections.Generic;
using UnityEngine;

namespace QFG10.Simulation
{
    [Serializable]
    public class PushRule
    {
        [Tooltip("Any of these tags on the pusher will match")]
        public List<string> pusherTags = new();

        [Tooltip("Any of these tags on the pushee will match")]
        public List<string> pusheeTags = new();

        [Range(0f, 1f)]
        [Tooltip("How much of the pusher's movement delta is applied to the pushee")]
        public float transferRatio = 1f;
    }
}