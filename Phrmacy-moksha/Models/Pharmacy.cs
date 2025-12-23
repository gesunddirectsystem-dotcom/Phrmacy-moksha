using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using Pharmacy_system.Models;

namespace Pharmacy_management_system.Models
{
    public class Pharmacy
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(255)]
        [Column("Apothekenname")]
        public string PharmacyName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Column("Postleitzahl")]
        public string PostalCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ApiKey { get; set; } = string.Empty;

        [Required]
        public bool IsApiActive { get; set; } = false;

        [StringLength(255)]
        public string? WebsiteUrl { get; set; }

        [StringLength(255)]
        public string? PhoneNumber { get; set; }

        [StringLength(255)]
        public string? Email { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }

        [StringLength(500)]
        public string? LogoUrl { get; set; }

        public ICollection<Pharmacist>? Pharmacists { get; set; }
        public ICollection<Delivery>?  deliveries { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

       
    }
}
