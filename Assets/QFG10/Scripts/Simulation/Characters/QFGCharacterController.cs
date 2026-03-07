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
        private List<AbilityBase> abilities;

        public Action<bool> ActionFlip;

        public ICharacterInput ControllerInput { get; private set; }

        private RelationshipParticipant relationshipParticipant;

        public bool playerControllable { get; set; }

        private void Awake()
        {
            ControllerInput = isServer
                ? new NpcInput()
                : PlayerCharacterInput.Instance;

            abilities = GetComponentsInChildren<AbilityBase>().ToList();
            relationshipParticipant = GetComponent<RelationshipParticipant>();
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