using System;
using UnityEngine;
using Unity.Netcode;
using QFG10.Input;
using QFG10.Simulation.Characters.Abilities;

namespace QFG10.Simulation.Characters
{
    public class QFGCharacterController : KinematicPhysicsObject
    {
        [SerializeField]
        private bool flippable = true;
        public bool Flippable => flippable;

        public bool Flipped => flipped.Value;
        
        public float maxSpeed = 4;
        public float jumpForce = 7;

        private NetworkVariable<bool> flipped = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        private IControllerInput controllerInput;
        private NPCInputManager nPCInputManager;
        private NetworkObject networkObject;

        private CharacterSpriteManager characterSpriteManager;

        private AbilityBase[] abilities = new AbilityBase[0];

        private void Awake()
        {
            nPCInputManager = GetComponent<NPCInputManager>();
            networkObject = GetComponent<NetworkObject>();
            characterSpriteManager = GetComponentInChildren<CharacterSpriteManager>();
            abilities = GetComponentsInChildren<AbilityBase>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            flipped.OnValueChanged += characterSpriteManager.OnFlipped;
            SetController();
        }

        private void SetController()
        {
            if (networkObject.IsOwner)
            {
                if (networkObject.IsLocalPlayer)
                {
                    nPCInputManager.enabled = false;
                    controllerInput = PlayerInputManager.Instance;
                }
                else
                {   
                    nPCInputManager.enabled = true;
                    controllerInput = nPCInputManager;
                }
            }
        }

        protected override void DoUpdate()
        {
            Vector2 move = Vector2.zero;

            move = controllerInput.Movement;

            if (controllerInput.JumpWasPressed && grounded)
            {
                velocity.y = jumpForce;
            }
            else if (controllerInput.JumpWasReleased)
            {
                if (velocity.y > 0) velocity.y = 0.5f;
            }

            FlipCharacter(move);

            targetVelocity = move * maxSpeed;

            foreach(var ability in abilities)
                ability.UpdateAbility();
        }

        private void FlipCharacter(Vector2 move)
        {
            if (!flippable) return;

            if (Mathf.Abs(move.x) > .01f)
            {
                flipped.Value = move.x < 0;
            }
        }
    }
}

