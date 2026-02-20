using QFG10.Input;
using Unity.Netcode;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public abstract class AbilityBase : NetworkBehaviour
    {
        protected QFGCharacterController controller;
        protected BaseInputManager controllerInput;
        protected bool initialized;

        public virtual void Init(QFGCharacterController controller, BaseInputManager controllerInput)
        {
            this.controller = controller;
            this.controllerInput = controllerInput;
            this.initialized = true;
        }

        public virtual void UpdateAbility()
        {
            if (!initialized) return;
        }
    }
}
