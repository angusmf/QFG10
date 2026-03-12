using System;
using UnityEngine;

namespace QFG10.Simulation
{
    [RequireComponent(typeof(KinematicBody))]
    public class GravityComponent : MonoBehaviour
    {
        [SerializeField] private float minGroundNormalY = 0.65f;
        [SerializeField] private float gravityModifier = 1f;

        private KinematicBody body;

        public bool IsGrounded { get; private set; }
        public event Action OnLanded;

        private bool wasGrounded;
        private Vector2 groundNormal;

        private void Awake()
        {
            body = GetComponent<KinematicBody>();
            body.OnCollisionNormal += HandleCollisionNormal;
            body.externalMovement = true;
        }

        private void OnDestroy()
        {
            if (body != null)
                body.OnCollisionNormal -= HandleCollisionNormal;
        }

        private void FixedUpdate()
        {
            if (!body.IsAuthority) return;

            body.velocity.y += gravityModifier * Time.deltaTime * Physics2D.gravity.y;

            wasGrounded = IsGrounded;
            IsGrounded = false;

            if (wasGrounded)
                body.velocity.x = body.targetVelocity.x;

            Vector2 deltaPosition = body.velocity * Time.deltaTime;
            Vector2 moveAlongGround = new Vector2(groundNormal.y, -groundNormal.x);

            body.Move(moveAlongGround * deltaPosition.x);
            body.Move(Vector2.up * deltaPosition.y);

            if (IsGrounded && !wasGrounded)
                OnLanded?.Invoke();
        }

        private void HandleCollisionNormal(Vector2 normal, bool yMovement)
        {
            if (normal.y > minGroundNormalY)
            {
                IsGrounded = true;
                if (yMovement)
                    groundNormal = normal;
            }
        }
    }
}