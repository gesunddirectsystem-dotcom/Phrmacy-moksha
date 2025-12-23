using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Pharmacy_management_system.Dto;

namespace Pharmacy_system.Dto
{
    public class ProductDto
    {
        // البيانات اللي بتدخلها انت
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
        public bool WebshopImport { get; set; }

        // البيانات اللي بتيجي من API
        public string? Description { get; set; }
        public string? MandatoryInfo { get; set; }
        public string? Ingredients { get; set; }
        public string? InciIngredients { get; set; }

        // جميع الصور من API
        public List<string>? IxxilonImages { get; set; }

        // الـ PDFs من API
        public List<string>? IxxilonPdfs { get; set; }

        public bool HasIxxilonData { get; set; }
        public DateTime? LastIxxilonUpdate { get; set; }

        // الصور الإضافية اللي ممكن تضيفها انت
        public List<string>? ImagePaths { get; set; }
        public List<ReviewDto>? ReviewDtos { get; set; }
    }


    public class CreateProductDto
    {
        [Required]
        public string PZN { get; set; } = string.Empty; // ده بيجيلك من API

        [Required]
        public string ArtBez { get; set; } = string.Empty; // ده بتدخله انت

        public string? Hersteller { get; set; } // ده بتدخله انت

        [Required]
        public decimal Menge { get; set; } // ده بتدخله انت

        public string? Mengeneinheit { get; set; } // ده بتدخله انت

        public string? Dar { get; set; } // ده بتدخله انت

        [Required]
        public decimal ApoVK { get; set; } // ده بتدخله انت (السعر)

        public string? AKZ { get; set; } // ده بتدخله انت

        [Required]
        public int Bestand { get; set; } = 0; // ده بتدخله انت (الكمية)

        [Required]
        public bool WebshopImport { get; set; } = true; // ده بتدخله انت

        // مش محتاج تدخل حاجة من دول - هتجيلك من API
        // Description, MandatoryInfo, Ingredients, InciIngredients
        // كل الـ Images والـ PDFs

        public List<string>? ImagePaths { get; set; } // للصور الإضافية اللي ممكن تضيفها انت
    }

    public class UpdateProductDto
    {
        [Required]
        public string PZN { get; set; } = string.Empty;
        [Required]
        public string ArtBez { get; set; } = string.Empty;
        public string? Hersteller { get; set; }
        [Required]
        public decimal Menge { get; set; }
        public string? Mengeneinheit { get; set; }
        public string? Dar { get; set; }
        [Required]
        public decimal ApoVK { get; set; }
        public string? AKZ { get; set; }
        [Required]
        public int Bestand { get; set; } = 0;
        [Required]
        public bool WebshopImport { get; set; } = true;
        public bool UpdateIxxilonData { get; set; } = false; // اختيار لتحديث بيانات Ixxilon
        public List<string>? ImagePaths { get; set; }
    }

    public class TopCompanyDto
    {
        public string Hersteller { get; set; }
        public int ProductCount { get; set; }
    }

        public class ProductDTOO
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
            public bool WebshopImport { get; set; }
            public string? Description { get; set; }
            public string? Image1Url { get; set; }
            public double AverageRating { get; set; }
            public int ReviewCount { get; set; }
       
    }

}


