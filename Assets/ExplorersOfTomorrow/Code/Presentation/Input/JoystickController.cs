using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ExplorersOfTomorrow.Presentation.Input
{
    /// <summary>
    /// Resolution-independent, multi-touch-safe virtual joystick widget.
    /// </summary>
    public class JoystickController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private const int NoPointerId = int.MinValue;

        [SerializeField]
        private RectTransform _outerCircle = null;

        [SerializeField]
        private RectTransform _innerCircle = null;

        [SerializeField]
        private ButtonController _joystickButton = null;

        [SerializeField]
        private float _deadzone = 0.2f;

        private int _activePointerId = NoPointerId;

        public Vector2 CurrentDirection { get; private set; }
        public bool IsActive => _activePointerId != NoPointerId;
        public event Action<Vector2> DirectionHeld;

        private void OnDisable()
        {
            ResetInput();
        }

        private void Update()
        {
            if (IsActive && CurrentDirection.sqrMagnitude > 0f)
            {
                DirectionHeld?.Invoke(CurrentDirection);
            }
        }

        public Vector2 Direction()
        {
            return CurrentDirection;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData == null || _activePointerId != NoPointerId)
            {
                return;
            }

            _activePointerId = eventData.pointerId;
            UpdateFromPointer(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != _activePointerId)
            {
                return;
            }

            UpdateFromPointer(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData == null || eventData.pointerId != _activePointerId)
            {
                return;
            }

            ResetInput();
        }

        public void ResetInput()
        {
            _activePointerId = NoPointerId;
            CurrentDirection = Vector2.zero;

            if (_innerCircle != null)
            {
                _innerCircle.anchoredPosition = Vector2.zero;
            }

            if (_joystickButton != null)
            {
                _joystickButton.Pressed = false;
            }
        }

        private void UpdateFromPointer(PointerEventData eventData)
        {
            if (_outerCircle == null)
            {
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _outerCircle,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint))
            {
                return;
            }

            float maxRadius = Mathf.Min(_outerCircle.rect.width, _outerCircle.rect.height) * 0.5f;
            Vector2 clampedOffset = JoystickMath.EvaluateKnobOffset(localPoint, maxRadius);

            if (_innerCircle != null)
            {
                _innerCircle.anchoredPosition = clampedOffset;
            }

            CurrentDirection = JoystickMath.NormalizeOffset(clampedOffset, maxRadius, _deadzone);
        }
    }
}
