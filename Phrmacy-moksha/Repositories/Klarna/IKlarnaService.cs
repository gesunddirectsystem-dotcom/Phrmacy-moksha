using Pharmacy_management_system.DTOs;

public interface IKlarnaService
{
    Task<KlarnaSessionResponse> CreateSessionAsync(KlarnaPaymentRequestDto request);
    Task<KlarnaOrderResponse> CreateOrderAsync(string authorizationToken, KlarnaPaymentRequestDto request);
    Task<KlarnaOrderResponse> GetOrderAsync(string orderId);
    Task<bool> CapturePaymentAsync(string orderId, decimal amount);
    Task<bool> CancelPaymentAsync(string orderId);
    Task<bool> RefundPaymentAsync(string orderId, decimal amount);
}
