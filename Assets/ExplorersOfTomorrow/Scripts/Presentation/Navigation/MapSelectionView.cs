using DG.Tweening;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Infrastructure.Bootstrap;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Navigation
{
    /// <summary>
    /// Controls the Map Selection screen intro sequence and transitions to gameplay or the map editor.
    /// </summary>
    public class MapSelectionView : MonoBehaviour
    {
        [SerializeField] private RectTransform buttonRect = null;
        [SerializeField] private Image fade = null;
        [SerializeField] private Button button = null;
        [SerializeField] private Button _createMapButton = null;

        private bool _isTransitioning;

        private void Start()
        {
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(PlaySelectedMap);
            }

            if (_createMapButton != null)
            {
                _createMapButton.onClick.RemoveAllListeners();
                _createMapButton.onClick.AddListener(OpenMapEditor);
            }

            if (fade != null)
            {
                fade.gameObject.SetActive(true);
            }

            if (buttonRect != null)
            {
                buttonRect.anchoredPosition = 50f * Vector2.down;
            }

            Sequence seq = DOTween.Sequence().SetLink(gameObject);
            if (fade != null)
            {
                seq.Append(fade.DOFade(0f, 1f));
            }

            if (buttonRect != null)
            {
                seq.Join(buttonRect.DOAnchorPosY(60f, 1f).SetEase(Ease.OutBack));
            }

            if (_createMapButton != null && _createMapButton.image != null)
            {
                seq.Join(_createMapButton.image.DOFade(1f, 1f));
            }

            seq.OnComplete(() =>
            {
                if (fade != null)
                {
                    fade.gameObject.SetActive(false);
                }
            });
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(PlaySelectedMap);
            }

            if (_createMapButton != null)
            {
                _createMapButton.onClick.RemoveListener(OpenMapEditor);
            }
        }

        private void PlaySelectedMap()
        {
            TransitionToScene(SceneId.GamePlay);
        }

        private void OpenMapEditor()
        {
            TransitionToScene(SceneId.CreateMap);
        }

        private void TransitionToScene(SceneId targetScene)
        {
            if (_isTransitioning)
            {
                return;
            }

            _isTransitioning = true;
            if (button != null)
            {
                button.interactable = false;
            }

            if (_createMapButton != null)
            {
                _createMapButton.interactable = false;
            }

            if (fade == null)
            {
                GameCompositionRoot.Instance.SceneLoader.LoadScene(targetScene);
                return;
            }

            fade.gameObject.SetActive(true);
            fade.DOFade(1f, 1f)
                .SetLink(gameObject)
                .OnComplete(() => GameCompositionRoot.Instance.SceneLoader.LoadScene(targetScene));
        }
    }
}
