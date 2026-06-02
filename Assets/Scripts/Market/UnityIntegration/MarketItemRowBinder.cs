using UnityEngine;
using UnityEngine.UI;

namespace MarketSystem.UnityIntegration
{
    public sealed class MarketItemRowBinder : MonoBehaviour
    {
        [SerializeField] private UnityMarketContext market;
        [SerializeField] private MarketItemAsset item;
        [SerializeField] private Text nameText;
        [SerializeField] private Text stockText;
        [SerializeField] private Text buyPriceText;
        [SerializeField] private Text sellPriceText;
        [SerializeField] private Text inventoryText;
        [SerializeField] private InputField quantityInput;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button sellButton;

        private void Awake()
        {
            if (buyButton != null)
            {
                buyButton.onClick.AddListener(Buy);
            }

            if (sellButton != null)
            {
                sellButton.onClick.AddListener(Sell);
            }

            if (quantityInput != null)
            {
                quantityInput.onValueChanged.AddListener(HandleQuantityChanged);
            }
        }

        private void OnDestroy()
        {
            if (buyButton != null)
            {
                buyButton.onClick.RemoveListener(Buy);
            }

            if (sellButton != null)
            {
                sellButton.onClick.RemoveListener(Sell);
            }

            if (quantityInput != null)
            {
                quantityInput.onValueChanged.RemoveListener(HandleQuantityChanged);
            }
        }

        private void OnEnable()
        {
            if (market == null)
            {
                return;
            }

            market.MoneyChanged += HandleMoneyChanged;
            market.InventoryChanged += Refresh;
            market.CatalogChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (market == null)
            {
                return;
            }

            market.MoneyChanged -= HandleMoneyChanged;
            market.InventoryChanged -= Refresh;
            market.CatalogChanged -= Refresh;
        }

        public void Buy()
        {
            if (market != null && item != null)
            {
                market.Buy(item.Id, ReadQuantity());
            }
        }

        public void Sell()
        {
            if (market != null && item != null)
            {
                market.Sell(item.Id, ReadQuantity());
            }
        }

        public void Refresh()
        {
            if (market == null || item == null)
            {
                return;
            }

            if (nameText != null)
            {
                nameText.text = market.GetDisplayName(item.Id);
            }

            if (stockText != null)
            {
                stockText.text = "Stok: " + market.GetStockText(item.Id);
            }

            if (buyPriceText != null)
            {
                buyPriceText.text = "Al: " + market.GetBuyPrice(item.Id, ReadQuantity()).Value;
            }

            if (sellPriceText != null)
            {
                sellPriceText.text = "Sat: " + market.GetSellPrice(item.Id, ReadQuantity()).Value;
            }

            if (inventoryText != null)
            {
                inventoryText.text = "Sende: " + market.GetInventoryQuantity(item.Id);
            }
        }

        private int ReadQuantity()
        {
            if (quantityInput == null || !int.TryParse(quantityInput.text, out var quantity))
            {
                return 1;
            }

            return Mathf.Max(1, quantity);
        }

        private void HandleMoneyChanged(MarketSystem.Domain.CurrencyAmount _)
        {
            Refresh();
        }

        private void HandleQuantityChanged(string _)
        {
            Refresh();
        }
    }
}
