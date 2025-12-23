using System.ComponentModel.DataAnnotations;

namespace YourNamespace.Models
{
    public class SystemAdmin
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string? Token { get; set; }
    }
}
