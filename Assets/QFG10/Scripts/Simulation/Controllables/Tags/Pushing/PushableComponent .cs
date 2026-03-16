using UnityEngine;

namespace QFG10.Simulation
{
    // Marks an object as pushable. No active logic needed beyond being findable.
    [RequireComponent(typeof(KinematicBody))]
    [RequireComponent(typeof(QFGTag))]
    public class PushableComponent : MonoBehaviour { }
}