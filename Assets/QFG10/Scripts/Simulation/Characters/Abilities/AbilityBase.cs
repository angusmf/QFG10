using QFG10.Input;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    // MonoBehaviour, not NetworkBehaviour.
    //
    // Abilities don't have their own network identity or state — they are driven entirely
    // by the controller, which is already a NetworkBehaviour. If a specific ability needs
    // to send Commands or RPCs (e.g. AbilityAttack), route them through the controller
    // via a method call rather than making the entire base class pay the NetworkBehaviour cost.
    //
    // Example pattern for a networked ability action:
    //   controller.CmdRequestAttack(targetId);
    public abstract class AbilityBase : MonoBehaviour
    {
        protected QFGCharacterController controller;

        private void Awake()
        {
            controller = GetComponentInParent<QFGCharacterController>();
        }

        public virtual void UpdateAbility()
        {

        }
    }
}
