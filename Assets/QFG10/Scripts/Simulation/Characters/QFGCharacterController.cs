using Cysharp.Threading.Tasks;
using Mirror;
using QFG10.Input;
using QFG10.Simulation.Characters.Abilities;
using QFG10.Simulation.Characters.Relationships;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public class QFGCharacterController : KinematicPhysicsObject
    {

        [SerializeField]
        private NPCInputManager npcInputManager;

        // Set server-side during possession. Tells the owning client to use
        // PlayerInputManager instead of NPCInputManager for this (non-player) object.
        [SyncVar(hook = nameof(OnPlayerControlledChanged))]
        private bool isPlayerControlled = false;

        private List<AbilityBase> abilities;

        public Action<bool> ActionFlip;

        public BaseInputManager ControllerInput
        {
            get;
            private set;
        }

        private RelationshipParticipant relationshipParticipant;

        public override void OnStartAuthority()
        {
            if (isLocalPlayer)
                WaitForInputThenInit().Forget();
        }

        private async UniTaskVoid WaitForInputThenInit()
        {
            await UniTask.WaitUntil(() => PlayerInputManager.Instance != null);
            isPlayerControlled = true;
            SetInputSource();
        }

        private void Awake()
        {
            if (npcInputManager == null) npcInputManager = GetComponent<NPCInputManager>();
            ControllerInput = npcInputManager; // safe default before any network callbacks
            abilities = GetComponentsInChildren<AbilityBase>().ToList();
            relationshipParticipant = GetComponent<RelationshipParticipant>(); // null if not present
        }

        // --- Possession API (called by server-side possession logic) ---

        // Call this from your PossessionManager (server-side) to switch this character
        // between player and NPC input without transferring authority.
        [Server]
        public void SetPlayerControlled(bool controlled)
        {
            isPlayerControlled = controlled;
            SetInputSource(); // server updates immediately
        }

        public void OnPlayerControlledChanged(bool oldValue, bool newValue)
        {
            isPlayerControlled = newValue;
        }

        private void SetInputSource()
        {
            if (isPlayerControlled)
            {
                npcInputManager.enabled = false;
                ControllerInput = PlayerInputManager.Instance;
            }
            else
            {
                npcInputManager.enabled = true;
                ControllerInput = npcInputManager;
            }
        }

        protected override void DoUpdate()
        {
            if (abilities == null) return;
            if (relationshipParticipant != null && relationshipParticipant.CurrentHost != null) return;
            foreach (var ability in abilities)
                ability.UpdateAbility();
        }

        public void FlipCharacter(bool flipped)
        {
            ActionFlip?.Invoke(flipped);
        }
    }
}
