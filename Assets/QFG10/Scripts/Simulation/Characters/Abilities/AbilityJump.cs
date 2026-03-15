using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityJump : AbilityBase
    {
        [SerializeField] private float jumpForce = 7f;

        private GravityComponent gravity;

        private void Start()
        {
            gravity = GetComponentInParent<GravityComponent>();
        }

        public override void UpdateAbility()
        {
            if (ControllerInput.JumpWasPressed && gravity.IsGrounded)
                body.SetYVelocity(jumpForce);
            else if (ControllerInput.JumpWasReleased)
                if (body.Velocity.y > 0)
                    body.SetYVelocity(0.5f);
        }
    }
}