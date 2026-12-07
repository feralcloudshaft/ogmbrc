// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Binance.Net.Objects.Models.Spot.AutoInvest
{
    /// <summary>
    /// Auto invest assets
    /// </summary>
    [SerializationModel]
    public record BinanceAutoInvestAssets
    {
        /// <summary>
        /// ["<c>targetAssets</c>"] Supported target assets.
        /// </summary>
        [JsonPropertyName("targetAssets")]
        public string[] TargetAssets { get; set; } = Array.Empty<string>();
        /// <summary>
        /// ["<c>sourceAssets</c>"] Supported source assets.
        /// </summary>
        [JsonPropertyName("sourceAssets")]
        public string[] SourceAssets { get; set; } = Array.Empty<string>();
    }

}

