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
        private PlayerInput playerInput;

        private InputAction click;
        private bool isClientRunning = false;

        private async void Awake()
        {
            if (cam == null)
            {
                cam = GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
                if (cam == null)
                    Debug.LogException(new MissingReferenceException("Camera is mising"));
            }

            playerInput = GetComponent<PlayerInput>();

            if (layerMask == ~0)
                layerMask = LayerMask.GetMask("Character", "Interactable");

            await UniTask.WaitUntil(() => playerInput != null);

            click = playerInput.actions["click"];
            click.Enable();
            click.performed += HandleClick;

            SubscribeToClientStarted().Forget();
        }

        private async UniTask SubscribeToClientStarted()
        {
            await UniTask.WaitWhile(()=> ClientManager.Instance == null); 
                ClientManager.Instance.ClientStarted += () => isClientRunning = true;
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
            if (!isClientRunning) return;
            if (!context.performed || cam == null)
                return;

            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);

            Collider2D col = Physics2D.OverlapPoint(worldPos, layerMask);

            if (col != null)
            {
                Debug.Log("Clicked: " + col.gameObject.name);
                //playerInput.ActionClickGameObject(col.gameObject);
            }
        }
    }
}