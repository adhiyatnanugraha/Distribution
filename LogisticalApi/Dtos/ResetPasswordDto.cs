namespace LogisticalApi.Dtos
{
    public class ResetPasswordDto
    {
        public string NewPassword { get; set; }
        public string PasswordConfirmation { get; set; }
        public string? PasswordResetToken { get; set; }
        public DateTime? ResetTokenExpires { get; set; }
    }
}
