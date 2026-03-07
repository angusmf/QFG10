using UnityEngine;

namespace QFG10.Input
{
    public class NpcInput : ICharacterInput
    {
        public Vector2 Movement { get; set; }
        public bool JumpWasPressed { get; set; }
        public bool JumpIsHeld { get; set; }
        public bool JumpWasReleased { get; set; }

        public void SetMovement(Vector2 movement) => Movement = movement;
        public void SetJumpPressed() => JumpWasPressed = true;
        public void SetJumpHeld() => JumpIsHeld = true;
        public void SetJumpReleased() => JumpWasReleased = true;
    }
}