namespace LogisticalApi.Models
{
    public record StatusData
    {
        public Guid Id { get; set; }
        public string HEXCODE { get; set; }
        public string NAME { get; set; }
    }
}
