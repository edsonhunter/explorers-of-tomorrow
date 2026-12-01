using UnityEngine;

namespace Explores_of_Tomorrow.Utils
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField]
        private float _panSpeed = 5f;

        [SerializeField]
        private float _zoomSpeed = 5f;

        [SerializeField]
        private float _minOrthographicSize = 2f;

        [SerializeField]
        private float _maxOrthographicSize = 20f;

        private Camera _camera;

        private void Awake()
        {
            TryGetComponent(out _camera);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            float xAxisValue = Input.GetAxis("Horizontal") * _panSpeed * deltaTime;
            float yAxisValue = Input.GetAxis("Vertical") * _panSpeed * deltaTime;

            float zoomDelta = 0f;
            if (Input.GetKey(KeyCode.Q))
            {
                zoomDelta -= 1f;
            }

            if (Input.GetKey(KeyCode.E))
            {
                zoomDelta += 1f;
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
    }
}