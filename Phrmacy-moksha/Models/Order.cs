using Pharmacy_management_system.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using YourNamespace.Models;

namespace Pharmacy_system.Models
{
    public class Order
    {
        [Key]
        public long Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        public string OrderStatus { get; set; } = "Pending";

        public string? PaymentMethod { get; set; }

        public string PaymentStatus { get; set; } = "Pending";

        [Required]
        public string UserAddress { get; set; } = string.Empty;

        public DateTime? DateExpected { get; set; }
        public DateTime? DateActual { get; set; }
        public string? Notes { get; set; }
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }

        // علاقة مع المستخدم
        [Required]
        public long UserId { get; set; }

        [JsonIgnore]
        public User? User { get; set; }

        // علاقة Many-to-Many مع المنتجات عبر OrderProduct
        public List<Product> Products { get; set; } = new List<Product>();

        public string PdfPath { get; set; } = string.Empty;

        public long PharmacyId { get; set; }

        [JsonIgnore]
        public Pharmacy? Pharmacy { get; set; }
    }
}