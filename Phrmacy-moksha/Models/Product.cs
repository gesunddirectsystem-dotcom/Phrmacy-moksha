// تأكد من وجود كل هذه الحقول في الـ Product model
using Pharmacy_management_system.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy_system.Models
{
    public class Product
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(20)]
        public string PZN { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string ArtBez { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Hersteller { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,3)")]
        public decimal Menge { get; set; }

        [StringLength(10)]
        public string? Mengeneinheit { get; set; }

        [StringLength(20)]
        public string? Dar { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal ApoVK { get; set; }

        [StringLength(10)]
        public string? AKZ { get; set; }

        [Required]
        public int Bestand { get; set; }

        [Required]
        public bool WebshopImport { get; set; }
        public string? Description { get; set; }
        public string? MandatoryInfo { get; set; }
        public string? Ingredients { get; set; }
        public string? InciIngredients { get; set; }

        public string? Image1Url { get; set; }
        public string? Image2Url { get; set; }
        public string? Image3Url { get; set; }
        public string? Image4Url { get; set; }
        public string? Image5Url { get; set; }
        public string? Image6Url { get; set; }
        public string? Image7Url { get; set; }
        public string? Image8Url { get; set; }

        public string? Pdf1Url { get; set; }
        public string? Pdf2Url { get; set; }
        public string? Pdf3Url { get; set; }
        public string? Pdf4Url { get; set; }
        public string? Pdf5Url { get; set; }
        public string? Pdf6Url { get; set; }
        public string? Pdf7Url { get; set; }
        public string? Pdf8Url { get; set; }

        public DateTime? LastIxxilonUpdate { get; set; }
        public bool HasIxxilonData { get; set; }

        // الحقول القديمة
        public List<string> ImagePath { get; set; } = new List<string>();
        public ICollection<Review>? Reviews { get; set; }



        public List<Order> Orders { get; set; } = new List<Order>();

    }
}