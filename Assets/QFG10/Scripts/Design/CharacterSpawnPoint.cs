using UnityEngine;

public class CharacterSpawnPoint : MonoBehaviour
{
    public GameObject prefab;

    private void OnValidate()
    {
        if (prefab == null) return;

        var sourceSpriteRenderer = prefab.GetComponentInChildren<SpriteRenderer>();
        if (sourceSpriteRenderer == null) return;

        // Add a SpriteRenderer to this object if it doesn't have one
        var sr = GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = gameObject.AddComponent<SpriteRenderer>();

        sr.sprite = sourceSpriteRenderer.sprite;
        sr.color = new Color(1f, 1f, 1f, 0.4f); // semi-transparent so it reads as a placeholder
    }
}