using QFG10.Simulation.Characters;
using System;
using System.Drawing;
using UnityEngine;
using UnityEngine.InputSystem;

namespace QFG10.Input
{

    public class PlayerInputManager : BaseInputManager
    {        
        public static PlayerInputManager Instance { get; private set; }

        public PlayerInput PlayerInput => playerInput;
        private PlayerInput playerInput;

        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputAction _click;


        public Action<GameObject> ActionClickGameObject;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            Instance = this;


            playerInput = GetComponent<PlayerInput>();

            _moveAction = playerInput.actions["Move"];
            _jumpAction = playerInput.actions["Jump"];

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

