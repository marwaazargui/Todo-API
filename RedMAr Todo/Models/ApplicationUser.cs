using Microsoft.AspNetCore.Identity;

namespace RedMAr_Todo.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool IsActive { get; set; }
        public bool Enabled { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public string? ProfilePicture { get; set; }
        public string? DateFormat { get; set; }
        public string? TwoFactorSecretKey { get; set; }
        public bool RememberDevice { get; set; }
    }
}
