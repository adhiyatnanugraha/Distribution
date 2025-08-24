using Newtonsoft.Json;

namespace LogisticalApi.Models.SSEResponse
{
    public class SSEProperties
    {
        [JsonProperty("weighting_EN")]
        public string Weighting_EN { get; set; }

        [JsonProperty("unit_ZH")]
        public string Unit_ZH { get; set; }

        [JsonProperty("lineName_ZH")]
        public string LineName_ZH { get; set; }

        [JsonProperty("lineName_EN")]
        public string LineName_EN { get; set; }

        [JsonProperty("weighting_ZH")]
        public string Weighting_ZH { get; set; }

        [JsonProperty("unit_EN")]
        public string Unit_EN { get; set; }
    }
}
