using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    // No networking needed. Target velocity is local state on the authority,
    // and position is synced by NetworkTransform on the controller.
    public class AbilityWalk : AbilityBase
    {
        public float maxSpeed = 4;
        bool moved = false;
        public override void UpdateAbility()
        {
            controller.SetTargetVelocity(controller.ControllerInput.Movement * maxSpeed);

            if (controller.ControllerInput.Movement.magnitude != Vector2.zero.magnitude && !moved)
            {
                Debug.Log($"Movement: {controller.ControllerInput.Movement}");
                moved = true;
            }
            else
            {
                if (controller.ControllerInput.Movement.magnitude == Vector2.zero.magnitude)
                    moved = false;
            }
        }
    }
}
