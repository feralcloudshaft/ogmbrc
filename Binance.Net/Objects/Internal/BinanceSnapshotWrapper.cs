// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace Binance.Net.Objects.Internal
{
    [SerializationModel]
    internal class BinanceSnapshotWrapper<T>
    {
        [JsonPropertyName("code")]
        public int Code { get; set; }
        [JsonPropertyName("msg")]
        public string Message { get; set; } = string.Empty;
        [JsonPropertyName("snapshotVos")]
        public T SnapshotData { get; set; } = default!;
    }
}
