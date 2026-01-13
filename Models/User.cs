using Microsoft.AspNetCore.Identity;

namespace MINI64_BACKEND.models
{
    public class User : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Initials { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Address { get; set; }
        public string? FirebaseUid { get; set; }

        public bool IsGuest { get; set; } = true;
    }
}
