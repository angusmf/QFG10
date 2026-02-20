using QFG10.Input;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityJump : AbilityBase
    {
        [SerializeField]
        private float jumpForce = 7;
        public override void UpdateAbility()
        {
            base.UpdateAbility();
            if (controllerInput.JumpWasPressed && controller.IsGrounded)
            {
                controller.SetYVelocity(jumpForce);
            }
            else if (controllerInput.JumpWasReleased)
            {
                if (controller.Velocity.y > 0)
                    controller.SetYVelocity(0.5f);
            }
        }
    }
}
