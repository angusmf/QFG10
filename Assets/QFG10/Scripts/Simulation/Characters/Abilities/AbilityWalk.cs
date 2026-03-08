using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityWalk : AbilityBase
    {
        public float maxSpeed = 4;
        bool moved = false;
        public override void UpdateAbility()
        {
            controller.SetTargetVelocity(controller.ControllerInput.Movement * maxSpeed);
        }
    }
}
