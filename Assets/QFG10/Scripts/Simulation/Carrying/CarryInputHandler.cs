using Mirror;
using QFG10.Input;
using QFG10.Network;
using QFG10.Simulation;
using QFG10.Simulation.Carrying;
using UnityEngine;

namespace QFG10.Input
{
    public class CarryInputHandler : MonoBehaviour
    {
        private enum CarryState { Idle, ItemSelected }

        private CarryState _state = CarryState.Idle;
        private NetworkIdentity _selectedItem;
        private AbilityTickerComponent _ticker;
        private CarryNetworkHandler _networkHandler;

        private void Start()
        {
            var clickHandler = FindFirstObjectByType<ClickHandler2D>();
            if (clickHandler != null)
                clickHandler.OnClickedObject += HandleClick;

            _networkHandler = FindFirstObjectByType<CarryNetworkHandler>(FindObjectsInactive.Include);
        }

        private void OnDestroy()
        {
            var clickHandler = FindFirstObjectByType<ClickHandler2D>();
            if (clickHandler != null)
                clickHandler.OnClickedObject -= HandleClick;
        }

        private void Update()
        {
            if (_state != CarryState.ItemSelected) return;

            var input = PlayerCharacterInput.Instance;
            if (input == null) return;

            var movement = input.Movement;

            if (movement.y > 0.5f)
            {
                // Press up — attempt pickup
                _networkHandler.CmdPickup(_selectedItem);
                ExitItemSelected();
            }
            else if (movement.y < -0.5f)
            {
                // Press down — drop
                _networkHandler.CmdDrop(_selectedItem);
                ExitItemSelected();
            }
        }

        private void HandleClick(GameObject clicked)
        {
            if (!clicked.TryGetComponent<NetworkIdentity>(out var identity)) return;

            if (_state == CarryState.Idle)
            {
                var carriable = identity.FindComponent<CarriableComponent>();
                if (carriable == null) return;

                var localPlayer = NetworkClient.localPlayer?.FindComponent<QFGNetworkPlayer>();
                if (localPlayer == null) return;

                var controlled = localPlayer.controlledCharacter;
                if (controlled == null) return;

                var carrier = controlled.FindComponent<CarrierComponent>();
                if (carrier == null) return;

                _selectedItem = identity;
                _state = CarryState.ItemSelected;
                FreezeTicker(controlled);
                SetSelectionVisual(_selectedItem, true);
            }
            else if (_state == CarryState.ItemSelected)
            {
                // Click the selected item again — cancel
                if (identity == _selectedItem)
                {
                    Cancel();
                    return;
                }

                // Click another carriable — switch selection
                var carriable = identity.FindComponent<CarriableComponent>();
                if (carriable != null)
                {
                    SetSelectionVisual(_selectedItem, false);
                    _selectedItem = identity;
                    SetSelectionVisual(_selectedItem, true);
                    return;
                }

                // Click a character — attempt transfer
                var controllable = identity.FindComponent<IControllable>();
                if (controllable != null)
                {
                    _networkHandler.CmdAttemptTransfer(_selectedItem, identity);
                    ExitItemSelected();
                    return;
                }

                // Click terrain or non-interactive object — cancel
                Cancel();
            }
        }

        private void FreezeTicker(NetworkIdentity controlled)
        {
            _ticker = controlled.FindComponent<AbilityTickerComponent>();
            _ticker?.Freeze();
        }

        private void SetSelectionVisual(NetworkIdentity item, bool selected)
        {
            if (item == null) return;
            item.FindComponent<CarrySelectionVisual>()?.SetSelected(selected);
        }

        private void ExitItemSelected()
        {
            SetSelectionVisual(_selectedItem, false);
            _ticker?.Unfreeze();
            _ticker = null;
            _selectedItem = null;
            _state = CarryState.Idle;
        }

        private void Cancel()
        {
            ExitItemSelected();
        }
    }
}