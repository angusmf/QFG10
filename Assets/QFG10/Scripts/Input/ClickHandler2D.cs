using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.InputSystem;


namespace QFG10.Input
{
    [RequireComponent(typeof(PlayerInputManager))]
    public class ClickHandler2D : MonoBehaviour
    {
        [SerializeField] private Camera cam;

        [SerializeField]
        private LayerMask layerMask = ~0;

        [SerializeField]
        private PlayerInputManager playerInputManager;

        private InputAction click;

        private async void Awake()
        {
            if (cam == null)
            {
                cam = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
                if (cam == null)
                    Debug.LogException(new MissingReferenceException("Camera is mising"));
            }

            if (playerInputManager == null)
            {
                playerInputManager = GetComponent<PlayerInputManager>();
                if (playerInputManager == null)
                    Debug.LogException(new MissingReferenceException($"{typeof(PlayerInputManager)} is mising"));
                if (playerInputManager.PlayerInput == null)
                    Debug.LogException(new MissingReferenceException($"{typeof(PlayerInput)} is mising"));
            }

            if (layerMask == ~0)
                layerMask = LayerMask.GetMask("Character", "Interactable");

            await UniTask.WaitUntil(() => playerInputManager != null);

            click = playerInputManager.PlayerInput.actions["click"];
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
            if (!context.performed || cam == null)
                return;

            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);

            Collider2D col = Physics2D.OverlapPoint(worldPos, layerMask);

            if (col != null)
            {
                Debug.Log("Clicked: " + col.gameObject.name);
                playerInputManager.ActionClickGameObject(col.gameObject);
            }
        }
    }
}