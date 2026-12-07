// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Attributes;

namespace Binance.Net.Enums
{
    /// <summary>
    /// Simple earn redemption type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<RedeemDestination>))]
    public enum RedeemDestination
    {
        /// <summary>
        /// ["<c>SPOT</c>"] Redeem to spot account
        /// </summary>
        [Map("SPOT")]
        Spot,
        /// <summary>
        /// ["<c>FLEXIBLE</c>"] Redeem to flexible product
        /// </summary>
        [Map("FLEXIBLE")]
        Flexible,
    }
}

