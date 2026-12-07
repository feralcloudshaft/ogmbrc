// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace Binance.Net.Objects.Models.Spot.SimpleEarn
{
    /// <summary>
    /// Simple Earn personal quota left
    /// </summary>
    [SerializationModel]
    public record BinanceSimpleEarnPersonalQuotaLeft
    {
        /// <summary>
        /// ["<c>leftPersonalQuota</c>"] Remaining personal quota.
        /// </summary>
        [JsonPropertyName("leftPersonalQuota")]
        public decimal PersonalQuotaLeft { get; set; }
    }
}

