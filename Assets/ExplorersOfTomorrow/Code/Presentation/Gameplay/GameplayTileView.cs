using System;
using DG.Tweening;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Gameplay
{
    /// <summary>
    /// Visual controller for a single tile in the gameplay scene (composed directly on MonoBehaviour).
    /// </summary>
    public class GameplayTileView : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer _tileSprite = null;

        [SerializeField]
        private GameObject _bone = null;

        [SerializeField]
        private Sprite _tileUsed = null;

        private SpriteRenderer _rewardSpriteRenderer;
        private Sequence _activeSequence;

        public GridCoord Coord { get; private set; }

        private void Awake()
        {
            if (_bone != null)
            {
                _rewardSpriteRenderer = _bone.GetComponentInChildren<SpriteRenderer>(true);
                _bone.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (_activeSequence != null && _activeSequence.IsActive())
            {
                _activeSequence.Kill();
            }
        }

        public void Init(IReadOnlyTile tile)
        {
            if (tile == null)
            {
                throw new ArgumentNullException(nameof(tile));
            }

            Coord = tile.Position;

            if (_tileSprite != null)
            {
                if (tile.IsDug && _tileUsed != null)
                {
                    _tileSprite.sprite = _tileUsed;
                    _tileSprite.enabled = true;
                }
                else
                {
                    _tileSprite.enabled = false;
                }
            }

            if (_bone != null)
            {
                _bone.SetActive(false);
                _bone.transform.localScale = Vector3.one;
            }
        }

        public void MarkAsDug()
        {
            if (_tileSprite == null)
            {
                return;
            }

            if (_tileUsed != null)
            {
                _tileSprite.sprite = _tileUsed;
            }

            _tileSprite.enabled = true;
        }

        public void PlayDigFeedback(DigResult digResult, Sprite rewardSprite, Action onRevealComplete)
        {
            if (digResult == null || !digResult.WasDug)
            {
                onRevealComplete?.Invoke();
                return;
            }

            if (digResult.IsTileCompleted)
            {
                MarkAsDug();
            }

            if (!digResult.FoundArtifact || _bone == null)
            {
                onRevealComplete?.Invoke();
                return;
            }

            if (_rewardSpriteRenderer != null && rewardSprite != null)
            {
                _rewardSpriteRenderer.sprite = rewardSprite;
            }

            if (_activeSequence != null && _activeSequence.IsActive())
            {
                _activeSequence.Kill();
            }

            _bone.transform.localScale = Vector3.zero;
            _bone.SetActive(true);

            _activeSequence = DOTween.Sequence().SetLink(gameObject);
            _activeSequence.Append(_bone.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
            _activeSequence.AppendCallback(() => onRevealComplete?.Invoke());
            _activeSequence.AppendInterval(0.15f);
            _activeSequence.Append(_bone.transform.DOScale(0f, 0.3f));
            _activeSequence.OnComplete(() =>
            {
                if (_bone != null)
                {
                    _bone.SetActive(false);
                }
            });
        }
    }
}
