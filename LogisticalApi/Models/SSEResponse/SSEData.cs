using Newtonsoft.Json;

namespace LogisticalApi.Models.SSEResponse
{
    public class SSEData
    {
        [JsonProperty("currentDate")]
        public string CurrentDate { get; set; }

        [JsonProperty("lastDate")]
        public string LastDate { get; set; }

        [JsonProperty("lineDataList")]
        public SSELineDataList[] SSELineDataList { get; set; }

        [JsonProperty("display")]
        public object Display { get; set; }
    }
}
