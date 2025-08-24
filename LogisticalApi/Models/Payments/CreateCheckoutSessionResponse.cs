namespace LogisticalApi.Models.Payments
{
    public class CreateCheckoutSessionResponse
	{
		public string SessionId { get; set; }
		public string PublicKey { get; set; }
		public string SessionUrl { get; set; }
		public string allSession { get; set; }
	}
}
