using QFG10.Simulation;
using QFG10.Simulation.Characters;
using QFG10.Simulation.Characters.Abilities;
using UnityEngine;
using QFG10;

namespace QFG10.Graphics
{
    public class CharacterSpriteManager : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private KinematicBody body;

        private void Awake()
        {
            spriteRenderer = this.FindComponent<SpriteRenderer>();
            animator = this.FindComponent<Animator>();
            body = this.FindComponent<KinematicBody>();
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
        }

        private void FlipSprite(bool flipped)
        {
            spriteRenderer.flipX = flipped;
        }
    }
}