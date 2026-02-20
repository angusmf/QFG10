using QFG10.Simulation;
using System;
using UnityEngine;

namespace QFG10.Input
{
    public class NPCInputManager : BaseInputManager
    {
        private void LateUpdate()
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            _jumpWasPressed = false;
            _jumpWasReleased = false;
            _jumpIsHeld = false;
            _movement = Vector2.zero;
        }

        public Vector2 Move(Vector2 movement) => _movement = movement;
        public void PressJump() => _jumpWasPressed = true;
        public void HoldJump(bool hold) => _jumpIsHeld = hold;
        public void ReleaseJump() => _jumpWasReleased = true;

    }
}
