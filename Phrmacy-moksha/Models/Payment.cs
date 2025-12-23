using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using YourNamespace.Models;

namespace Pharmacy_management_system.Models
{
    public class Payment
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public long UserId { get; set; }

        [ForeignKey("Credit")]
        public long? CreditId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [MaxLength(10)]
        public string Currency { get; set; } = "USD";

        [MaxLength(20)]
        public string PaymentStatus { get; set; } = "pending";

        [MaxLength(30)]
        public string PaymentMethod { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? StripePaymentIntentId { get; set; }

        // حقول Klarna الجديدة
        [MaxLength(255)]
        public string? KlarnaOrderId { get; set; }

        [MaxLength(255)]
        public string? KlarnaSessionId { get; set; }

        [MaxLength(50)]
        public string? KlarnaPaymentMethod { get; set; }

        [MaxLength(255)]
        public string? AuthorizationToken { get; set; }

        [MaxLength(500)]
        public string? RedirectUrl { get; set; }

        [MaxLength(500)]
        public string? ConfirmationUrl { get; set; }

        [MaxLength(1000)]
        public string? KlarnaResponse { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public virtual User User { get; set; } = null!;
        public virtual Credit? Credit { get; set; }
    }
}