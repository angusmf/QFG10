using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    [RequireComponent(typeof(KinematicBody))]
    [RequireComponent(typeof(AbilityTickerComponent))]
    [RequireComponent(typeof(PositionSaveComponent))]
    public class QFGHoverController : NetworkBehaviour, IControllable
    {
        public bool playerControllable { get; set; }
    }
}