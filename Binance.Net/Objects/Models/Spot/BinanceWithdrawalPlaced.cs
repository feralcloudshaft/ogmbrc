// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace Binance.Net.Objects.Models.Spot
{
    /// <summary>
    /// Result of placing a withdrawal
    /// </summary>
    [SerializationModel]
    public record BinanceWithdrawalPlaced
    {
        /// <summary>
        /// ["<c>id</c>"] The id
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
    }
}

