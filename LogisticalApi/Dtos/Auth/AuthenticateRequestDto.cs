using System.ComponentModel.DataAnnotations;

namespace LogisticalApi.Dtos.Auth
{
    public class AuthenticateRequestDto
    {
        [Required]
        public string Email { get; init; }

        [Required]
        public string Password { get; set; }
        // [Required]
        // public string OrganizationCode { get; set; }
    }
}
