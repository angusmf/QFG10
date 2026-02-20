using QFG10.Simulation.Characters.Abilities;
using QFG10.Graphics;
using Unity.Netcode;
using UnityEngine;
using Cysharp.Threading;
using Cysharp.Threading.Tasks;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityFlip : AbilityBase
    {
        private NetworkVariable<bool> flipped = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        public async override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            await UniTask.WaitUntil(() => controller != null);
            var characterSpriteManager = controller.GetComponentInChildren<CharacterSpriteManager>();
            flipped.OnValueChanged += OnFlipped;
            OnFlipped(false, flipped.Value);
        }

        private void OnFlipped(bool prevVal, bool newVal)
            => controller.FlipCharacter(newVal);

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