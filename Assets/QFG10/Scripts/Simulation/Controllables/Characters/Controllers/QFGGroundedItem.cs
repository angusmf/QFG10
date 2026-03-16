using Mirror;
using UnityEngine;

namespace QFG10.Simulation
{
    [RequireComponent(typeof(KinematicBody))]
    [RequireComponent(typeof(GravityComponent))]
    [RequireComponent(typeof(PositionSaveComponent))]
    public class QFGGroundedItem : NetworkBehaviour, IControllable
    {
        public bool playerControllable { get; set; }
    }
}