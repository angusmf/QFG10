using Mirror;
using UnityEngine;

namespace QFG10.Simulation
{
    public class ControllablesSpawner : NetworkBehaviour
    {
        public override void OnStartServer()
        {
            foreach (var spawnPoint in FindObjectsByType<ControllableSpawnPoint>(FindObjectsSortMode.None))
                spawnPoint.Spawn();
        }

        public override void OnStartClient()
        {
            foreach (var spawnPoint in FindObjectsByType<ControllableSpawnPoint>(FindObjectsSortMode.None))
                spawnPoint.gameObject.SetActive(false);
        }
    }
}