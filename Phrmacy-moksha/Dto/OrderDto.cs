using System.ComponentModel.DataAnnotations;

namespace Pharmacy_system.DTOs
{
    public class AddProductDto
    {
        [Required]
        [StringLength(20)]
        public string PZN { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string ArtBez { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Hersteller { get; set; }

        [Required]
        public decimal Menge { get; set; }

        [StringLength(10)]
        public string? Mengeneinheit { get; set; }

        [StringLength(20)]
        public string? Dar { get; set; }

        [Required]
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

        // Images
        public string? Image1Url { get; set; }
        public string? Image2Url { get; set; }
        public string? Image3Url { get; set; }
        public string? Image4Url { get; set; }
        public string? Image5Url { get; set; }
        public string? Image6Url { get; set; }
        public string? Image7Url { get; set; }
        public string? Image8Url { get; set; }

        // PDFs
        public string? Pdf1Url { get; set; }
        public string? Pdf2Url { get; set; }
        public string? Pdf3Url { get; set; }
        public string? Pdf4Url { get; set; }
        public string? Pdf5Url { get; set; }
        public string? Pdf6Url { get; set; }
        public string? Pdf7Url { get; set; }
        public string? Pdf8Url { get; set; }
    }
    public class UserDto
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? PostalCode { get; set; }
    }


    public class CreateOrderDto
    {
        [Required]
        public long UserId { get; set; }

        [Required]
        public List<long> ProductIds { get; set; } = new List<long>();

        [Required]
        public decimal TotalAmount { get; set; }

        public string? PaymentMethod { get; set; }

        [Required]
        public string UserAddress { get; set; } = string.Empty;

        public DateTime? DateExpected { get; set; }
        public string? Notes { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }

        public long PharmacyId { get; set; }
    }

    
        public class OrderDto
        {
            public long Id { get; set; }
            public string OrderNumber { get; set; } = string.Empty;
            public string PdfPath { get; set; } = string.Empty;
            public DateTime OrderDate { get; set; }
            public decimal TotalAmount { get; set; }
            public decimal TotalPrice { get; set; }
            public int Quantity { get; set; }
            public string OrderStatus { get; set; } = string.Empty;
            public string? PaymentMethod { get; set; }
            public string PaymentStatus { get; set; } = string.Empty;
            public string UserAddress { get; set; } = string.Empty;
            public DateTime? DateExpected { get; set; }
            public DateTime? DateActual { get; set; }
            public string? Notes { get; set; }
            public long UserId { get; set; }
            public string UserName { get; set; } = string.Empty;
            public UserDto User { get; set; }
            public List<ProductDto> Products { get; set; } = new List<ProductDto>();
            public long PharmacyId { get; set; }
        }

    public class ProductDto
    {
        public long Id { get; set; }
        public string PZN { get; set; } = string.Empty;
        public string ArtBez { get; set; } = string.Empty;
        public string? Hersteller { get; set; }
        public decimal Menge { get; set; }
        public string? Mengeneinheit { get; set; }
        public string? Dar { get; set; }
        public decimal ApoVK { get; set; }
        public string? AKZ { get; set; }
        public int Bestand { get; set; }
        public string? Description { get; set; }
    }
}


