using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityWalk : AbilityBase
    {
        public float maxSpeed = 4f;

        public override void UpdateAbility()
        {
            body.SetTargetVelocity(ControllerInput.Movement * maxSpeed);
        }
    }
}