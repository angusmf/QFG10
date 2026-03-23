using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityJumpForward : AbilityBase
    {
        [Header("Jump Force")]
        [SerializeField] private float jumpForceX = 50f;
        [SerializeField] private float jumpForceY = 70f;

        [Header("Mounted Jump Force")]
        [SerializeField] private float mountedJumpForceX = 60f;
        [SerializeField] private float mountedJumpForceY = 80f;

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
        private MountComponent mount;

        private void Start()
        {
            gravity = this.FindComponent<GravityComponent>();
            mount = this.FindComponent<MountComponent>();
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

            bool isRidden = mount != null && mount.IsRidden;
            float forceX = (isRidden ? mountedJumpForceX : jumpForceX) * chargeRatio * jumpDirection;
            float forceY = (isRidden ? mountedJumpForceY : jumpForceY) * chargeRatio;

            body.SetTargetVelocity(new Vector2(forceX, 0f));
            body.SetYVelocity(forceY);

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