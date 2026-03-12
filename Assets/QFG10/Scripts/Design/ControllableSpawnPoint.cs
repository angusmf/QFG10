using Mirror;
using QFG10.Simulation.Characters;
using UnityEngine;
using QFG10.Persistence;

namespace QFG10.Simulation
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class ControllableSpawnPoint : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private string prefabKey;

        private void OnValidate()
        {
            var spriteRenderer = GetComponent<SpriteRenderer>();
            if (prefab != null)
            {
                var prefabSprite = prefab.GetComponentInChildren<SpriteRenderer>();
                if (prefabSprite != null)
                {
                    spriteRenderer.sprite = prefabSprite.sprite;
                    spriteRenderer.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                }
            }
        }

        public void Spawn()
        {
            var spawned = Instantiate(prefab, transform.position, transform.rotation);
            var runtimeId = spawned.GetComponent<RuntimeStableId>();
            if (runtimeId != null)
                runtimeId.Initialize(prefabKey);
            var controller = spawned.GetComponent<QFGCharacterController>();
            if (controller != null)
                controller.playerControllable = true;
            NetworkServer.Spawn(spawned);
            Destroy(gameObject);
        }
    }
}