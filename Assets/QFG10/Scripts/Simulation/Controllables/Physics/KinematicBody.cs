using System;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace QFG10.Simulation
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class KinematicBody : NetworkBehaviour
    {
        [SerializeField] private ContactFilter2D contactFilter;

        private Rigidbody2D rb2D;

        private RaycastHit2D[] hitBuffer = new RaycastHit2D[16];
        private List<RaycastHit2D> hitBufferList = new List<RaycastHit2D>(16);

        private const float minMoveDistance = 0.001f;
        private const float shellRadius = 0.01f;

        public Vector2 velocity;
        public Vector2 Velocity => velocity;
        public Vector2 targetVelocity;

        public event Action<Vector2, bool> OnCollisionNormal;
        public event Action<RaycastHit2D, Vector2> OnCollisionHit;

        public bool externalMovement;

        public bool IsAuthority => isOwned || (isServer && connectionToClient == null);

        private void OnEnable()
        {
            rb2D = GetComponent<Rigidbody2D>();
            rb2D.bodyType = RigidbodyType2D.Kinematic;
        }

        private void Start()
        {
            RefreshContactFilter();
        }

        public void RefreshContactFilter()
        {
            contactFilter.useTriggers = false;
            contactFilter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
            contactFilter.useLayerMask = true;
        }

        private void FixedUpdate()
        {
            if (!IsAuthority) return;
            if (externalMovement) return;
            Move(velocity * Time.deltaTime);
        }

        public void Move(Vector2 delta)
        {
            MoveAxis(new Vector2(delta.x, 0f), false);
            MoveAxis(Vector2.up * delta.y, true);
        }

        private void MoveAxis(Vector2 move, bool yMovement)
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

                    OnCollisionNormal?.Invoke(currentNormal, yMovement);
                    OnCollisionHit?.Invoke(hitBufferList[i], move);

                    float projection = Vector2.Dot(velocity, currentNormal);
                    if (projection < 0)
                        velocity -= projection * currentNormal;

                    float modifiedDistance = hitBufferList[i].distance - shellRadius;
                    distance = modifiedDistance < distance ? modifiedDistance : distance;
                }

                rb2D.position += move.normalized * distance;
            }
        }

        public void SetXVelocity(float x) => velocity = new Vector2(x, velocity.y);
        public void SetYVelocity(float y) => velocity = new Vector2(velocity.x, y);
        public void SetVelocity(Vector2 v) => velocity = v;
        public void SetTargetVelocity(Vector2 v) => targetVelocity = v;
    }
}