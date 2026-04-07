using UnityEngine;

namespace QFG10.Input
{
    public class NpcInput : ICharacterInput
    {
        private GameObject go;

        public Vector2 Movement { get; set; }
        public bool JumpWasPressed { get; set; }
        public bool JumpIsHeld { get; set; }
        public bool JumpWasReleased { get; set; }

        public void SetMovement(Vector2 movement) => Movement = movement;
        public void SetJumpPressed() => JumpWasPressed = true;
        public void SetJumpHeld() => JumpIsHeld = true;
        public void SetJumpReleased() => JumpWasReleased = true;

        public NpcInput(GameObject go)
        {
            this.go = go;
        }

        /// <summary>
        /// Clears momentary inputs after they have been read by all abilities.
        /// Movement is continuous and is not cleared.
        /// </summary>
        public void Clear()
        {
            Debug.Log($"name:{go.transform.root.name} f:{Time.frameCount} 5 NpcInput Clear JumpWasPressed:{JumpWasPressed}");
            JumpWasPressed = false;
            JumpIsHeld = false;
            JumpWasReleased = false;
        }
    }
}