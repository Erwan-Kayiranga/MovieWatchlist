using Microsoft.AspNetCore.Identity;

namespace MovieWatchlist.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLoginAt { get; set; }

        // Optional: force user to change password next time they sign in
        public bool MustChangePassword { get; set; } = false;
    }
}