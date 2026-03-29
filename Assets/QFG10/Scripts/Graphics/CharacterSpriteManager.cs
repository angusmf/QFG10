using QFG10;
using QFG10.Simulation;
using QFG10.Simulation.Characters;
using QFG10.Simulation.Characters.Abilities;
using UnityEngine;

namespace QFG10.Graphics
{
    public class CharacterSpriteManager : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private KinematicBody body;
        private RiderComponent rider;

        private void Awake()
        {
            spriteRenderer = this.FindComponent<SpriteRenderer>();
            animator = this.FindComponent<Animator>();
            body = this.FindComponent<KinematicBody>();
            rider = body.FindComponent<RiderComponent>();
            body.FindComponent<AbilityFlipNetwork>().OnFlipped += FlipSprite; 
        }

        private void Update()
        {
            if (body.IsAuthority)
                SetAnimationProperties();
        }

        private void SetAnimationProperties()
        {
            animator.SetFloat("Speed", Mathf.Abs(body.Velocity.x));
            if (rider != null)
            {
                animator.SetBool("Riding", rider.IsRiding);
            }
        }

        private void FlipSprite(bool flipped)
        {
            spriteRenderer.flipX = flipped;
        }
    }
}