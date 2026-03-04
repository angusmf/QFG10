using UnityEngine;

namespace QFG10.Input
{
    // No changes needed — this class has no networking concerns.
    public abstract class BaseInputManager : MonoBehaviour
    {
        public Vector2 Movement => _movement;
        public bool JumpWasPressed => _jumpWasPressed;
        public bool JumpIsHeld => _jumpIsHeld;
        public bool JumpWasReleased => _jumpWasReleased;

        protected Vector2 _movement;
        protected bool _jumpWasPressed;
        protected bool _jumpIsHeld;
        protected bool _jumpWasReleased;
    }
}
