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
        private NpcInput _frozenInput;
        private bool _frozen;

        private void Awake()
        {
            body = this.FindComponent<KinematicBody>();
            abilities = GetComponents<AbilityBase>().ToList();
        }

        public void Freeze()
        {
            _frozen = true;
            _frozenInput ??= new NpcInput();
            ControllerInput = _frozenInput;
        }

        public void Unfreeze()
        {
            _frozen = false;
        }

        private void Update()
        {
            if (!body.IsAuthority) return;
            if (abilities == null) return;

            if (!_frozen)
            {
                if (isOwned)
                    ControllerInput = PlayerCharacterInput.Instance;
                else
                    ControllerInput = _npcInput ??= new NpcInput();
            }

            foreach (var ability in abilities)
                ability.UpdateAbility();
        }
    }
}
