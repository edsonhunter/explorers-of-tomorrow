using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Common
{
    /// <summary>
    /// Smoothly follows a target Transform without parenting the camera, clamping within board world bounds.
    /// </summary>
    public sealed class CameraFollowRig : MonoBehaviour
    {
        [SerializeField]
        private float _smoothTime = 0.15f;

        [SerializeField]
        private float _zOffset = -10f;

        private Camera _camera;
        private Transform _target;
        private Bounds _bounds;
        private bool _hasBounds;
        private Vector3 _velocity;

        private void Awake()
        {
            TryGetComponent(out _camera);
        }

        public void SetTarget(Transform target)
        {
            _target = target;
        }

        public void SetBounds(Bounds worldBounds)
        {
            _bounds = worldBounds;
            _hasBounds = worldBounds.size.x > 0f && worldBounds.size.y > 0f;
        }

        public void ClearBounds()
        {
            _hasBounds = false;
        }

        public void SnapToTarget()
        {
            if (_target == null)
            {
                return;
            }

            _velocity = Vector3.zero;
            transform.position = ClampPosition(new Vector3(_target.position.x, _target.position.y, _zOffset));
        }

        private void LateUpdate()
        {
            if (_target == null)
            {
                return;
            }

            Vector3 desired = ClampPosition(new Vector3(_target.position.x, _target.position.y, _zOffset));
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref _velocity, _smoothTime);
        }

        private Vector3 ClampPosition(Vector3 desired)
        {
            if (!_hasBounds || _camera == null || !_camera.orthographic)
            {
                return desired;
            }

            float halfHeight = _camera.orthographicSize;
            float halfWidth = halfHeight * _camera.aspect;

            float minX = _bounds.min.x + halfWidth;
            float maxX = _bounds.max.x - halfWidth;
            float clampedX = minX > maxX ? _bounds.center.x : Mathf.Clamp(desired.x, minX, maxX);

            float minY = _bounds.min.y + halfHeight;
            float maxY = _bounds.max.y - halfHeight;
            float clampedY = minY > maxY ? _bounds.center.y : Mathf.Clamp(desired.y, minY, maxY);

            return new Vector3(clampedX, clampedY, _zOffset);
        }
    }
}

