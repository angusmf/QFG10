using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    // No networking needed. Jump velocity is local state on the authority,
    // and position is synced by NetworkTransform on the controller.
    public class AbilityJump : AbilityBase
    {
        [SerializeField]
        private float jumpForce = 7;

        public override void UpdateAbility()
        {
            base.UpdateAbility();

            if (controller.ControllerInput.JumpWasPressed && controller.IsGrounded)
            {
                controller.SetYVelocity(jumpForce);
            }
            else if (controller.ControllerInput.JumpWasReleased)
            {
                if (controller.Velocity.y > 0)
                    controller.SetYVelocity(0.5f);
            }
        }
    }
}
