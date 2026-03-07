using System;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    [RequireComponent(typeof(AbilityFlipNetwork))]
    public class AbilityFlip : AbilityBase
    {
        private AbilityFlipNetwork network;

        public event Action<bool> OnFlipped;

        private void Start()
        {
            network = GetComponent<AbilityFlipNetwork>();
        }

        public override void UpdateAbility()
        {
            if (Mathf.Abs(controller.ControllerInput.Movement.x) > .01f)
            {
                bool flipped = controller.ControllerInput.Movement.x < 0;
                network.SetFlipped(flipped);
                OnFlipped?.Invoke(flipped);
            }
        }
    }
}