using System.ComponentModel.DataAnnotations;

namespace Pharmacy_management_system.Dtos
{
    // DTO for creating a new cart item
    public class CartCreateDto
    {
        [Required(ErrorMessage = "Product ID is required")]
        public long ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        public long UserId { get; set; }
    }

    // DTO for updating an existing cart item
    public class CartUpdateDto
    {
        [Required(ErrorMessage = "Cart ID is required")]
        public long Id { get; set; }

        [Required(ErrorMessage = "Product ID is required")]
        public long ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        public long UserId { get; set; }
    }

    // DTO for reading cart item data
    public class CartReadDto
    {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public long UserId { get; set; }
        public string? UserFullName { get; set; } // Optional: include user info for display
    }
}