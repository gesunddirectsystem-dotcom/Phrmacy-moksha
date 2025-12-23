using Microsoft.EntityFrameworkCore;
using Pharmacy_system.Appdbcontext;
using System.Threading.Tasks;
using YourNamespace.Models;

namespace Pharmacy_system.Repositories.User
{
    public class UserRepository : IUserRepository
    {
        private readonly PharmacyDbContext _context;
        public UserRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<YourNamespace.Models.User?> GetByEmailAsync(string email)
        {
            return await _context.Users.Include(u => u.Orders)
                                       .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<YourNamespace.Models.User?> CreateUserAsync(YourNamespace.Models.User? user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> ConfirmEmailAsync(YourNamespace.Models.User? user)
        {
            user.EmailConfirmed = true;
            user.EmailActivationCode = null;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task UpdateUserAsync(YourNamespace.Models.User? user)
        {
            var existingUser = await _context.Users.FindAsync(user.Id);

            if (existingUser != null)
            {
                // تحديث الحقول المطلوبة فقط
                existingUser.PasswordHash = user.PasswordHash;
                // يمكن إضافة حقول أخرى تحتاج لتحديثها هنا

                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetUsersCountAsync()
        {
            return await _context.Users.CountAsync();
        }
    }
}
 