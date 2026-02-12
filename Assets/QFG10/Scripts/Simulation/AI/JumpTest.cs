using UnityEngine;
using Cysharp.Threading.Tasks;

namespace QFG10.Input {
    public class JumpTest : MonoBehaviour
    {

        private NPCInputManager InputManager;

        private void Awake()
        {
            InputManager = GetComponent<NPCInputManager>();
        }

        private async void Update()
        {
            InputManager.PressJump();
            await UniTask.Delay(100);
        }
    }
}