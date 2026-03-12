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

        private void Awake()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            animator = GetComponentInChildren<Animator>();
            body = GetComponentInParent<KinematicBody>();
            body.GetComponentInChildren<AbilityFlipNetwork>().OnFlipped += FlipSprite; 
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