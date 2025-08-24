using Newtonsoft.Json;

namespace LogisticalApi.Models.SSEResponse
{
    public class ApiResponse
    {
        [JsonProperty("data")]
        public SSEData SSEData { get; set; }

        [JsonProperty("msg")]
        public string Msg { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }
    }
}
