// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Binance.Net.Objects.Models.Spot.SubAccountData
{
    /// <summary>
    /// Sub account margin trading enabled
    /// </summary>
    [SerializationModel]
    public record BinanceSubAccountMarginEnabled
    {
        /// <summary>
        /// ["<c>email</c>"] The account email address.
        /// </summary>
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>isMarginEnabled</c>"] Whether margin trading is enabled.
        /// </summary>
        [JsonPropertyName("isMarginEnabled")]
        public bool IsMarginEnabled { get; set; }
    }
}

