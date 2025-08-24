using Newtonsoft.Json;

namespace LogisticalApi.Models.SSEResponse
{
    public class SSELineDataList
    {
        [JsonProperty("properties")]
        public SSEProperties Properties { get; set; }

        [JsonProperty("currentContent")]
        public double? CurrentContent { get; set; }

        [JsonProperty("lastContent")]
        public double? LastContent { get; set; }

        [JsonProperty("absolute")]
        public double? Absolute { get; set; }

        [JsonProperty("percentage")]
        public double? Percentage { get; set; }

        [JsonProperty("dataItemTypeName")]
        public string DataItemTypeName { get; set; }


    }
}