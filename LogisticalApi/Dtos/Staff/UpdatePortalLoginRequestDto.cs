using System.ComponentModel.DataAnnotations;

namespace LogisticalApi.Dtos.Staff
{
    public class UpdatePortalLoginRequestDto
    {
        [Required]
        public string PortalLogin { get; set; }
    }
}
