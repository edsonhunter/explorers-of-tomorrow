using UnityEngine;
using UnityEngine.EventSystems;

namespace ExplorersOfTomorrow.Presentation.Input
{
    /// <summary>
    /// Tracks pointer pressed state on a UI control.
    /// </summary>
    public class ButtonController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public bool Pressed;

        private void Awake()
        {
            Pressed = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Pressed = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Pressed = false;
        }
    }
}
