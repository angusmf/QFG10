using System;
using UnityEngine;

namespace QFG10.Input
{
    public class NPCInputManager : MonoBehaviour, IControllerInput
    {
        public Vector2 Movement => _movement;

        //public bool JumpWasPressed { get
        //    { if (_jumpWasPressed)
        //        {
        //            _jumpWasPressed = false;
        //            return true;
        //        }
        //        return false;
        //    }
        //}

        public bool JumpWasPressed => _jumpWasPressed;

        public bool JumpIsHeld => _jumpIsHeld;

        public bool JumpWasReleased => _jumpWasReleased;

        //public bool JumpWasReleased
        //{
        //    get
        //    {
        //        if (_jumpWasReleased)
        //        {
        //            _jumpWasReleased = false;
        //            return true;
        //        }
        //        return false;
        //    }
        //}

        private Vector2 _movement;
        private bool _jumpWasPressed;
        private bool _jumpWasReleased;
        private bool _jumpIsHeld;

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
