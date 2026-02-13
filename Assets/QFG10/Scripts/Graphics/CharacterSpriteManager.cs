using QFG10.Simulation;
using QFG10.Simulation.Characters;
using System;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSpriteManager : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private QFGCharacterController controller;

    private bool flipped = false;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        controller = gameObject.GetComponentInParent<QFGCharacterController>();
    }
    // Update is called once per frame
    void Update()
    {
        SetAnimationProperties();
        FlipCharacter();
    }

    private void SetAnimationProperties()
    {
        animator.SetFloat("Speed", Mathf.Abs(controller.Velocity.x));
    }

    private void FlipCharacter()
    {
        if (controller.Flipped != flipped)
        {
            spriteRenderer.flipX = !spriteRenderer.flipX;
            flipped = !flipped;
        }
    }

    internal void OnFlipped(bool previousValue, bool newValue)
    {
        FlipCharacter();
    }
}
