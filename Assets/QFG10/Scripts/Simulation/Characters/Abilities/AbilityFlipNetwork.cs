using Mirror;
using System;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityFlipNetwork : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnFlippedChanged))]
        private bool flipped;

        public event Action<bool> OnFlipped;

        // Apply initial synced state when a late-joining client spawns this object
        public override void OnStartClient()
        {
            OnFlipped?.Invoke(flipped);
        }

        // Called by AbilityFlip on the owning client or server
        public void SetFlipped(bool value)
        {
            if (isServer)
            {
                flipped = value;
                OnFlipped?.Invoke(value); // SyncVar hook does not fire on server
            }
            else
            {
                OnFlipped?.Invoke(value); // immediate local feedback on owning client
                CmdSetFlipped(value);
            }
        }

        [Command]
        private void CmdSetFlipped(bool value)
        {
            flipped = value;
            OnFlipped?.Invoke(value); // SyncVar hook does not fire on server
        }

        private void OnFlippedChanged(bool oldValue, bool newValue)
        {
            // Fires on non-owning clients via SyncVar
            OnFlipped?.Invoke(newValue);
        }
    }
}