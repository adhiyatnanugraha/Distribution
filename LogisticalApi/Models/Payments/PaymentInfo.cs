namespace LogisticalApi.Models.Payments
{
    public class PaymentInfo
    {
        public string CustomerId { get; set; }
        public string PriceId { get; set; }
        public string subsType { get; set; }
        public DateTime expDate { get; set; }
        public string Status { get; set; }
    }
}
