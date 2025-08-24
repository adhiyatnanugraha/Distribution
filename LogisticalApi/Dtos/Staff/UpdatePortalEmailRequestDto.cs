using System.ComponentModel.DataAnnotations;

namespace LogisticalApi.Dtos.Staff
{
    public class UpdatePortalEmailRequestDto
    {
        [EmailAddress]
        [Required]
        public string PortalEmail { get; set; }
    }
}
