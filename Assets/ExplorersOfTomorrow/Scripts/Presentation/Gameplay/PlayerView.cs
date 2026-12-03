using System;
using DG.Tweening;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Presentation.Common;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Gameplay
{
    /// <summary>
    /// Visual controller for the player avatar's sprites, Z-order, movement tweening, and dig animations.
    /// </summary>
    public class PlayerView : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer _renderer = null;

        [SerializeField]
        private CharacterSprite _sprites = null;

        [SerializeField]
        private TileZOrder _playerZOrder = null;

        [SerializeField]
        private TileZOrder _shadowZOrder = null;

        [SerializeField]
        private ParticleSystem _digParticle = null;

        [SerializeField]
        private float _moveDuration = 0.35f;

        private Vector3 _baseScale = Vector3.one;
        private Sequence _activeSequence;
        private float _moveDurationMultiplier = 1f;

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        public void SetMoveSpeedMultiplier(float durationMultiplier)
        {
            _moveDurationMultiplier = Mathf.Clamp(durationMultiplier, 0.35f, 2f);
        }

        private void OnDestroy()
        {
            if (_activeSequence != null && _activeSequence.IsActive())
            {
                _activeSequence.Kill();
            }
        }

        public void SnapTo(Vector3 worldPosition, GridDirection facing)
        {
            if (_activeSequence != null && _activeSequence.IsActive())
            {
                _activeSequence.Kill();
            }

            transform.position = worldPosition;
            transform.localScale = _baseScale;
            SetFacingSprite(facing);
            UpdateZOrder();
        }

        public void PlayMove(Vector3 targetWorldPosition, GridDirection direction, Action onComplete)
        {
            if (_activeSequence != null && _activeSequence.IsActive())
            {
                _activeSequence.Kill();
            }

            transform.localScale = _baseScale;
            SetFacingSprite(direction);

            _activeSequence = DOTween.Sequence().SetLink(gameObject);
            _activeSequence.Append(
                transform.DOMove(targetWorldPosition, _moveDuration * _moveDurationMultiplier)
                    .SetEase(Ease.Linear)
                    .OnUpdate(UpdateZOrder));
            _activeSequence.OnComplete(() =>
            {
                UpdateZOrder();
                onComplete?.Invoke();
            });
        }

        public void PlayDig(Action onComplete)
        {
            if (_activeSequence != null && _activeSequence.IsActive())
            {
                _activeSequence.Kill();
            }

            transform.localScale = _baseScale;

            if (_digParticle != null)
            {
                _digParticle.Play();
            }

            _activeSequence = DOTween.Sequence().SetLink(gameObject);
            _activeSequence.Append(transform.DOPunchScale(0.2f * Vector3.one, 0.45f, 0));
            _activeSequence.AppendInterval(0.25f);
            _activeSequence.OnComplete(() =>
            {
                transform.localScale = _baseScale;
                onComplete?.Invoke();
            });
        }

        private void SetFacingSprite(GridDirection direction)
        {
            if (_renderer == null || _sprites == null)
            {
                return;
            }

            switch (direction)
            {
                case GridDirection.Up:
                    _renderer.sprite = _sprites.up;
                    break;
                case GridDirection.Down:
                    _renderer.sprite = _sprites.down;
                    break;
                case GridDirection.Left:
                    _renderer.sprite = _sprites.left;
                    break;
                case GridDirection.Right:
                    _renderer.sprite = _sprites.right;
                    break;
            }
        }

        private void UpdateZOrder()
        {
            if (_playerZOrder != null)
            {
                _playerZOrder.UpdateZOrder();
            }

            if (_shadowZOrder != null)
            {
                _shadowZOrder.UpdateZOrder();
            }
        }
    }
}
