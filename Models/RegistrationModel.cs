namespace TVCARE_BACKEND.Models
{
    using System.ComponentModel.DataAnnotations;

    public class RegistrationModel
    {
        [Required(ErrorMessage = "Username là bắt buộc")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [MinLength(6, ErrorMessage = "Mật khẩu ít nhất 6 ký tự")]
        public string Password { get; set; } = string.Empty;
        public string? Initials { get; set; }


        public string? Role { get; set; } 
    }

}
