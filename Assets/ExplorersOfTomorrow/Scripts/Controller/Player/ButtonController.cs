using UnityEngine;
using UnityEngine.EventSystems;

namespace Explores_of_Tomorrow.Controller.Player
{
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