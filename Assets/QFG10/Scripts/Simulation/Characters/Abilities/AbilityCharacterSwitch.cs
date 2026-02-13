using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityCharacterSwitch : AbilityBase
    {
        public override void UpdateAbility()
        {
            base.UpdateAbility();

            GetClick();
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

                    if (hit.collider != null)
                    {
                        Debug.Log("Clicked on " + hit.collider.gameObject.name);
                    }
                }
            }
        }
    }
}
