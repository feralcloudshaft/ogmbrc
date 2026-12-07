// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Binance.Net.Objects.Models.Spot
{
    [SerializationModel]
    internal record BinanceListenKey
    {
        /// <summary>
        /// ["<c>listenKey</c>"] The listen key.
        /// </summary>
        [JsonPropertyName("listenKey")]
        public string ListenKey { get; set; } = string.Empty;
    }
}

