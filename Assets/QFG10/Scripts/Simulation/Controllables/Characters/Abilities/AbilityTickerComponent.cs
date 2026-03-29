using System.Collections.Generic;
using System.Linq;
using Mirror;
using QFG10.Input;
using QFG10.Simulation.Characters.Abilities;
using UnityEngine;

namespace QFG10.Simulation
{
    public class AbilityTickerComponent : NetworkBehaviour
    {
        private KinematicBody body;
        private List<AbilityBase> abilities;

        public ICharacterInput ControllerInput { get; private set; }
        private NpcInput _npcInput;

        private void Awake()
        {
            body = this.FindComponent<KinematicBody>();
            abilities = GetComponents<AbilityBase>().ToList();
        }

        private void Update()
        {
            if (!body.IsAuthority) return;
            if (abilities == null) return;

            if (isOwned)
                ControllerInput = PlayerCharacterInput.Instance;
            else
                ControllerInput ??= _npcInput ??= new NpcInput();

            foreach (var ability in abilities)
                ability.UpdateAbility();
        }
    }
}