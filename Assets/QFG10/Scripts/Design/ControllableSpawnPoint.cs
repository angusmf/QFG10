using Mirror;
using UnityEngine;

namespace QFG10.Simulation
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class ControllableSpawnPoint : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;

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
            NetworkServer.Spawn(spawned);
            Destroy(gameObject);
        }
    }
}