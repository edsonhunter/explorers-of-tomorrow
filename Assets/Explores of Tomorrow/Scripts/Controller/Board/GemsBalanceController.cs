using TMPro;
using UnityEngine;

namespace Explores_of_Tomorrow.Scripts.Controller.Board
{
    public class GemsBalanceController : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _balance = null;
        public TextMeshProUGUI Balance => _balance;

        public void Init(int balance)
        {
            Balance.text = balance.ToString();
        }

        public void SetGems(int playerBalance)
        {
            Balance.text = playerBalance.ToString();
        }
    }
}