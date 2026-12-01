using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Common
{
    /// <summary>
    /// Computes sprite sorting order from vertical world position.
    /// </summary>
    public class TileZOrder : MonoBehaviour
    {
        [Range(0, 2)]
        [SerializeField]
        private int offset = 0;

        private SpriteRenderer Renderer { get; set; }

        private void Awake()
        {
            Renderer = GetComponent<SpriteRenderer>();
            if (Renderer == null)
            {
                return;
            }

            UpdateZOrder();
        }

        public void UpdateZOrder()
        {
            if (Renderer == null)
            {
                return;
            }

            Renderer.sortingOrder = Mathf.RoundToInt(-transform.position.y * 2f) + offset;
        }
    }
}
