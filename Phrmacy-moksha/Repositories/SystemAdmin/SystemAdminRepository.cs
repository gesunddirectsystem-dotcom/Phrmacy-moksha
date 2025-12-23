using Microsoft.EntityFrameworkCore;
using Pharmacy_system.Appdbcontext;
using YourNamespace.Models;

namespace Pharmacy_system.Repositories.SystemAdmins
{
    public class SystemAdminRepository : ISystemAdminRepository
    {
        private readonly PharmacyDbContext _context;

        public SystemAdminRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<SystemAdmin?> Register(SystemAdmin admin)
        {
            admin.Token = Guid.NewGuid().ToString("N");
            _context.SystemAdmins.Add(admin);
            await _context.SaveChangesAsync();
            return admin;
        }

        public async Task<SystemAdmin?> Login(string username, string password)
        {
            var admin = await _context.SystemAdmins
                .FirstOrDefaultAsync(a => a.Username == username && a.Password == password);

            if (admin == null) return null;

            admin.Token = Guid.NewGuid().ToString("N"); // توليد توكن جديد عند كل Login
            await _context.SaveChangesAsync();
            return admin;
        }

        public async Task<SystemAdmin?> CreateSystemAdmin(SystemAdmin newAdmin)
        {
            newAdmin.Token = Guid.NewGuid().ToString("N");
            _context.SystemAdmins.Add(newAdmin);
            await _context.SaveChangesAsync();
            return newAdmin;
        }

        public async Task<IEnumerable<SystemAdmin>> GetAllSystemAdmins()
        {
            return await _context.SystemAdmins.ToListAsync();
        }

        public async Task<bool> DeleteSystemAdmin(long id)
        {
            var admin = await _context.SystemAdmins.FindAsync(id);
            if (admin == null) return false;

            _context.SystemAdmins.Remove(admin);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ResetPassword(string username, string newPassword)
        {
            var admin = await _context.SystemAdmins
                .FirstOrDefaultAsync(a => a.Username == username);

            if (admin == null) return false;

            admin.Password = newPassword;
            admin.Token = Guid.NewGuid().ToString("N"); // تحديث التوكن بعد تغيير الباسورد
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
