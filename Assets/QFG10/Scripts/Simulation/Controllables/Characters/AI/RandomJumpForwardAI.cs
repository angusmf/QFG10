using QFG10.Input;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    /// <summary>
    /// Variant 1: Purely random jump behavior.
    /// Picks a random direction and jump interval, holds jump briefly, then releases.
    /// No awareness of surroundings or grounded state.
    /// </summary>
    public class RandomJumpForwardAI : NpcAbilityBase
    {
        [Header("Jump Interval")]
        [SerializeField] private float minJumpInterval = 0.5f;
        [SerializeField] private float maxJumpInterval = 2f;

        [Header("Jump Hold")]
        [SerializeField] private float minJumpHoldTime = 0.05f;
        [SerializeField] private float maxJumpHoldTime = 0.3f;

        private float _jumpTimer;
        private float _jumpHoldTimer;
        private bool _jumping;
        private float _jumpInterval;
        private float _jumpHoldTime;

        private void Start()
        {
            ScheduleNextJump();
        }

        private void StartJump(NpcInput input)
        {
            float direction = Random.value > 0.5f ? 1f : -1f;
            input.SetMovement(new Vector2(direction, 0f));
            input.SetJumpPressed();
            _jumping = true;
            _jumpHoldTimer = 0f;
            _jumpHoldTime = Random.Range(minJumpHoldTime, maxJumpHoldTime);
        }

        public override void UpdateAbility()
        {
            var input = NpcInput;
            if (input == null) return;

            if (_jumping)
            {
                //input.SetMovement(Vector2.zero);
                _jumpHoldTimer += Time.deltaTime;
                input.SetJumpHeld();

                if (_jumpHoldTimer >= _jumpHoldTime)
                {
                    input.SetJumpReleased();
                    _jumping = false;
                    ScheduleNextJump();
                }
            }
            else
            {
                _jumpTimer += Time.deltaTime;
                if (_jumpTimer >= _jumpInterval)
                    StartJump(input);
            }
        }

        private void ScheduleNextJump()
        {
            _jumpTimer = 0f;
            _jumpInterval = Random.Range(minJumpInterval, maxJumpInterval);
        }
    }
}