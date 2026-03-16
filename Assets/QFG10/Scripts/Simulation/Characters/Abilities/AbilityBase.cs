using QFG10.Input;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    [RequireComponent(typeof(AbilityTickerComponent))]
    public abstract class AbilityBase : MonoBehaviour
    {
        protected KinematicBody body;
        protected ICharacterInput ControllerInput => ticker.ControllerInput;

        private AbilityTickerComponent ticker;

        private void Awake()
        {
            body = GetComponentInParent<KinematicBody>();
            ticker = GetComponentInParent<AbilityTickerComponent>();
        }

        public virtual void UpdateAbility() { }
    }
}