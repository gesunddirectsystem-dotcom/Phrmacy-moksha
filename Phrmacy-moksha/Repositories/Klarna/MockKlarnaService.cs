using Pharmacy_management_system.DTOs;

namespace Pharmacy_management_system.Services
{
    public class MockKlarnaService : IKlarnaService
    {
        private readonly ILogger<MockKlarnaService> _logger;

        public MockKlarnaService(ILogger<MockKlarnaService> logger)
        {
            _logger = logger;
        }

        public async Task<KlarnaSessionResponse> CreateSessionAsync(KlarnaPaymentRequestDto request)
        {
            _logger.LogInformation("🔹 MOCK: Creating Klarna session for user {UserId}", request.UserId);

            // محاكاة response من Klarna
            await Task.Delay(100); // محاكاة latency

            return new KlarnaSessionResponse
            {
                SessionId = $"mock_session_{Guid.NewGuid()}",
                ClientToken = $"mock_client_token_{Guid.NewGuid()}",
                PaymentMethods = new List<KlarnaPaymentMethod>
                {
                    new() { Identifier = "pay_later", Name = "Pay Later" },
                    new() { Identifier = "pay_now", Name = "Pay Now" }
                }
            };
        }

        public async Task<KlarnaOrderResponse> CreateOrderAsync(string authorizationToken, KlarnaPaymentRequestDto request)
        {
            _logger.LogInformation("🔹 MOCK: Creating order with token {Token}", authorizationToken);

            await Task.Delay(150);

            return new KlarnaOrderResponse
            {
                OrderId = $"mock_order_{Guid.NewGuid()}",
                Status = "authorized",
                FraudStatus = "ACCEPTED"
            };
        }

        public async Task<KlarnaOrderResponse> GetOrderAsync(string orderId)
        {
            _logger.LogInformation("🔹 MOCK: Getting order status for {OrderId}", orderId);

            await Task.Delay(100);

            return new KlarnaOrderResponse
            {
                OrderId = orderId,
                Status = "captured",
                FraudStatus = "ACCEPTED"
            };
        }

        public async Task<bool> CapturePaymentAsync(string orderId, decimal amount)
        {
            _logger.LogInformation("🔹 MOCK: Capturing payment {OrderId} for amount {Amount}", orderId, amount);

            await Task.Delay(100);
            return true; // محاكاة نجاح العملية
        }

        public async Task<bool> CancelPaymentAsync(string orderId)
        {
            _logger.LogInformation("🔹 MOCK: Cancelling order {OrderId}", orderId);

            await Task.Delay(100);
            return true;
        }

        public async Task<bool> RefundPaymentAsync(string orderId, decimal amount)
        {
            _logger.LogInformation("🔹 MOCK: Refunding order {OrderId} amount {Amount}", orderId, amount);

            await Task.Delay(100);
            return true;
        }
    }
}