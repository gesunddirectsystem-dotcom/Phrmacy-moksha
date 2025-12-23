namespace Pharmacy_management_system.DTOs
{
    public class PaymentDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long? CreditId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string PaymentStatus { get; set; } = "pending";
        public string PaymentMethod { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreatePaymentDto
    {
        public long UserId { get; set; }
        public long? CreditId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string PaymentMethod { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class UpdatePaymentDto
    {
        public long? CreditId { get; set; }
        public decimal? Amount { get; set; }
        public string? Currency { get; set; }
        public string? PaymentStatus { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Description { get; set; }
    }


}