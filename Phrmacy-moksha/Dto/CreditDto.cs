namespace Pharmacy_management_system.Dto
{
    public class CreditDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string CardHolderName { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string CardType { get; set; } = string.Empty;
        public int ExpiryYear { get; set; }
        public int ExpiryMonth { get; set; }
    }
}
