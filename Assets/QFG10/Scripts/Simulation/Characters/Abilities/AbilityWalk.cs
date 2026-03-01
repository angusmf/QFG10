using UnityEngine;

namespace QFG10.Simulation.Characters.Abilities
{
    public class AbilityWalk : AbilityBase
    {
        public float maxSpeed = 4;
        public override void UpdateAbility()
        {
            base.UpdateAbility();
            controller.SetTargetVelocity(controllerInput.Movement * maxSpeed);
            //if(controller.IsOwner)
            //{
            //    Debug.Log($"HasAuthority:{HasAuthority}");
            //}
            //else
            //{
            //    Debug.Log("Not owner");
            //}

        }
    }
}