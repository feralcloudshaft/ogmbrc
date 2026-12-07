// free signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace Binance.Net.Objects.Internal
{
    internal class BinanceSocketMessage
    {
        [JsonPropertyName("method")]
        public string Method { get; set; } = string.Empty;

        [JsonPropertyName("id")]
        public int Id { get; set; }
    }

    [SerializationModel]
    internal class BinanceSocketRequest : BinanceSocketMessage
    {
        [JsonPropertyName("params")]
        public string[] Params { get; set; } = Array.Empty<string>();
    }

    [SerializationModel]
    internal class BinanceSocketQuery : BinanceSocketMessage
    {
        [JsonPropertyName("params")]
        public Parameters Params { get; set; } = new Parameters(BinanceExchange._parameterSerializationSettings);
    }
}
