using System;
using UnityEngine;
using Unity.Netcode;

public class KinematicPlayerController : KinematicPhysicsObject
{
    public float maxSpeed = 4;
    public float jumpForce = 7;

    private SpriteRenderer spriteRenderer;
    private Animator animator;

    NetworkVariable<bool> flipped = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
    }

    public override void OnNetworkSpawn ()
    {
        base.OnNetworkSpawn ();
        flipped.OnValueChanged += OnFlipped;
    }

    private void OnFlipped(bool previousValue, bool newValue)
    {
        spriteRenderer.flipX = newValue;
    }

    protected override void DoUpdate()
    {
        SetAnimationProperties();
        Vector2 move = Vector2.zero;

        move = InputManager.Movement;

        if (InputManager.JumpWasPressed && grounded)
        {
            velocity.y = jumpForce;
        }
        else if (InputManager.JumpWasReleased)
        {
            if (velocity.y > 0) velocity.y = 0.5f;
        }

        FlipCharacter(move);

        targetVelocity = move * maxSpeed;
    }

    private void FlipCharacter(Vector2 move)
    {
        bool flipSprite = Mathf.Abs(move.x) > .01f && spriteRenderer.flipX ? move.x > 0 : move.x < 0;
        if (flipSprite)
        {
            spriteRenderer.flipX = !spriteRenderer.flipX;
            flipped.Value = spriteRenderer.flipX;
        }
    }



    private void SetAnimationProperties()
    {
        animator.SetFloat("Speed", Mathf.Abs(velocity.x));
    }
}
