using System.ComponentModel.DataAnnotations;

namespace LogisticalApi.Models.Payments
{
    public class CreateCheckoutSessionRequest
	{
		[Required]
		public string PriceId { get; set; }
		[Required]
		public string SuccessUrl { get; set; }
		[Required]
		public string FailureUrl { get; set; }
    public string CheckoutUrl { get; set; }
    }
}
