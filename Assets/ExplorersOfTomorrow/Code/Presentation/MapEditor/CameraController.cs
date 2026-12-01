using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ExplorersOfTomorrow.Presentation.MapEditor
{
    /// <summary>
    /// Frame-rate-independent pan and orthographic zoom camera controller for the map editor.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [SerializeField]
        private float _panSpeed = 5f;

        [SerializeField]
        private float _zoomSpeed = 5f;

        [SerializeField]
        private float _scrollZoomSpeed = 4f;

        [SerializeField]
        private float _minOrthographicSize = 2f;

        [SerializeField]
        private float _maxOrthographicSize = 20f;

        private Camera _camera;
        private Vector3 _lastDragMousePosition;
        private bool _isDragging;

        private void Awake()
        {
            TryGetComponent(out _camera);
        }

        private void Update()
        {
            if (IsTypingInInputField())
            {
                _isDragging = false;
                return;
            }

            float deltaTime = Time.deltaTime;
            float xAxisValue = UnityEngine.Input.GetAxis("Horizontal") * _panSpeed * deltaTime;
            float yAxisValue = UnityEngine.Input.GetAxis("Vertical") * _panSpeed * deltaTime;

            float zoomDelta = 0f;
            if (UnityEngine.Input.GetKey(KeyCode.Q))
            {
                zoomDelta -= 1f;
            }

            if (UnityEngine.Input.GetKey(KeyCode.E))
            {
                zoomDelta += 1f;
            }

            if (!IsPointerOverUi())
            {
                float scroll = UnityEngine.Input.mouseScrollDelta.y;
                if (!Mathf.Approximately(scroll, 0f))
                {
                    zoomDelta += scroll * _scrollZoomSpeed;
                }

                HandleRightOrMiddleDrag(ref xAxisValue, ref yAxisValue);
            }
            else
            {
                _isDragging = false;
            }

            float zValue = 0f;
            if (_camera != null && _camera.orthographic)
            {
                if (!Mathf.Approximately(zoomDelta, 0f))
                {
                    float nextSize = _camera.orthographicSize - zoomDelta * _zoomSpeed * deltaTime;
                    _camera.orthographicSize = Mathf.Clamp(nextSize, _minOrthographicSize, _maxOrthographicSize);
                }
            }
            else
            {
                zValue = zoomDelta * _zoomSpeed * deltaTime;
            }

            transform.position = new Vector3(
                transform.position.x + xAxisValue,
                transform.position.y + yAxisValue,
                transform.position.z + zValue);
        }

        private void HandleRightOrMiddleDrag(ref float deltaX, ref float deltaY)
        {
            bool dragHeld = UnityEngine.Input.GetMouseButton(1) || UnityEngine.Input.GetMouseButton(2);
            if (!dragHeld || _camera == null)
            {
                _isDragging = false;
                return;
            }

            if (!_isDragging)
            {
                _isDragging = true;
                _lastDragMousePosition = UnityEngine.Input.mousePosition;
                return;
            }

            Vector3 previousWorld = _camera.ScreenToWorldPoint(_lastDragMousePosition);
            Vector3 currentWorld = _camera.ScreenToWorldPoint(UnityEngine.Input.mousePosition);
            Vector3 worldDelta = previousWorld - currentWorld;
            deltaX += worldDelta.x;
            deltaY += worldDelta.y;
            _lastDragMousePosition = UnityEngine.Input.mousePosition;
        }

        private static bool IsTypingInInputField()
        {
            if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
            {
                return false;
            }

            return EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>() != null;
        }

        private static bool IsPointerOverUi()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
    }
}
