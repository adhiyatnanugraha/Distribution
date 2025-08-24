using System;

namespace LogisticalApi.Models
{
    public record IFBNews

    {
        public Guid Id { get; set; }
        public string url { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public DateTime news_date { get; set; }
        //public DateTime created_at { get; init; }
    }
}
