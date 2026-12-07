// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Attributes;

namespace Binance.Net.Enums
{
    /// <summary>
    /// The direction to change futures margin
    /// </summary>
    [JsonConverter(typeof(EnumConverter<FuturesMarginChangeDirectionType>))]
    public enum FuturesMarginChangeDirectionType
    {
        /// <summary>
        /// ["<c>1</c>"] Add margin
        /// </summary>
        [Map("1")]
        Add,
        /// <summary>
        /// ["<c>2</c>"] Reduce Margin
        /// </summary>
        [Map("2")]
        Reduce
    }
}

