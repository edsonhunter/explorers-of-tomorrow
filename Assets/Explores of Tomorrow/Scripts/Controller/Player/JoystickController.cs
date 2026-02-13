using UnityEngine;

namespace Explores_of_Tomorrow.Controller.Player
{
    public class JoystickController : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _outerCircle = null;
        private RectTransform OuterCircle => _outerCircle;

        [SerializeField]
        private RectTransform _innerCircle = null;
        private RectTransform InnerCircle => _innerCircle;

        [SerializeField]
        private ButtonController _joystickButton = null;
        private ButtonController JoystickButton => _joystickButton;

        private Vector2 PointA { get; set; }
        private Vector2 PointB { get; set; }

        private bool ReceivingInput { get; set; }

        public delegate void MoveHandler();
        public event MoveHandler OnMove;
        
        private void Start()
        {
            PointA = new Vector3(OuterCircle.localPosition.x, OuterCircle.localPosition.y, Camera.main.transform.position.z);
        }

        private void Update()
        {
            if (Input.GetMouseButton(0))
            {
                if (!JoystickButton.Pressed)
                    return;

                var inputPos = new Vector3(Input.mousePosition.x - 100, Input.mousePosition.y - 100, Camera.main.transform.position.z);
                ReceivingInput = true;
                PointB = inputPos;
                OnMove?.Invoke();
                return;
            }

            if (Input.GetMouseButtonUp(0))
            {
                InnerCircle.anchoredPosition = Vector2.zero;
                ReceivingInput = false;                
            }
        }

        public Vector2 Direction()
        {
            if (!ReceivingInput)
                return Vector2.zero;

            var offset = ReceivingInput ? PointB - PointA : Vector2.zero;
            var direction = Vector2.ClampMagnitude(offset, 1.0f);

            InnerCircle.transform.localPosition = new Vector2
            (
                Mathf.Clamp(PointA.x + offset.x, PointA.x - OuterCircle.rect.width / 2, PointA.x + OuterCircle.rect.width / 2),
                Mathf.Clamp(PointA.y + offset.y, PointA.y - OuterCircle.rect.height / 2, PointA.y + OuterCircle.rect.height / 2)
            );

            return direction;
        }
    }
}