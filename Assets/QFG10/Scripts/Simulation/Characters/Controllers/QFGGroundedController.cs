using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    [RequireComponent(typeof(KinematicBody))]
    [RequireComponent(typeof(GravityComponent))]
    [RequireComponent(typeof(AbilityTickerComponent))]
    [RequireComponent(typeof(PositionSaveComponent))]
    public class QFGGroundedController : NetworkBehaviour, IControllable
    {
        public bool playerControllable { get; set; }
    }
}