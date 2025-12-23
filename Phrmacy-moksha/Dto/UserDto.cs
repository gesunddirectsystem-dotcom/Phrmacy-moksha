using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pharmacy_management_system.Dtos
{
    // DTO for creating a new user
    public class UserCreateDto
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? PhoneNumber { get; set; }

        [StringLength(20, ErrorMessage = "Postal code cannot exceed 20 characters")]
        public string? PostalCode { get; set; }
    }

    // DTO for updating an existing user
    public class UserUpdateDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public long Id { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
        public string? PasswordHash { get; set; } // Optional for updates

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? PhoneNumber { get; set; }

        [StringLength(20, ErrorMessage = "Postal code cannot exceed 20 characters")]
        public string? PostalCode { get; set; }

        [Required(ErrorMessage = "Email confirmation status is required")]
        public bool EmailConfirmed { get; set; }

        public string? EmailActivationCode { get; set; }
    }

    // DTO for reading user data (without relations)
    public class UserReadDto
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? PostalCode { get; set; }
        public bool EmailConfirmed { get; set; }
        public int OrderCount { get; set; }
        public int CartCount { get; set; }
        public int FavoriteCount { get; set; }
        public int CreditCount { get; set; }
        public int PaymentCount { get; set; }
    }

    // DTO for reading user data with all related collections
    public class UserReadWithRelationsDto
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? PostalCode { get; set; }
        public bool EmailConfirmed { get; set; }
        public List<OrderReadDto> Orders { get; set; } = new List<OrderReadDto>();
        public List<CartReadDto> Carts { get; set; } = new List<CartReadDto>();
        public List<FavoriteReadDto> Favorites { get; set; } = new List<FavoriteReadDto>();
        public List<CreditReadDto> Credits { get; set; } = new List<CreditReadDto>();
        public List<PaymentReadDto> Payments { get; set; } = new List<PaymentReadDto>();
    }

    // DTO for Order
    public class OrderReadDto
    {
        public long Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? PaymentMethod { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        public string DeliveryStatus { get; set; } = string.Empty;
        public DateTime? DeliveryDateExpected { get; set; }
        public DateTime? DeliveryDateActual { get; set; }
        public string? Notes { get; set; }
        // Note: Products list omitted due to missing Product model
    }



    // DTO for Favorite
    public class FavoriteReadDto
    {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public long UserId { get; set; }
        public string? UserFullName { get; set; }
    }

    // DTO for Credit
    public class CreditReadDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string CardHolderName { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty; // Masked in repository
        public string CardType { get; set; } = string.Empty;
        public int ExpiryYear { get; set; }
        public int ExpiryMonth { get; set; }
    }

    // DTO for Payment
    public class PaymentReadDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long? CreditId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}