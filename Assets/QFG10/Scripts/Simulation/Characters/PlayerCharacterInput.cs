using UnityEngine;
using UnityEngine.InputSystem;

namespace QFG10.Input
{
    public class PlayerCharacterInput : MonoBehaviour, ICharacterInput
    {
        private InputAction _moveAction;
        private InputAction _jumpAction;
        private PlayerInput playerInput;

        public Vector2 Movement { get; set; }
        public bool JumpWasPressed { get; set; }
        public bool JumpWasReleased { get; set; }
        public bool JumpIsHeld { get; set; }
        public static PlayerCharacterInput Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            playerInput = GetComponent<PlayerInput>();
            _moveAction = playerInput.actions["Move"];
            _jumpAction = playerInput.actions["Jump"];
        }
        private void Update()
        {
            Movement = _moveAction.ReadValue<Vector2>();
            JumpWasPressed = _jumpAction.WasPressedThisFrame();
            JumpWasReleased = _jumpAction.WasReleasedThisFrame();
        }
    }
}