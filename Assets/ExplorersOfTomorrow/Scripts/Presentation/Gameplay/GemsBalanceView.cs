using TMPro;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Gameplay
{
    /// <summary>
    /// Displays the player's current gem balance in the gameplay HUD.
    /// </summary>
    public class GemsBalanceView : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _balance = null;

        public void SetBalance(int balance)
        {
            if (_balance != null)
            {
                _balance.text = balance.ToString();
            }
        }
    }
}
