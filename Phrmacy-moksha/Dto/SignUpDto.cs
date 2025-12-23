namespace Pharmacy_system.Dto
{
    public class SignUpDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string PostalCode { get; set; } = string.Empty;
        public string ActivationCode { get; set; } = string.Empty;
    }
}
