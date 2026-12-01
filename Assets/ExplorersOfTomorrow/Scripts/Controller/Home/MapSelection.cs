using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Explores_of_Tomorrow.Controller.Home
{
    public class MapSelection : MonoBehaviour
    {
        [SerializeField]
        private RectTransform buttonRect;
        
        [SerializeField]
        private Image fade;
        
        [SerializeField]
        private Button button;
        
        [SerializeField]
        private Button _createMapButton;

        private bool _isTransitioning;

        // Start is called before the first frame update
        void Start()
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(ChangeScene);
            _createMapButton.onClick.RemoveAllListeners();
            _createMapButton.onClick.AddListener(CreateMapScene);
            fade.gameObject.SetActive(true);
            buttonRect.anchoredPosition = 50 * Vector2.down;
            
            Sequence seq = DOTween.Sequence().SetLink(gameObject);
            seq.Append(fade.DOFade(0, 1));
            seq.Join(buttonRect.DOAnchorPosY(60, 1).SetEase(Ease.OutBack));
            seq.Join(_createMapButton.image.DOFade(1, 1));
            seq.OnComplete(() => fade.gameObject.SetActive(false));
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(ChangeScene);
            }

            if (_createMapButton != null)
            {
                _createMapButton.onClick.RemoveListener(CreateMapScene);
            }
        }
        
        private void ChangeScene()
        {
            TransitionToScene("GamePlay");
        }

        private void CreateMapScene()
        {
            TransitionToScene("CreateMap");
        }

        private void TransitionToScene(string sceneName)
        {
            if (_isTransitioning)
            {
                return;
            }

            _isTransitioning = true;
            button.interactable = false;
            _createMapButton.interactable = false;
            fade.gameObject.SetActive(true);
            fade.DOFade(1, 1)
                .SetLink(gameObject)
                .OnComplete(() => SceneManager.LoadScene(sceneName));
        }
    }
}