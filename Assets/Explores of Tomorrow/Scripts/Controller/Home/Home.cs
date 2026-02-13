using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Explores_of_Tomorrow.Controller.Home
{
    public class Home : MonoBehaviour
    {
        [SerializeField]
        private RectTransform bush0;
        
        [SerializeField]
        private RectTransform bush1;

        [SerializeField]
        private RectTransform mountain;

        [SerializeField]
        private RectTransform buttonRect;

        [SerializeField]
        private Image logo;

        [SerializeField]
        private Image fade;
        
        [SerializeField]
        private Button button;
        
        void Start()
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(ChangeScene);
            float duration = 1;
            bush0.anchoredPosition = 60 * Vector2.left;
            bush1.anchoredPosition = 60 * Vector2.right;
            mountain.localScale = 0.97f * Vector3.one;
            logo.color = new Color(1,1,1,0);
            logo.rectTransform.localScale = 0.8f * Vector3.one;
            fade.gameObject.SetActive(true);
            buttonRect.anchoredPosition = 50 * Vector2.down;
            Sequence seq = DOTween.Sequence();
            seq.Append(fade.DOFade(0, duration));
            seq.Join(bush0.DOAnchorPosX(0,duration));
            seq.Join(bush1.DOAnchorPosX(0,duration));
            seq.Join(mountain.DOScale(1, duration).SetEase(Ease.Linear));
            seq.Join(logo.DOFade(1, duration));
            seq.Join(logo.rectTransform.DOScale(1, duration));
            seq.Join(buttonRect.DOAnchorPosY(100, duration).SetEase(Ease.OutBack));
            seq.OnComplete(() => fade.gameObject.SetActive(false));
        }

        private void ChangeScene()
        {
            fade.gameObject.SetActive(true);
            fade.DOFade(1, 1).OnComplete(() => SceneManager.LoadScene("MapSelection"));
        }
        
    }
}
