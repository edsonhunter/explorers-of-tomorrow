using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Explores_of_Tomorrow.Scripts.Controller.Board
{
    public class RewardModalController : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _modal = null;
        public RectTransform Modal => _modal;
        
        [SerializeField]
        private TextMeshProUGUI _title = null;
        public TextMeshProUGUI Title => _title;

        [SerializeField]
        private Image _image = null;
        public Image Image => _image;

        [SerializeField]
        private TextMeshProUGUI _description = null;
        public TextMeshProUGUI Description => _description;

        [SerializeField]
        private Button _confirmButton = null;
        public Button ConfirmButton => _confirmButton;

        [SerializeField]
        private Button _closeButton = null;
        public Button CloseButton => _closeButton;

        [SerializeField]
        private Image _overlay = null;
        public Image Overlay => _overlay;

        private bool CloseScene;
        
        public void Init()
        {
            Modal.localScale = Vector3.zero;
            transform.gameObject.SetActive(false);
            ConfirmButton.onClick.AddListener(CloseModal);
            CloseButton.onClick.AddListener(CloseModal);
            CloseScene = false;
        }

        public void ShowModal(ArtifactController artifactController)
        {
            Image.sprite = artifactController.ArtifactSprite;
            Title.text = artifactController.Artifact.Name;
            Description.text = artifactController.Artifact.Description;
            Overlay.gameObject.SetActive(true);
            transform.gameObject.SetActive(true);
            Sequence seq = DOTween.Sequence();
            seq.AppendInterval(0.5f);
            seq.Append(Modal.DOScale(1, 0.5f));
        }
        
        public void CloseModal()
        {
            Sequence seq = DOTween.Sequence();
            seq.Append(Modal.DOScale(0, 0.25f));
            seq.AppendCallback(() =>
            {
                Overlay.gameObject.SetActive(false);
                transform.gameObject.SetActive(false);
                if (CloseScene)
                {
                    SceneManager.LoadScene("CreateMap");
                }
            });
        }

        public void ShowWarning()
        {
            CloseScene = true;
            Image.sprite = null;
            Title.text = "Construa um mapa!";
            Description.text = "Voce precisa de um mapa para jogar! Vá para a cena de criacao de mapa";
            Overlay.gameObject.SetActive(true);
            transform.gameObject.SetActive(true);
            Sequence seq = DOTween.Sequence();
            seq.AppendInterval(0.5f);
            seq.Append(Modal.DOScale(1, 0.5f));
        }
    }
}