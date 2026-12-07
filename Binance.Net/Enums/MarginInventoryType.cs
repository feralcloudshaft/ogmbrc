// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Attributes;

namespace Binance.Net.Enums
{
    /// <summary>
    /// Type of margin inventory.
    /// </summary>
    [JsonConverter(typeof(EnumConverter<MarginInventoryType>))]
    public enum MarginInventoryType
    {
        /// <summary>
        /// ["<c>MARGIN</c>"] Represents a regular margin account.
        /// </summary>
        [Map("MARGIN")]
        Margin,
        /// <summary>
        /// ["<c>ISOLATED</c>"] Represents an isolated margin account.
        /// </summary>
        [Map("ISOLATED")]
        Isolated
    }
}

