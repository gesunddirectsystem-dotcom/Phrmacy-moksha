using Pharmacy_management_system.Models;

namespace Pharmacy_management_system.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task<IEnumerable<Payment>> GetAllPaymentsAsync();
        Task<Payment?> GetPaymentByIdAsync(long id);
        Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(long userId);
        Task<Payment> CreatePaymentAsync(Payment payment);
        Task<Payment> UpdatePaymentAsync(Payment payment);
        Task<bool> DeletePaymentAsync(long id);
        Task<bool> PaymentExistsAsync(long id);
    }
}