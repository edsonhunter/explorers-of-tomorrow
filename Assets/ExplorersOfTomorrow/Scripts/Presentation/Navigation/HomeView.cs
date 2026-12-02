using DG.Tweening;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Infrastructure.Bootstrap;
using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Navigation
{
    /// <summary>
    /// Controls the Home screen intro sequence and transitions to map selection.
    /// </summary>
    public class HomeView : MonoBehaviour
    {
        [SerializeField] private RectTransform bush0 = null;
        [SerializeField] private RectTransform bush1 = null;
        [SerializeField] private RectTransform mountain = null;
        [SerializeField] private RectTransform buttonRect = null;
        [SerializeField] private Image logo = null;
        [SerializeField] private Image fade = null;
        [SerializeField] private Button button = null;

        private bool _isTransitioning;

        private void Start()
        {
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(ChangeScene);
            }

            const float duration = 1f;
            if (bush0 != null)
            {
                bush0.anchoredPosition = 60f * Vector2.left;
            }

            if (bush1 != null)
            {
                bush1.anchoredPosition = 60f * Vector2.right;
            }

            if (mountain != null)
            {
                mountain.localScale = 0.97f * Vector3.one;
            }

            if (logo != null)
            {
                logo.color = new Color(1f, 1f, 1f, 0f);
                logo.rectTransform.localScale = 0.8f * Vector3.one;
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
                seq.Append(fade.DOFade(0f, duration));
            }

            if (bush0 != null)
            {
                seq.Join(bush0.DOAnchorPosX(0f, duration));
            }

            if (bush1 != null)
            {
                seq.Join(bush1.DOAnchorPosX(0f, duration));
            }

            if (mountain != null)
            {
                seq.Join(mountain.DOScale(1f, duration).SetEase(Ease.Linear));
            }

            if (logo != null)
            {
                seq.Join(logo.DOFade(1f, duration));
                seq.Join(logo.rectTransform.DOScale(1f, duration));
            }

            if (buttonRect != null)
            {
                seq.Join(buttonRect.DOAnchorPosY(100f, duration).SetEase(Ease.OutBack));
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
                button.onClick.RemoveListener(ChangeScene);
            }
        }

        private void ChangeScene()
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

            if (fade == null)
            {
                GameCompositionRoot.Instance.SceneLoader.LoadScene(SceneId.MapSelection);
                return;
            }

            fade.gameObject.SetActive(true);
            fade.DOFade(1f, 1f)
                .SetLink(gameObject)
                .OnComplete(() => GameCompositionRoot.Instance.SceneLoader.LoadScene(SceneId.MapSelection));
        }
    }
}
