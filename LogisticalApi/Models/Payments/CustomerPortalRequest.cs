using System.ComponentModel.DataAnnotations;

namespace LogisticalApi.Models.Payments
{
    public class CustomerPortalRequest
    {
        [Required]
        public string ReturnUrl { get; set; }
    }
}
