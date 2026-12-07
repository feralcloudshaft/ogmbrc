// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace Binance.Net.Objects.Models.Spot
{
    [SerializationModel]
    internal record BinanceCheckTime
    {
        [JsonPropertyName("serverTime"), JsonConverter(typeof(DateTimeConverter))]
        public DateTime ServerTime { get; set; }
    }
}
