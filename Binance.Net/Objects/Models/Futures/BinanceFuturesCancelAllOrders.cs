// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Binance.Net.Objects.Models.Futures
{
    /// <summary>
    /// The result of cancel all orders
    /// </summary>
    [SerializationModel]
    public record BinanceFuturesCancelAllOrders
    {
        /// <summary>
        /// ["<c>code</c>"] The execution code
        /// </summary>
        [JsonPropertyName("code")]
        public int Code { get; set; }

        /// <summary>
        /// ["<c>msg</c>"] The execution message
        /// </summary>
        [JsonPropertyName("msg")]
        public string Message { get; set; } = string.Empty;
    }
}

