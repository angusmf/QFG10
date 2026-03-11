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
        public bool canAirJump = true;
        [SerializeField] private float airJumpMinCharge = 0.05f;
        [SerializeField] private float airJumpMaxCharge = 0.3f;

        private bool isCharging;
        private float chargeTime;
        private float jumpDirection;
        private bool hasAirJump;

        private void Start()
        {
            controller.OnLanded += HandleLanded;
        }

        private void OnDestroy()
        {
            if (controller != null)
                controller.OnLanded -= HandleLanded;
        }

        public override void UpdateAbility()
        {
            if (controller.ControllerInput.JumpWasPressed)
            {
                Debug.Log("JumpWasPressed");
                TryBeginCharge();
            }

            if (isCharging)
            {
                chargeTime += Time.deltaTime;
                Debug.Log($"Charging: {chargeTime}");
            }

            if (controller.ControllerInput.JumpWasReleased && isCharging)
            {
                Debug.Log($"JumpWasReleased, chargeTime: {chargeTime}, isGrounded: {controller.IsGrounded}, hasAirJump: {hasAirJump}, canAirJump: {canAirJump}");
                ReleaseJump();
            }
        }

        private void TryBeginCharge()
        {
            bool canJump = controller.IsGrounded || (canAirJump && !hasAirJump);
            if (!canJump) return;

            isCharging = true;
            chargeTime = 0f;
            jumpDirection = Mathf.Abs(controller.ControllerInput.Movement.x) > 0.01f
                ? Mathf.Sign(controller.ControllerInput.Movement.x)
                : 0f;
        }

        private void ReleaseJump()
        {
            bool isAirJump = !controller.IsGrounded;
            float min = isAirJump ? airJumpMinCharge : minCharge;
            float max = isAirJump ? airJumpMaxCharge : maxCharge;

            // chargeRatio goes from min/max to 1.0 as chargeTime goes from 0 to max
            float chargeRatio = Mathf.Clamp01(chargeTime / max);
            chargeRatio = Mathf.Max(chargeRatio, min / max);

            // X uses SetTargetVelocity so it takes effect while still grounded,
            // then persists naturally once airborne
            controller.SetTargetVelocity(new Vector2(jumpForceX * chargeRatio * jumpDirection, 0f));
            controller.SetYVelocity(jumpForceY * chargeRatio);

            if (isAirJump)
                hasAirJump = true;

            isCharging = false;
            chargeTime = 0f;
            jumpDirection = 0f;
        }

        private void HandleLanded()
        {
            // zero out target velocity so the character stops moving horizontally on landing
            controller.SetTargetVelocity(Vector2.zero);
            hasAirJump = false;
        }
    }
}