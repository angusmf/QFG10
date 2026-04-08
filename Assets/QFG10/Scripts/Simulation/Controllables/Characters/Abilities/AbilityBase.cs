using QFG10.Input;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    [RequireComponent(typeof(AbilityTickerComponent))]
    public abstract class AbilityBase : MonoBehaviour
    {
        protected KinematicBody body;
        protected ICharacterInput ControllerInput => ticker.ControllerInput;

        protected AbilityTickerComponent ticker;

        private void Awake()
        {
            body = this.FindComponent<KinematicBody>();
            ticker = this.FindComponent<AbilityTickerComponent>();
        }

        public virtual void UpdateAbility() { }
    }
}