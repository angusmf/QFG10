using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public abstract class NameGeneratorBase : ScriptableObject
    {
        public abstract string GenerateName();
    }
}