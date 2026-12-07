// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace Binance.Net.Objects.Sockets
{
    [SerializationModel]
    internal class BinanceSocketQueryResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
    }
}
