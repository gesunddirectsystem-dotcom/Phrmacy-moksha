using Pharmacy_management_system.Models;
using Pharmacy_system.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YourNamespace.Models
{
    public class User
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        
        public string? PostalCode { get; set; }

        [Required]
        public bool EmailConfirmed { get; set; } = false;

        public string? EmailActivationCode { get; set; }


        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public virtual ICollection<Credit> Credits { get; set; } = new List<Credit>();
        public virtual ICollection<Payment> Payments { get; set;  }  = new List<Payment>();

    }
}
