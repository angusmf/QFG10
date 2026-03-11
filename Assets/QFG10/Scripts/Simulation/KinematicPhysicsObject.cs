using System;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

namespace QFG10.Simulation
{
    public class KinematicPhysicsObject : NetworkBehaviour
    {
        [SerializeField] private float minGroundNormalY = .65f;
        [SerializeField] private float gravityModifier = 1f;
        [SerializeField] private ContactFilter2D contactFilter;

        protected Vector2 targetVelocity;
        protected bool grounded;
        protected Vector2 velocity;
        public Vector2 Velocity => velocity;
        public bool IsGrounded => grounded;

        public event Action OnLanded;

        private bool wasGrounded;
        private Vector2 groundNormal;
        private Rigidbody2D rb2D;

        private RaycastHit2D[] hitBuffer = new RaycastHit2D[16];
        private List<RaycastHit2D> hitBufferList = new List<RaycastHit2D>(16);

        private const float minMoveDistance = 0.001f;
        private const float shellRadius = 0.01f;

        private void OnEnable()
        {
            rb2D = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            contactFilter.useTriggers = false;
            contactFilter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
            contactFilter.useLayerMask = true;
        }

        private void Update()
        {
            if (!isServer && !isOwned) return;
            if (isServer && connectionToClient != null) return;
            DoUpdate();
        }

        protected virtual void DoUpdate() { }

        public void SetXVelocity(float x)
            => velocity = new Vector2(x, velocity.y);

        public void SetYVelocity(float y)
            => velocity = new Vector2(velocity.x, y);

        public void SetVelocity(Vector2 velocity)
            => this.velocity = velocity;

        public void SetTargetVelocity(Vector2 targetVelocity)
            => this.targetVelocity = targetVelocity;

        private void FixedUpdate()
        {
            if (!isServer && !isOwned) return;
            if (isServer && connectionToClient != null) return;

            velocity.y += gravityModifier * Time.deltaTime * Physics2D.gravity.y;

            if (grounded)
                velocity.x = targetVelocity.x;

            wasGrounded = grounded;
            grounded = false;

            Vector2 deltaPosition = velocity * Time.deltaTime;
            Vector2 moveAlongGround = new Vector2(groundNormal.y, -groundNormal.x);

            Movement(moveAlongGround * deltaPosition.x, false);
            Movement(Vector2.up * deltaPosition.y, true);

            if (grounded && !wasGrounded)
                OnLanded?.Invoke();
        }

        private void Movement(Vector2 move, bool yMovement)
        {
            float distance = move.magnitude;

            if (distance > minMoveDistance)
            {
                int count = rb2D.Cast(move, contactFilter, hitBuffer, distance + shellRadius);
                hitBufferList.Clear();
                for (int i = 0; i < count; i++)
                    hitBufferList.Add(hitBuffer[i]);

                for (int i = 0; i < hitBufferList.Count; i++)
                {
                    Vector2 currentNormal = hitBufferList[i].normal;
                    if (currentNormal.y > minGroundNormalY)
                    {
                        grounded = true;
                        if (yMovement)
                        {
                            groundNormal = currentNormal;
                            currentNormal.x = 0f;
                        }
                    }

                    float projection = Vector2.Dot(velocity, currentNormal);
                    if (projection < 0)
                        velocity -= projection * currentNormal;

                    float modifiedDistance = hitBufferList[i].distance - shellRadius;
                    distance = modifiedDistance < distance ? modifiedDistance : distance;
                }

                rb2D.position += move.normalized * distance;
            }
        }
    }
}