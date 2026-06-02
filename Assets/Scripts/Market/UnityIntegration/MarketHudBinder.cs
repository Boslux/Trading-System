using MarketSystem.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace MarketSystem.UnityIntegration
{
    public sealed class MarketHudBinder : MonoBehaviour
    {
        [SerializeField] private UnityMarketContext market;
        [SerializeField] private Text balanceText;
        [SerializeField] private Text messageText;
        [SerializeField] private string moneyPrefix = "Para: ";

        private void OnEnable()
        {
            if (market == null)
            {
                return;
            }

            market.MoneyChanged += HandleMoneyChanged;
            market.TradeCompleted += HandleTradeCompleted;
            market.TradeFailed += HandleTradeFailed;
            Refresh();
        }

        private void OnDisable()
        {
            if (market == null)
            {
                return;
            }

            market.MoneyChanged -= HandleMoneyChanged;
            market.TradeCompleted -= HandleTradeCompleted;
            market.TradeFailed -= HandleTradeFailed;
        }

        public void Refresh()
        {
            HandleMoneyChanged(market != null ? market.Balance : CurrencyAmount.Zero);
        }

        private void HandleMoneyChanged(CurrencyAmount balance)
        {
            if (balanceText != null)
            {
                balanceText.text = moneyPrefix + balance.Value;
            }
        }

        private void HandleTradeCompleted(TradeReceipt receipt)
        {
            if (messageText == null)
            {
                return;
            }

            var action = receipt.Type == TradeType.Buy ? "Alindi" : "Satildi";
            messageText.text = action + ": " + receipt.DisplayName + " x" + receipt.Quantity;
        }

        private void HandleTradeFailed(string error)
        {
            if (messageText != null)
            {
                messageText.text = error;
            }
        }
    }
}
