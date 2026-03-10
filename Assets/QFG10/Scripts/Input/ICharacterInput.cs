using UnityEngine;

namespace QFG10.Input
{
    public interface ICharacterInput
    {
        Vector2 Movement { get; set; }
        bool JumpWasPressed { get; set; }
        bool JumpIsHeld { get; set; }
        bool JumpWasReleased { get; set; }
    }
}