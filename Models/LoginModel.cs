using System.ComponentModel.DataAnnotations;

namespace TVCARE_BACKEND.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Username là bắt buộc")]

        public string Username { get; set; }

        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
