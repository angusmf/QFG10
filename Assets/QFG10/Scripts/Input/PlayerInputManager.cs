using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace QFG10.Input
{
    public interface IControllerInput
    {
        public Vector2 Movement { get; }
        public bool JumpWasPressed { get; }
        public bool JumpIsHeld { get; }
        public bool JumpWasReleased { get; }
    }

    public class PlayerInputManager : MonoBehaviour, IControllerInput
    {
        
        public static PlayerInputManager Instance { get; private set; }
        
        public static PlayerInput PlayerInput;

        public Vector2 Movement => _movement;
        public bool JumpWasPressed => _jumpWasPressed;
        public bool JumpIsHeld => _jumpIsHeld;
        public bool JumpWasReleased => _jumpWasReleased;

        private InputAction _moveAction;
        private InputAction _jumpAction;

        private Vector2 _movement;
        private bool _jumpWasPressed;
        private bool _jumpIsHeld;
        private bool _jumpWasReleased;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            { 
                Destroy(this.gameObject);
                return;
            }
            Instance = this;

            PlayerInput = GetComponent<PlayerInput>();

            _moveAction = PlayerInput.actions["Move"];
            _jumpAction = PlayerInput.actions["Jump"];
        }

        private void Update()
        {
            {
                _movement = _moveAction.ReadValue<Vector2>();

                _jumpWasPressed = _jumpAction.WasPressedThisFrame();
                _jumpIsHeld = _jumpAction.IsPressed();
                _jumpWasReleased = _jumpAction.WasReleasedThisFrame();
            }
        }

    }
}

