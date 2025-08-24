namespace LogisticalApi.Models.Settings
{
    public class SftpInboundSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ShipmentInboundDir { get; set; }
        public string BookingInboundDir { get; set; }
        public string OrganizationInboundDir { get; set; }
        public string CompanyInboundDir { get; set; }
        public string ConsolInboundDir { get; set; }
        public string FinanceInboundDir { get; set; }
        public string PoOutRmDir { get; set; }
    }
}
