using UnityEngine;

namespace QFG10.Simulation
{
    [CreateAssetMenu(fileName = "QFGTagDefinition", menuName = "QFG10/Tag Definition")]
    public class QFGTagDefinition : ScriptableObject
    {
        [SerializeField] private string label;
        public string Label => label;
    }
}