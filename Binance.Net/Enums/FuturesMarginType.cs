// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Attributes;

namespace Binance.Net.Enums
{
    /// <summary>
    /// Type of Margin
    /// </summary>
    [JsonConverter(typeof(EnumConverter<FuturesMarginType>))]
    public enum FuturesMarginType
    {
        /// <summary>
        /// ["<c>ISOLATED</c>"] Isolated margin
        /// </summary>
        [Map("ISOLATED", "isolated")]
        Isolated,
        /// <summary>
        /// Crossed margin
        /// </summary>
        [Map("CROSSED", "cross")]
        Cross
    }
}

