using QFG10.Simulation.Characters.Abilities;
using Unity.Netcode;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityFlip : AbilityBase
    {
        private NetworkVariable<bool> flipped = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            flipped.OnValueChanged += controller.GetComponentInChildren<CharacterSpriteManager>().OnFlipped;
        }

        public override void UpdateAbility()
        {
            base.UpdateAbility();
            FlipCharacter(controllerInput.Movement);
        }

        private void FlipCharacter(Vector2 move)
        {
            if (Mathf.Abs(move.x) > .01f)
            {
                flipped.Value = move.x < 0;
            }
        }
    }
}