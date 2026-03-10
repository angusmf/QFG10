using QFG10.Simulation.Characters;
using QFG10.Simulation.Characters.Abilities;
using UnityEngine;

namespace QFG10.Graphics
{
    public class CharacterSpriteManager : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private QFGCharacterController controller;

        private void Awake()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            animator = GetComponentInChildren<Animator>();
            controller = GetComponentInParent<QFGCharacterController>();
            controller.GetComponentInChildren<AbilityFlipNetwork>().OnFlipped += FlipSprite;
        }

        private void Update()
        {
            if (controller.isOwned)
                SetAnimationProperties();
        }

        private void SetAnimationProperties()
        {
            animator.SetFloat("Speed", Mathf.Abs(controller.Velocity.x));
        }

        private void FlipSprite(bool flipped)
        {
            spriteRenderer.flipX = flipped;
        }
    }
}