using QFG10.Simulation;
using QFG10.Simulation.Characters;
using System;
using UnityEngine;
using UnityEngine.UI;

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
            controller = gameObject.GetComponentInParent<QFGCharacterController>();
            controller.ActionFlip += FlipSprite;
        }
        // Update is called once per frame
        void Update()
        {
            if (controller.IsOwner)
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
