using QFG10.Input;
using Unity.Netcode;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public abstract class AbilityBase : NetworkBehaviour
    {
        protected QFGCharacterController controller;
        protected IControllerInput controllerInput;

        public void Init(QFGCharacterController controller, IControllerInput controllerInput)
        {
            this.controller = controller;
            this.controllerInput = controllerInput;
        }

        public virtual void UpdateAbility()
        {

        }
    }
}
