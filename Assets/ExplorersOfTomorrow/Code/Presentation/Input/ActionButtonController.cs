using UnityEngine;
using UnityEngine.UI;

namespace ExplorersOfTomorrow.Presentation.Input
{
    /// <summary>
    /// Raises interaction events when the gameplay action button is clicked.
    /// </summary>
    public class ActionButtonController : MonoBehaviour
    {
        [SerializeField]
        private Button _button = null;

        public delegate void InteractionHandler();
        public event InteractionHandler OnInteract;

        private void Start()
        {
            if (_button != null)
            {
                _button.onClick.AddListener(Interact);
            }
        }

        private void OnDestroy()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(Interact);
            }
        }

        private void Interact()
        {
            OnInteract?.Invoke();
        }
    }
}
