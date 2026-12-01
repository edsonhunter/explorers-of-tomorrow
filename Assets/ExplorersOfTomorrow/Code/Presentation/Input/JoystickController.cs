using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Input
{
    /// <summary>
    /// Virtual joystick input widget (scheduled for coordinate & multi-touch overhaul in Step 6).
    /// </summary>
    public class JoystickController : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _outerCircle = null;

        [SerializeField]
        private RectTransform _innerCircle = null;

        [SerializeField]
        private ButtonController _joystickButton = null;

        private Vector2 PointA { get; set; }
        private Vector2 PointB { get; set; }
        private bool ReceivingInput { get; set; }

        public delegate void MoveHandler();
        public event MoveHandler OnMove;

        private void Start()
        {
            if (_outerCircle != null && Camera.main != null)
            {
                PointA = new Vector3(_outerCircle.localPosition.x, _outerCircle.localPosition.y, Camera.main.transform.position.z);
            }
        }

        private void Update()
        {
            if (UnityEngine.Input.GetMouseButton(0))
            {
                if (_joystickButton == null || !_joystickButton.Pressed)
                {
                    return;
                }

                float z = Camera.main != null ? Camera.main.transform.position.z : 0f;
                var inputPos = new Vector3(UnityEngine.Input.mousePosition.x - 100f, UnityEngine.Input.mousePosition.y - 100f, z);
                ReceivingInput = true;
                PointB = inputPos;
                OnMove?.Invoke();
                return;
            }

            if (UnityEngine.Input.GetMouseButtonUp(0))
            {
                if (_innerCircle != null)
                {
                    _innerCircle.anchoredPosition = Vector2.zero;
                }

                ReceivingInput = false;
            }
        }

        public Vector2 Direction()
        {
            if (!ReceivingInput)
            {
                return Vector2.zero;
            }

            Vector2 offset = PointB - PointA;
            Vector2 direction = Vector2.ClampMagnitude(offset, 1.0f);

            if (_innerCircle != null && _outerCircle != null)
            {
                _innerCircle.transform.localPosition = new Vector2(
                    Mathf.Clamp(PointA.x + offset.x, PointA.x - _outerCircle.rect.width / 2f, PointA.x + _outerCircle.rect.width / 2f),
                    Mathf.Clamp(PointA.y + offset.y, PointA.y - _outerCircle.rect.height / 2f, PointA.y + _outerCircle.rect.height / 2f));
            }

            return direction;
        }
    }
}
