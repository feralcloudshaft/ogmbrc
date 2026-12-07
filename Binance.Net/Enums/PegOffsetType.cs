// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Attributes;

namespace Binance.Net.Enums
{
    /// <summary>
    /// Peg offset type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<PegOffsetType>))]
    public enum PegOffsetType
    {
        /// <summary>
        /// ["<c>PRICE_LEVEL</c>"] Price level
        /// </summary>
        [Map("PRICE_LEVEL")]
        PriceLevel
    }
}

