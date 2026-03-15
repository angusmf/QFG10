using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityWalk : AbilityBase
    {
        public float maxSpeed = 4f;

        public override void UpdateAbility()
        {
            if (ControllerInput.Movement != Vector2.zero)
                Debug.Log($"ControllerInput.Movement: {ControllerInput.Movement}");
            body.SetTargetVelocity(ControllerInput.Movement * maxSpeed);
        }
    }
}