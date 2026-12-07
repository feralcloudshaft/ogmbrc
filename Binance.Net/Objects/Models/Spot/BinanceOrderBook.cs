// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using Binance.Net.Interfaces;

namespace Binance.Net.Objects.Models.Spot
{
    /// <summary>
    /// The order book for an asset.
    /// </summary>
    [SerializationModel]
    public record BinanceOrderBook : IBinanceOrderBook
    {
        /// <summary>
        /// ["<c>s</c>"] The symbol of the order book 
        /// </summary>
        [JsonPropertyName("s")]
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>lastUpdateId</c>"] The ID of the last update
        /// </summary>
        [JsonPropertyName("lastUpdateId")]
        public long LastUpdateId { get; set; }

        /// <summary>
        /// ["<c>bids</c>"] The list of bids
        /// </summary>
        [JsonPropertyName("bids")]
        public BinanceOrderBookEntry[] Bids { get; set; } = Array.Empty<BinanceOrderBookEntry>();

        /// <summary>
        /// ["<c>asks</c>"] The list of asks
        /// </summary>
        [JsonPropertyName("asks")]
        public BinanceOrderBookEntry[] Asks { get; set; } = Array.Empty<BinanceOrderBookEntry>();
    }
}

