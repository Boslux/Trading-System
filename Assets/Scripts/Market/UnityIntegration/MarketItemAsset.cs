using MarketSystem.Domain;
using UnityEngine;

namespace MarketSystem.UnityIntegration
{
    [CreateAssetMenu(menuName = "Market/Market Item", fileName = "MarketItem")]
    public sealed class MarketItemAsset : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private long baseBuyPrice = 10;
        [SerializeField] private long baseSellPrice = 5;
        [SerializeField] private int maxStack = 99;
        [SerializeField] private bool isTradable = true;

        public string Id
        {
            get { return id; }
        }

        public MarketItemDefinition ToDefinition()
        {
            return new MarketItemDefinition(
                id,
                displayName,
                CurrencyAmount.From(System.Math.Max(0, baseBuyPrice)),
                CurrencyAmount.From(System.Math.Max(0, baseSellPrice)),
                System.Math.Max(1, maxStack),
                isTradable);
        }
    }
}
