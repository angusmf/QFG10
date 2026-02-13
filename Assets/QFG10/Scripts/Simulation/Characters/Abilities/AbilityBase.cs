using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{

    public interface IAbility
    {
        public void UpdateAbility();
    }

    public class AbilityBase : MonoBehaviour, IAbility
    {
        public void UpdateAbility()
        {

        }
    }
}
