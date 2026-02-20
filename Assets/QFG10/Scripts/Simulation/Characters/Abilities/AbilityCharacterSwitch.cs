using QFG10.Input;
using System;
using Unity.Netcode;
using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityCharacterSwitch : AbilityBase
    {
        private Collider2D thisCollider;
        public override void UpdateAbility()
        {
            base.UpdateAbility();

            GetClick();
        }

        public override void Init(QFGCharacterController controller, BaseInputManager controllerInput)
        {
            base.Init(controller, controllerInput);
            thisCollider = controller.GetComponent<Collider2D>();
        }

        private void GetClick()
        {
            {
                if (UnityEngine.Input.GetMouseButtonDown(0))
                {
                    // Convert mouse position to world space
                    Vector2 mousePosition = Camera.main.ScreenToWorldPoint(UnityEngine.Input.mousePosition);

                    // Perform 2D raycast
                    RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

                    if (hit.collider != null && hit.collider != thisCollider)
                    {
                        var qFGCharacter = hit.collider.GetComponent<QFGCharacterController>();
                        if (qFGCharacter != null && !qFGCharacter.IsOwner )
                        {
                            SwitchCharacterRpc(qFGCharacter.GetComponent<NetworkObject>());
                        }
                    }
                }
            }
        }

        [Rpc(SendTo.Server)]
        public void SwitchCharacterRpc(NetworkObjectReference qFGCharacter)
        {
            if (qFGCharacter.TryGet(out NetworkObject targetChar))
            {
                CharacterManager.SwitchChars(targetChar);
            }
            else
                Debug.LogError($"{typeof(AbilityCharacterSwitch)}.{nameof(SwitchCharacterRpc)} Try Get NetworkObject failed");
        }
    }
}
