using QFG10.Input;
using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    [RequireComponent(typeof(AbilityFlipNetwork))]
    public class AbilityFlip : AbilityBase
    {
        private AbilityFlipNetwork network;


        private void Start()
        {
            network = GetComponent<AbilityFlipNetwork>();
        }

        public override void UpdateAbility()
        {
            if (Mathf.Abs(controller.ControllerInput.Movement.x) > .01f)
                network.SetFlipped(controller.ControllerInput.Movement.x < 0);
        }
    }
}
