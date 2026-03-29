using QFG10.Input;
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

namespace QFG10.Input
{
    public class ClickHandler2D : MonoBehaviour
    {
        public static ClickHandler2D Instance { get; private set; }

        [SerializeField] private Camera cam;
        [SerializeField] private LayerMask layerMask = ~0;

        private InputAction click;
        private PlayerInput playerInput;

        public event Action<GameObject> OnClickedObject;

        private void Awake()
        {
            Instance = this;

            if (cam == null)
                cam = Camera.main;

            playerInput = GetComponent<PlayerInput>();

            if (layerMask == ~0)
                layerMask = LayerMask.GetMask("Controllable", "ControllableSolid", "Interactable", "Character");

            click = playerInput.actions["click"];
            click.Enable();
            click.performed += HandleClick;
        }

        private void OnDisable()
        {
            if (click != null)
            {
                click.performed -= HandleClick;
                click.Disable();
            }
        }

        private void HandleClick(InputAction.CallbackContext context)
        {
            if (cam == null) return;

            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);

            Collider2D col = Physics2D.OverlapPoint(worldPos, layerMask);
            if (col != null)
                OnClickedObject?.Invoke(col.gameObject);
        }
    }
}