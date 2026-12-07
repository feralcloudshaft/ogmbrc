// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using Binance.Net.Interfaces;

namespace Binance.Net.Objects.Models.Futures.Socket
{
    /// <summary>
    /// The order book for a asset
    /// </summary>
    public record BinanceFuturesStreamMinimalBookUpdate
    {
        /// <summary>
        /// ["<c>b</c>"] The list of diff bids
        /// </summary>
        [JsonPropertyName("b")]
        public BinanceOrderBookEntry[] Bids { get; set; } = Array.Empty<BinanceOrderBookEntry>();

        /// <summary>
        /// ["<c>a</c>"] The list of diff asks
        /// </summary>
        [JsonPropertyName("a")]
        public BinanceOrderBookEntry[] Asks { get; set; } = Array.Empty<BinanceOrderBookEntry>();
    }
}

