using System;
using DG.Tweening;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Domain.Artifacts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Gameplay
{
    /// <summary>
    /// Reusable UI modal view for artifact discoveries and gameplay notifications.
    /// </summary>
    public class RewardModalView : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _modal = null;

        [SerializeField]
        private TextMeshProUGUI _title = null;

        [SerializeField]
        private Image _image = null;

        [SerializeField]
        private TextMeshProUGUI _description = null;

        [SerializeField]
        private Button _confirmButton = null;

        [SerializeField]
        private Button _closeButton = null;

        [SerializeField]
        private Image _overlay = null;

        private bool _initialized;
        private bool _isClosing;
        private Action _onClosed;
        private Sequence _activeSequence;

        public bool IsOpen { get; private set; }
        public event Action<bool> OpenStateChanged;

        private void OnDestroy()
        {
            if (_activeSequence != null && _activeSequence.IsActive())
            {
                _activeSequence.Kill();
            }

            if (_confirmButton != null)
            {
                _confirmButton.onClick.RemoveListener(CloseModal);
            }

            if (_closeButton != null)
            {
                _closeButton.onClick.RemoveListener(CloseModal);
            }
        }

        public void Init()
        {
            if (_modal != null)
            {
                _modal.localScale = Vector3.zero;
            }

            if (_overlay != null)
            {
                _overlay.gameObject.SetActive(false);
            }

            gameObject.SetActive(false);
            IsOpen = false;
            _isClosing = false;
            _onClosed = null;

            if (_initialized)
            {
                return;
            }

            if (_confirmButton != null)
            {
                _confirmButton.onClick.AddListener(CloseModal);
            }

            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(CloseModal);
            }

            _initialized = true;
        }

        public void ShowArtifactDiscovery(
            ArtifactDefinition artifact,
            Sprite sprite,
            bool isNewDiscovery,
            Action onClosed = null,
            ILocalizationService localization = null)
        {
            if (artifact == null)
            {
                onClosed?.Invoke();
                return;
            }

            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            string title = isNewDiscovery
                ? loc.Format(LocalizationKeys.ModalDiscoveryNewFormat, artifact.Name)
                : artifact.Name;
            ShowMessage(title, artifact.Description, sprite, onClosed);
        }

        public void ShowMessage(string title, string description, Sprite icon = null, Action onClosed = null)
        {
            if (_activeSequence != null && _activeSequence.IsActive())
            {
                _activeSequence.Kill();
            }

            _isClosing = false;
            _onClosed = onClosed;

            if (_title != null)
            {
                _title.text = title ?? string.Empty;
            }

            if (_description != null)
            {
                _description.text = description ?? string.Empty;
            }

            if (_image != null)
            {
                bool hasIcon = icon != null;
                _image.sprite = icon;

                if (_image.transform.parent != null && _image.transform.parent != _modal)
                {
                    _image.transform.parent.gameObject.SetActive(hasIcon);
                }
                else
                {
                    _image.gameObject.SetActive(hasIcon);
                }
            }

            if (_overlay != null)
            {
                _overlay.gameObject.SetActive(true);
            }

            gameObject.SetActive(true);
            IsOpen = true;
            OpenStateChanged?.Invoke(true);

            if (_modal != null)
            {
                _modal.localScale = Vector3.zero;
                _activeSequence = DOTween.Sequence().SetLink(gameObject);
                _activeSequence.AppendInterval(0.25f);
                _activeSequence.Append(_modal.DOScale(1f, 0.35f).SetEase(Ease.OutBack));
            }
        }

        public void CloseModal()
        {
            if (!IsOpen || _isClosing)
            {
                return;
            }

            _isClosing = true;

            if (_activeSequence != null && _activeSequence.IsActive())
            {
                _activeSequence.Kill();
            }

            if (_modal == null)
            {
                FinishClose();
                return;
            }

            _activeSequence = DOTween.Sequence().SetLink(gameObject);
            _activeSequence.Append(_modal.DOScale(0f, 0.25f));
            _activeSequence.OnComplete(FinishClose);
        }

        private void FinishClose()
        {
            if (_overlay != null)
            {
                _overlay.gameObject.SetActive(false);
            }

            gameObject.SetActive(false);
            IsOpen = false;
            _isClosing = false;
            OpenStateChanged?.Invoke(false);

            Action callback = _onClosed;
            _onClosed = null;
            callback?.Invoke();
        }
    }
}
