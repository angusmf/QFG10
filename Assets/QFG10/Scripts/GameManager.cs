/*using QFG10.Network;
using QFG10.Simulation.Characters;
using UnityEngine;

namespace QFG10
{
    public class GameManager : MonoBehaviour
    {
        public CharacterManager CharacterManager { get; private set; }
        private ServerBootstrap serverBootstrap;

        public bool IsServer => serverBootstrap != null;

        public static GameManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }
            Instance = this;

            serverBootstrap = GameObject.FindAnyObjectByType<ServerBootstrap>();
            CharacterManager = new();
        }
    }
}
*/