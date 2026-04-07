using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityJumpForward : AbilityBase
    {
        [Header("Jump Force")]
        [SerializeField] private float jumpForceX = 5f;
        [SerializeField] private float jumpForceY = 7f;

        [Header("Mounted Jump Force")]
        [SerializeField] private float mountedJumpForceX = 6f;
        [SerializeField] private float mountedJumpForceY = 8f;

        [Header("Jump Cut")]
        [SerializeField] private float jumpCutFactor = 0.5f;

        [Header("Air Jump")]
        public bool canAirJump = false;
        [SerializeField] private float airJumpForceX = 50f;
        [SerializeField] private float airJumpForceY = 50f;

        private bool hasAirJump;
        private float jumpDirection;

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
            Debug.Log($"name:{gameObject.transform.root.name} f:{Time.frameCount} 4 AbilityJumpForward UpdateAbility");
            if (ControllerInput.JumpWasPressed)
            {
                Debug.Log($"name:{gameObject.transform.root.name} f:{Time.frameCount} 4.1 AbilityJumpForward JumpWasPressed");
                TryJump();
            }

            if (ControllerInput.JumpWasReleased)
                CutJump();
        }

        private void TryJump()
        {
            if (gravity == null) return;
            bool isGrounded = gravity.IsGrounded;
            bool canAir = canAirJump && !hasAirJump;

            if (!isGrounded && !canAir) return;

            jumpDirection = Mathf.Abs(ControllerInput.Movement.x) > 0.01f
                ? Mathf.Sign(ControllerInput.Movement.x)
                : 0f;

            bool isRidden = mount != null && mount.IsRidden;
            float forceX = isRidden ? mountedJumpForceX : (canAir ? airJumpForceX : jumpForceX);
            float forceY = isRidden ? mountedJumpForceY : (canAir ? airJumpForceY : jumpForceY);

            body.SetTargetVelocity(new Vector2(forceX * jumpDirection, 0f));
            body.SetYVelocity(forceY);

            if (!isGrounded)
                hasAirJump = true;
        }

        private void CutJump()
        {
            if (body.Velocity.y > 0)
                body.SetYVelocity(body.Velocity.y * jumpCutFactor);
        }

        private void HandleLanded()
        {
            body.SetTargetVelocity(Vector2.zero);
            hasAirJump = false;
        }
    }
}