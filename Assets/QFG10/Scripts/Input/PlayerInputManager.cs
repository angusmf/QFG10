using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace QFG10.Input
{
    // No networking changes needed — PlayerInputManager is a pure local input reader.
    // Removed unused `using System.Drawing` and `using QFG10.Simulation.Characters`.
    public class PlayerInputManager : BaseInputManager
    {
        public static PlayerInputManager Instance { get; private set; }

        public PlayerInput PlayerInput => playerInput;
        private PlayerInput playerInput;

        private InputAction _moveAction;
        private InputAction _jumpAction;

        public Action<GameObject> ActionClickGameObject;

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

            _movement = _moveAction.ReadValue<Vector2>();
            _jumpWasPressed = _jumpAction.WasPressedThisFrame();
            _jumpIsHeld = _jumpAction.IsPressed();
            _jumpWasReleased = _jumpAction.WasReleasedThisFrame();
        }
    }
}
