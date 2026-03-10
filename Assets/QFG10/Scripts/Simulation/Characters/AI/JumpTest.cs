using UnityEngine;
using Cysharp.Threading.Tasks;
using QFG10.Simulation.Characters;

namespace QFG10.Input {
    public class JumpTest : MonoBehaviour
    {

        private NpcInput input;

        private void Awake()
        {
            input = GetComponent<NpcInput>();
        }

        private async void Update()
        {
            input.SetJumpPressed();
            await UniTask.Delay(100);
        }
    }
}