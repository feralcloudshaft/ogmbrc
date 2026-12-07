// free signals: https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Attributes;

namespace Binance.Net.Enums
{
    /// <summary>
    /// Download status
    /// </summary>
    [JsonConverter(typeof(EnumConverter<DownloadStatus>))]
    public enum DownloadStatus
    {
        /// <summary>
        /// ["<c>processing</c>"] Processing
        /// </summary>
        [Map("processing")]
        Processing,
        /// <summary>
        /// ["<c>completed</c>"] Ready for download
        /// </summary>
        [Map("completed")]
        Completed
    }
}

