using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy_management_system.Models
{
    public class Credit
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string CardHolderName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string CardNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string CardType { get; set; } = string.Empty;

        [Required]
        [Range(2024, 2100)]
        public int ExpiryYear { get; set; }

        [Required]
        [Range(1, 12)]
        public int ExpiryMonth { get; set; }
    }
}
