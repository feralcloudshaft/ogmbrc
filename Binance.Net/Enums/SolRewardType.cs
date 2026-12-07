// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Attributes;

namespace Binance.Net.Enums
{
    /// <summary>
    /// Reward type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<SolRewardType>))]
    public enum SolRewardType
    {
        /// <summary>
        /// ["<c>CLAIM</c>"] Claim
        /// </summary>
        [Map("CLAIM")]
        Claim,
        /// <summary>
        /// ["<c>DISTRIBUTE</c>"] Distribute
        /// </summary>
        [Map("DISTRIBUTE")]
        Distribute
    }
}

