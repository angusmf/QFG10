using QFG10.Input;
using Mirror;
using UnityEngine;

namespace QFG10.Simulation.Characters
{
    public class QFGNetworkPlayer : NetworkBehaviour
    {
        public override void OnStartLocalPlayer()
        {
            ClickHandler2D.Instance.OnClickedObject += HandleClickedObject;
        }

        private void OnDestroy()
        {
            if (ClickHandler2D.Instance != null)
                ClickHandler2D.Instance.OnClickedObject -= HandleClickedObject;
        }

        private void HandleClickedObject(GameObject clicked)
        {
            // click handling is routed through CharacterInteractionHandler
        }
    }
}