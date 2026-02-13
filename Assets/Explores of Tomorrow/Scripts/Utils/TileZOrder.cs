using UnityEngine;

namespace Explores_of_Tomorrow.Utils
{
    public class TileZOrder : MonoBehaviour
    {
        [Range(0, 2)]
        [SerializeField]
        private int offset = 0;

        private SpriteRenderer Renderer { get; set; }

        private void Awake()
        {
            Renderer = GetComponent<SpriteRenderer>();
            if (!Renderer)
                return;
            UpdateZOrder();
        }

        public void UpdateZOrder()
        {
            Renderer.sortingOrder = -(int) (transform.position.y * 2) + offset;
        }
    }
}