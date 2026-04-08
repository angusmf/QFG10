using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    [RequireComponent(typeof(AbilityFlipNetwork))]
    public class AbilityFlip : AbilityBase
    {
        private AbilityFlipNetwork network;

        public bool Flipped => flipped;
        private bool flipped;

        private void Start()
        {
            network = GetComponent<AbilityFlipNetwork>();
        }

        public override void UpdateAbility()
        {
            if (Mathf.Abs(ControllerInput.Movement.x) > .01f)
            {
                flipped = ControllerInput.Movement.x < 0;
                if (network != null)
                    network.SetFlipped(flipped);
            }
        }
    }
}