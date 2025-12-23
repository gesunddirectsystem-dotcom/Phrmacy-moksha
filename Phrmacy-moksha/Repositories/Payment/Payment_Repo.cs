using Microsoft.EntityFrameworkCore;
using Pharmacy_management_system.Models;
using Pharmacy_management_system.Repositories.Interfaces;
using Pharmacy_system.Appdbcontext;

namespace Pharmacy_management_system.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PharmacyDbContext _context;

        public PaymentRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
        {
            return await _context.Payments
                .Include(p => p.User)
                .Include(p => p.Credit)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Payment?> GetPaymentByIdAsync(long id)
        {
            return await _context.Payments
                .Include(p => p.User)
                .Include(p => p.Credit)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(long userId)
        {
            return await _context.Payments
                .Include(p => p.User)
                .Include(p => p.Credit)
                .Where(p => p.UserId == userId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Payment> CreatePaymentAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment> UpdatePaymentAsync(Payment payment)
        {
            _context.Entry(payment).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<bool> DeletePaymentAsync(long id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
                return false;

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PaymentExistsAsync(long id)
        {
            return await _context.Payments.AnyAsync(p => p.Id == id);
        }
    }
}