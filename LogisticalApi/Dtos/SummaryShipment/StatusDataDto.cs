namespace LogisticalApi.Dtos.SummaryShipment
{
    public record StatusDataDto
    {

        public Guid Id { get; set; }
        public string HEXCODE { get; set; }
        public string NAME { get; set; }
    }


}