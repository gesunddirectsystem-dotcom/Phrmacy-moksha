using YourNamespace.Models;

namespace Pharmacy_system.Repositories.SystemAdmins
{
    public interface ISystemAdminRepository
    {
       
        Task<SystemAdmin?> Login(string username, string password);
        Task<SystemAdmin?> CreateSystemAdmin(SystemAdmin newAdmin);
        Task<bool> ResetPassword(string username, string newPassword);
        Task<IEnumerable<SystemAdmin>> GetAllSystemAdmins();
        Task<bool> DeleteSystemAdmin(long id);
    }
}
