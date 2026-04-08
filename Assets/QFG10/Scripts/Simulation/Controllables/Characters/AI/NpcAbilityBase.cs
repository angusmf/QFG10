using QFG10.Input;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    /// <summary>
    /// Base class for AI-driven abilities. These abilities only run when the
    /// character is not player-controlled. They receive NpcInput and drive it
    /// directly to produce character behavior.
    /// </summary>
    [RequireComponent(typeof(AbilityTickerComponent))]
    public abstract class NpcAbilityBase : AbilityBase
    {
        protected NpcInput NpcInput => ticker.ControllerInput as NpcInput;

    }
}