using QFG10.Simulation.Characters.Abilities;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityWalk : AbilityBase
    {
        public float maxSpeed = 4;
        public override void UpdateAbility()
        {
            base.UpdateAbility();

            Vector2 move = Vector2.zero;

            move = controllerInput.Movement;

            controller.SetTargetVelocity(move * maxSpeed);
        }
    }
}