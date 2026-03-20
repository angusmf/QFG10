using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityJumpForward : AbilityBase
    {
        [Header("Jump Force")]
        [SerializeField] private float jumpForceX = 50f;
        [SerializeField] private float jumpForceY = 70f;

        [Header("Charge")]
        [SerializeField] private float minCharge = 0.05f;
        [SerializeField] private float maxCharge = 0.5f;

        [Header("Air Jump")]
        public bool canAirJump = false;
        [SerializeField] private float airJumpMinCharge = 0.05f;
        [SerializeField] private float airJumpMaxCharge = 0.3f;

        private bool isCharging;
        private float chargeTime;
        private float jumpDirection;
        private bool hasAirJump;

        private GravityComponent gravity;

        private void Start()
        {
            gravity = GetComponentInParent<GravityComponent>();
            gravity.OnLanded += HandleLanded;
        }

        private void OnDestroy()
        {
            if (gravity != null)
                gravity.OnLanded -= HandleLanded;
        }

        public override void UpdateAbility()
        {
            if (ControllerInput.JumpWasPressed)
                TryBeginCharge();

            if (isCharging)
                chargeTime += Time.deltaTime;

            if (ControllerInput.JumpWasReleased && isCharging)
                ReleaseJump();
        }

        private void TryBeginCharge()
        {
            bool canJump = gravity.IsGrounded || (canAirJump && !hasAirJump);
            if (!canJump) return;

            isCharging = true;
            chargeTime = 0f;
            jumpDirection = Mathf.Abs(ControllerInput.Movement.x) > 0.01f
                ? Mathf.Sign(ControllerInput.Movement.x)
                : 0f;
        }

        private void ReleaseJump()
        {
            bool isAirJump = !gravity.IsGrounded;
            float min = isAirJump ? airJumpMinCharge : minCharge;
            float max = isAirJump ? airJumpMaxCharge : maxCharge;

            float chargeRatio = Mathf.Clamp01(chargeTime / max);
            chargeRatio = Mathf.Max(chargeRatio, min / max);

            body.SetTargetVelocity(new Vector2(jumpForceX * chargeRatio * jumpDirection, 0f));
            body.SetYVelocity(jumpForceY * chargeRatio);

            if (isAirJump)
                hasAirJump = true;

            isCharging = false;
            chargeTime = 0f;
            jumpDirection = 0f;
        }

        private void HandleLanded()
        {
            body.SetTargetVelocity(Vector2.zero);
            hasAirJump = false;
        }
    }
}