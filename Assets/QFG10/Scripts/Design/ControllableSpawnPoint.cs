using Mirror;
using QFG10.Persistence;
using QFG10.Simulation.Characters;
using UnityEngine;

namespace QFG10.Simulation
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class ControllableSpawnPoint : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private string prefabKey;
        [SerializeField] private NameGeneratorBase nameGenerator;
        [SerializeField] private string overrideName;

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

            var controllable = spawned.GetComponent<IControllable>();
            if (controllable != null)
                controllable.playerControllable = true;

            var nameNetwork = spawned.GetComponentInChildren<CharacterNameNetwork>();
            if (nameNetwork != null)
            {
                string name = !string.IsNullOrEmpty(overrideName)
                    ? overrideName
                    : nameGenerator != null
                        ? nameGenerator.GenerateName()
                        : "Unnamed";
                Debug.Log($"name: {name}");
                nameNetwork.SetName(name);
            }

            NetworkServer.Spawn(spawned);
            Destroy(gameObject);
        }
    }
}