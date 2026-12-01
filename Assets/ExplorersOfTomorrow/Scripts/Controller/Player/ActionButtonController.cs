using UnityEngine;
using UnityEngine.UI;

namespace Explores_of_Tomorrow.Controller.Player
{
    public class ActionButtonController : MonoBehaviour
    {
        [SerializeField]
        private ButtonController _actionButton = null;
        private ButtonController ActionButton => _actionButton;

        [SerializeField]
        private Button _button = null;
        private Button Button => _button;

        public delegate void InteractionHandler();

        public event InteractionHandler OnInteract;

        private void Start()
        {
            Button.onClick.AddListener(Interact);
        }

        private void Interact()
        {
            OnInteract?.Invoke();
        }
    }
}