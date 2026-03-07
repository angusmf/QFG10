using Mirror;
using UnityEngine;

namespace QFG10.Design
{
    public class SceneSpawner : NetworkBehaviour
    {
        public override void OnStartServer()
        {
            foreach (var spawnPoint in FindObjectsByType<CharacterSpawnPoint>(FindObjectsSortMode.None))
            {
                var instance = Instantiate(spawnPoint.prefab,
                                           spawnPoint.transform.position,
                                           spawnPoint.transform.rotation);
                NetworkServer.Spawn(instance);
                Destroy(spawnPoint.gameObject);
            }
        }

        public override void OnStartClient()
        {
            foreach (var spawnPoint in FindObjectsByType<CharacterSpawnPoint>(FindObjectsSortMode.None))
                Destroy(spawnPoint.gameObject);            
        }
    }
}