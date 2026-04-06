using UnityEngine;

namespace QFG10.Simulation.Carrying
{
    public class CarrySelectionVisual : MonoBehaviour
    {
        private static readonly Color SelectedColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

        private SpriteRenderer spriteRenderer;
        private Color originalColor;

        private void Awake()
        {
            spriteRenderer = this.FindComponent<SpriteRenderer>();
            if (spriteRenderer != null)
                originalColor = spriteRenderer.color;
        }

        public void SetSelected(bool selected)
        {
            if (spriteRenderer == null) return;
            spriteRenderer.color = selected ? SelectedColor : originalColor;
        }
    }
}