using Microsoft.Extensions.Options;
using Pharmacy_management_system.DTOs;
using System.Text;
using System.Text.Json;

namespace Pharmacy_management_system.Services
{
    public class KlarnaService : IKlarnaService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<KlarnaService> _logger;
        private readonly KlarnaSettings _klarnaSettings;

        public KlarnaService(HttpClient httpClient, IConfiguration configuration, ILogger<KlarnaService> logger, IOptions<KlarnaSettings> klarnaSettings)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _klarnaSettings = klarnaSettings.Value;

            _logger.LogInformation("🔧 Initializing KlarnaService with BaseUrl: {BaseUrl}", _klarnaSettings.BaseUrl);

            // إعداد authentication لـ Klarna
            var username = _klarnaSettings.Username;
            var password = _klarnaSettings.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                _logger.LogWarning("⚠️ Klarna credentials are not set in configuration");
            }
            else
            {
                var base64Auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", base64Auth);
                _logger.LogInformation("✅ Klarna authentication configured");
            }

            _httpClient.BaseAddress = new Uri(_klarnaSettings.BaseUrl);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "PharmacySystem/1.0");
        }

        public async Task<KlarnaSessionResponse> CreateSessionAsync(KlarnaPaymentRequestDto request)
        {
            try
            {
                _logger.LogInformation("🔹 Creating Klarna session for amount: {Amount} {Currency}", request.Amount, request.Currency);

                var klarnaRequest = new
                {
                    purchase_country = request.Country,
                    purchase_currency = request.Currency,
                    locale = request.Locale,
                    order_amount = (int)(request.Amount * 100), // تحويل لـ cents
                    order_tax_amount = 0,
                    order_lines = request.OrderLines.Select(ol => new
                    {
                        name = ol.Name,
                        quantity = ol.Quantity,
                        unit_price = (int)(ol.UnitPrice * 100),
                        total_amount = (int)(ol.TotalAmount * 100),
                        type = ol.Type
                    }),
                    merchant_urls = new
                    {
                        success = $"{_configuration["BaseUrl"]}/api/payments/klarna/success",
                        cancel = $"{_configuration["BaseUrl"]}/api/payments/klarna/cancel",
                        error = $"{_configuration["BaseUrl"]}/api/payments/klarna/error"
                    }
                };

                _logger.LogDebug("📤 Sending request to Klarna: {Url}", "/payments/v1/sessions");

                var response = await _httpClient.PostAsJsonAsync("/payments/v1/sessions", klarnaRequest);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("❌ Klarna API error: {StatusCode} - {Error}", response.StatusCode, errorContent);
                    response.EnsureSuccessStatusCode();
                }

                var content = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("📥 Klarna response: {Response}", content);

                var sessionResponse = JsonSerializer.Deserialize<KlarnaSessionResponse>(content) ?? throw new Exception("Failed to deserialize Klarna response");

                _logger.LogInformation("✅ Klarna session created successfully: {SessionId}", sessionResponse.SessionId);

                return sessionResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error creating Klarna session");
                throw;
            }
        }

        public async Task<KlarnaOrderResponse> CreateOrderAsync(string authorizationToken, KlarnaPaymentRequestDto request)
        {
            try
            {
                _logger.LogInformation("🔹 Creating Klarna order with auth token: {Token}", authorizationToken);

                var klarnaRequest = new
                {
                    purchase_country = request.Country,
                    purchase_currency = request.Currency,
                    locale = request.Locale,
                    order_amount = (int)(request.Amount * 100),
                    order_tax_amount = 0,
                    order_lines = request.OrderLines.Select(ol => new
                    {
                        name = ol.Name,
                        quantity = ol.Quantity,
                        unit_price = (int)(ol.UnitPrice * 100),
                        total_amount = (int)(ol.TotalAmount * 100),
                        type = ol.Type
                    }),
                    merchant_urls = new
                    {
                        success = $"{_configuration["BaseUrl"]}/api/payments/klarna/success",
                        cancel = $"{_configuration["BaseUrl"]}/api/payments/klarna/cancel",
                        error = $"{_configuration["BaseUrl"]}/api/payments/klarna/error"
                    }
                };

                var url = $"/payments/v1/authorizations/{authorizationToken}/order";
                _logger.LogDebug("📤 Sending request to Klarna: {Url}", url);

                var response = await _httpClient.PostAsJsonAsync(url, klarnaRequest);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("❌ Klarna API error: {StatusCode} - {Error}", response.StatusCode, errorContent);
                    response.EnsureSuccessStatusCode();
                }

                var content = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("📥 Klarna order response: {Response}", content);

                var orderResponse = JsonSerializer.Deserialize<KlarnaOrderResponse>(content) ?? throw new Exception("Failed to deserialize Klarna order response");

                _logger.LogInformation("✅ Klarna order created successfully: {OrderId}, Status: {Status}", orderResponse.OrderId, orderResponse.Status);

                return orderResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error creating Klarna order");
                throw;
            }
        }

        public async Task<KlarnaOrderResponse> GetOrderAsync(string orderId)
        {
            try
            {
                _logger.LogInformation("🔹 Getting Klarna order status: {OrderId}", orderId);

                var url = $"/ordermanagement/v1/orders/{orderId}";
                _logger.LogDebug("📤 Sending request to Klarna: {Url}", url);

                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("❌ Klarna API error: {StatusCode} - {Error}", response.StatusCode, errorContent);
                    response.EnsureSuccessStatusCode();
                }

                var content = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("📥 Klarna order status response: {Response}", content);

                var orderResponse = JsonSerializer.Deserialize<KlarnaOrderResponse>(content) ?? throw new Exception("Failed to deserialize Klarna order");

                _logger.LogInformation("✅ Klarna order status retrieved: {OrderId}, Status: {Status}", orderResponse.OrderId, orderResponse.Status);

                return orderResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error getting Klarna order");
                throw;
            }
        }

        public async Task<bool> CapturePaymentAsync(string orderId, decimal amount)
        {
            try
            {
                _logger.LogInformation("🔹 Capturing payment for order: {OrderId}, amount: {Amount}", orderId, amount);

                var captureRequest = new
                {
                    captured_amount = (int)(amount * 100)
                };

                var url = $"/ordermanagement/v1/orders/{orderId}/captures";
                _logger.LogDebug("📤 Sending request to Klarna: {Url}", url);

                var response = await _httpClient.PostAsJsonAsync(url, captureRequest);

                _logger.LogInformation("✅ Capture payment response: {StatusCode}", response.StatusCode);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error capturing Klarna payment for order: {OrderId}", orderId);
                return false;
            }
        }

        public async Task<bool> CancelPaymentAsync(string orderId)
        {
            try
            {
                _logger.LogInformation("🔹 Cancelling payment for order: {OrderId}", orderId);

                var url = $"/ordermanagement/v1/orders/{orderId}/cancel";
                _logger.LogDebug("📤 Sending request to Klarna: {Url}", url);

                var response = await _httpClient.PostAsync(url, null);

                _logger.LogInformation("✅ Cancel payment response: {StatusCode}", response.StatusCode);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error canceling Klarna payment for order: {OrderId}", orderId);
                return false;
            }
        }

        public async Task<bool> RefundPaymentAsync(string orderId, decimal amount)
        {
            try
            {
                _logger.LogInformation("🔹 Refunding payment for order: {OrderId}, amount: {Amount}", orderId, amount);

                var refundRequest = new
                {
                    refunded_amount = (int)(amount * 100)
                };

                var url = $"/ordermanagement/v1/orders/{orderId}/refunds";
                _logger.LogDebug("📤 Sending request to Klarna: {Url}", url);

                var response = await _httpClient.PostAsJsonAsync(url, refundRequest);

                _logger.LogInformation("✅ Refund payment response: {StatusCode}", response.StatusCode);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error refunding Klarna payment for order: {OrderId}", orderId);
                return false;
            }
        }
    }
}