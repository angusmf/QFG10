using UnityEngine;

namespace QFG10.Simulation
{
    public class ProximityComponent : MonoBehaviour
    {
        [SerializeField] private float interactionRange = 5f;

        public bool IsInRange(Vector2 position)
        {
            return Vector2.Distance(transform.position, position) <= interactionRange;
        }

        public void SetRange(float range)
        {
            interactionRange = range;
        }
    }
}