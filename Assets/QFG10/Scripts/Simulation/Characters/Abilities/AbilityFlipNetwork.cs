using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    // Companion NetworkBehaviour for AbilityFlip.
    // Owns the networked flip state so AbilityFlip can stay a pure MonoBehaviour.
    // Attach to the same GameObject as AbilityFlip and QFGCharacterController.
    public class AbilityFlipNetwork : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnFlippedChanged))]
        private bool flipped;

        private QFGCharacterController controller;

        private void Awake()
        {
            // Get directly — no need to wait for AbilityFlip.Init()
            controller = GetComponentInParent<QFGCharacterController>();
        }

        // Apply initial synced state when a late-joining client spawns this object
        public override void OnStartClient()
        {
            controller?.FlipCharacter(flipped);
        }

        // Called by AbilityFlip on the owning client or server
        public void SetFlipped(bool value)
        {
            if (isServer)
                flipped = value;         // SyncVars must be set on server; NPC brains run here
            else
                CmdSetFlipped(value);    // Player-owned clients send up to server
        }

        [Command]
        private void CmdSetFlipped(bool value)
        {
            flipped = value;
            // Hook fires automatically on all clients via SyncVar
        }

        private void OnFlippedChanged(bool oldValue, bool newValue)
        {
            controller?.FlipCharacter(newValue);
        }
    }
}
