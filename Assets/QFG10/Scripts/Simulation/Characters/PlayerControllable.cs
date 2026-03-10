using QFG10.Simulation.Characters;
using UnityEngine;

namespace QFG10.Simulation
{
    public class PlayerControllable : MonoBehaviour
    {
        private void Awake()
        {
            var controller = GetComponentInParent<QFGCharacterController>();
            if (controller != null)
                controller.playerControllable = true;
        }
    }
}