using System;
using UnityEngine;
using Unity.Netcode;
using QFG10.Input;
using QFG10.Simulation.Characters.Abilities;

namespace QFG10.Simulation.Characters
{
    public class QFGCharacterController : KinematicPhysicsObject
    {
        public IControllerInput ControllerInput => controllerInput;
        
        public float maxSpeed = 4;


        private IControllerInput controllerInput;
        private NPCInputManager nPCInputManager;
        private NetworkObject networkObject;

        private CharacterSpriteManager characterSpriteManager;

        private AbilityBase[] abilities = new AbilityBase[0];

        private void Awake()
        {
            nPCInputManager = GetComponent<NPCInputManager>();

            abilities = GetComponentsInChildren<AbilityBase>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            SetInputSource();
            foreach (var ability in abilities)
                ability.Init(this, controllerInput);
        }

        private void SetInputSource()
        {
            if (IsOwner)
            {
                if (IsLocalPlayer)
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

            targetVelocity = move * maxSpeed;

            foreach(var ability in abilities)
                ability.UpdateAbility();
        }
    }
}

