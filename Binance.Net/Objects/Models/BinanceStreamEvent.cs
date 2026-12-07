// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace Binance.Net.Objects.Models
{
    /// <summary>
    /// A event received by a Binance websocket
    /// </summary>
    [SerializationModel]
    public record BinanceStreamEvent
    {
        /// <summary>
        /// ["<c>e</c>"] The type of the event
        /// </summary>
        [JsonPropertyName("e")]
        public string Event { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>E</c>"] The time the event happened
        /// </summary>
        [JsonPropertyName("E"), JsonConverter(typeof(DateTimeConverter))]
        public DateTime EventTime { get; set; }
    }
}

