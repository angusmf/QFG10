using System.Collections.Generic;
using System.Linq;
using QFG10.Input;
using QFG10.Simulation.Characters.Abilities;
using UnityEngine;

namespace QFG10.Simulation
{
    public class AbilityTickerComponent : MonoBehaviour
    {
        private KinematicBody body;
        private List<AbilityBase> abilities;

        public ICharacterInput ControllerInput { get; private set; }

        private void Awake()
        {
            body = GetComponentInParent<KinematicBody>();
            abilities = GetComponents<AbilityBase>().ToList();

            ControllerInput = body.isServer
                ? (ICharacterInput)new NpcInput()
                : PlayerCharacterInput.Instance;
        }

        private void Update()
        {
            if (!body.IsAuthority) return;
            if (abilities == null) return;
            foreach (var ability in abilities)
                ability.UpdateAbility();
        }
    }
}