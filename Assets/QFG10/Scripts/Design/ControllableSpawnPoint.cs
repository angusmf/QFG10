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
        [SerializeField] private bool solid;

        private void OnValidate()
        {
            var spriteRenderer = this.FindComponent<SpriteRenderer>();
            if (prefab != null)
            {
                var prefabSprite = prefab.FindComponent<SpriteRenderer>();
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
            spawned.transform.localScale = transform.localScale;

            var runtimeId = spawned.FindComponent<RuntimeStableId>();
            if (runtimeId != null)
                runtimeId.Initialize(prefabKey);

            var controllable = spawned.GetComponent<IControllable>();
            if (controllable != null)
                controllable.playerControllable = true;

            var nameNetwork = spawned.FindComponent<CharacterNameNetwork>();
            if (nameNetwork != null)
            {
                string name = !string.IsNullOrEmpty(overrideName)
                    ? overrideName
                    : nameGenerator != null
                        ? nameGenerator.GenerateName()
                        : "Unnamed";
                nameNetwork.SetName(name);
            }

            var controllableCollision = spawned.FindComponent<ControllableCollisionComponent>();
            if (controllableCollision != null)
                controllableCollision.SetSolid(solid);

            NetworkServer.Spawn(spawned);
            Destroy(gameObject);
        }
    }
}