using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    // No networking needed. Target velocity is local state on the authority,
    // and position is synced by NetworkTransform on the controller.
    public class AbilityWalk : AbilityBase
    {
        public float maxSpeed = 4;

        public override void UpdateAbility()
        {
            controller.SetTargetVelocity(controller.ControllerInput.Movement * maxSpeed);
        }
    }
}
