using QFG10.Graphics;
using QFG10.Input;
using QFG10.Simulation.Characters.Abilities;
using System;
using System.Collections.Generic;
using Unity.Netcode;
using System.Linq;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public class QFGCharacterController : KinematicPhysicsObject
    {

        private BaseInputManager controllerInput;
        private NPCInputManager nPCInputManager;
        private NetworkObject networkObject;
        private CharacterSpriteManager characterSpriteManager;
        private List<AbilityBase> abilities;

        public Action<bool> ActionFlip;

        private void Awake()
        {
            nPCInputManager = GetComponent<NPCInputManager>();
            controllerInput = nPCInputManager;
        }

        protected override void OnOwnershipChanged(ulong previous, ulong current)
        {
            SetInputSource(current == NetworkManager.Singleton.LocalClientId);
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            SetInputSource();

            InitAbilities();
        }

        private void InitAbilities()
        {
            abilities = GetComponentsInChildren<AbilityBase>().ToList();
            foreach (var ability in abilities)
                ability.Init(this, controllerInput);
        }

        private void SetInputSource()
        {
            nPCInputManager.enabled = true;
            controllerInput = nPCInputManager;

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

        private void SetInputSource(bool isMine)
        { 
            if (!IsOwner)
                Debug.LogWarning("IsOwner false");
            
            if (isMine)
            {
                Debug.LogWarning($"PLAYER INPUT - IsLocalPlayer:{IsLocalPlayer} - IsOwner:{IsOwner}");
                nPCInputManager.enabled = false;
                controllerInput = PlayerInputManager.Instance;
            }
            else
            {
                Debug.LogWarning($"NPC INPUT - IsLocalPlayer:{IsLocalPlayer} - IsOwner:{IsOwner}");
                nPCInputManager.enabled = true;
                controllerInput = nPCInputManager;
            }
        }

        protected override void DoUpdate()
        {
            foreach(var ability in abilities)
                ability.UpdateAbility();
        }

        public void FlipCharacter(bool flipped)
        {
            ActionFlip(flipped);
        }
          
    }
}
