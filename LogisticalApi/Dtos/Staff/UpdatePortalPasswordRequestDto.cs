using System.ComponentModel.DataAnnotations;

namespace LogisticalApi.Dtos.Staff
{
    public class UpdatePortalPasswordRequestDto
    {
        [Required]
        public string CurrentPassword { get; set; }

        [Required]
        public string NewPassword { get; set; }

        [Required]
        public string NewPasswordConfirmation { get; set; }
    }
}
