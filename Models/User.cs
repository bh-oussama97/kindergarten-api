using System.ComponentModel.DataAnnotations;

namespace KindergartenApi.Models
{
    public class User
    {
        [Key]
        public string Id { get; set; } = "u_" + Guid.NewGuid().ToString().Substring(0, 8);
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = "parent"; // admin, owner, teacher, parent
        public string? Region { get; set; }
        public string? SubscriptionStatus { get; set; } // active, inactive
        public string? ChildName { get; set; }
    }

    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = "parent";
        public string? Region { get; set; }
        public string? ChildName { get; set; }
    }
}
