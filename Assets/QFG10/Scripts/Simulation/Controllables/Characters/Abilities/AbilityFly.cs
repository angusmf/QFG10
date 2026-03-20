using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityFly : AbilityBase
    {
        [SerializeField] private float maxSpeed = 5f;
        [SerializeField] private float accelerationTime = 0.2f;
        [SerializeField] private float decelerationTime = 0.1f;

        public override void UpdateAbility()
        {
            Vector2 input = ControllerInput.Movement;
            Vector2 targetVelocity = input * maxSpeed;

            float smoothTime = input.magnitude > 0.01f ? accelerationTime : decelerationTime;

            body.SetVelocity(Vector2.Lerp(
                body.Velocity,
                targetVelocity,
                Time.deltaTime / smoothTime
            ));
        }
    }
}