using System.Text.Json.Serialization;

namespace PhrmacyV2.Dto
{
    public class KlarnaSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool TestMode { get; set; }
    }

    public class KlarnaSessionResponse
    {
        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = string.Empty;
        
        [JsonPropertyName("client_token")]
        public string ClientToken { get; set; } = string.Empty;
        
        [JsonPropertyName("payment_method_categories")]
        public List<KlarnaPaymentMethod> PaymentMethods { get; set; } = new();
    }

    public class KlarnaPaymentMethod
    {
        [JsonPropertyName("identifier")]
        public string Identifier { get; set; } = string.Empty;
        
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }

    public class KlarnaOrderResponse
    {
        [JsonPropertyName("order_id")]
        public string OrderId { get; set; } = string.Empty;
        
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
        
        [JsonPropertyName("fraud_status")]
        public string FraudStatus { get; set; } = string.Empty;
    }

    public class KlarnaPaymentRequestDto
    {
        public long UserId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string Country { get; set; } = "US";
        public string Locale { get; set; } = "en-US";
        public List<KlarnaOrderLine> OrderLines { get; set; } = new();
        public KlarnaCustomer? Customer { get; set; }
        public string? Description { get; set; }
    }

    public class KlarnaOrderLine
    {
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public string Type { get; set; } = "physical";
    }

    public class KlarnaCustomer
    {
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public KlarnaAddress? BillingAddress { get; set; }
        public KlarnaAddress? ShippingAddress { get; set; }
    }

    public class KlarnaAddress
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    public class KlarnaConfirmationDto
    {
        public string AuthorizationToken { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
    }
}