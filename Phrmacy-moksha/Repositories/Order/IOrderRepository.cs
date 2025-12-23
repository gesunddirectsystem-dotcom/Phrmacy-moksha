using Pharmacy_system.DTOs;
using Pharmacy_system.Models;

namespace Pharmacy_system.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(CreateOrderDto orderDto);
        Task<OrderDto> GetOrderByIdAsync(long orderId);
        Task<List<OrderDto>> GetOrdersByUserIdAsync(long userId);
        Task<List<OrderDto>> GetAllOrdersAsync();
        Task<Order> UpdateOrderStatusAsync(long orderId, string status);
        Task<bool> DeleteOrderAsync(long orderId);
        Task<Order> UpdatePaymentStatusAsync(long orderId, string paymentStatus);

        // Dashboard / Pharmacy-specific
        Task<List<OrderDto>> GetOrdersByStatusAsync(string orderStatus);
        Task<int> GetCompletedPaidOrdersCountAsync();
        Task<List<OrderDto>> GetOrdersByPharmacyIdAsync(long pharmacyId);
        Task<List<OrderDto>> GetOrdersByPharmacyAndStatusAsync(long pharmacyId, string status);
        Task<List<OrderDto>> SearchOrdersByPharmacyAsync(long pharmacyId, string term);
    }
}
