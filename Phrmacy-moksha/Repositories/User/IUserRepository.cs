using System.Threading.Tasks;
using YourNamespace.Models;

namespace Pharmacy_system.Repositories.User
{
    public interface IUserRepository
    {
        Task<YourNamespace.Models.User?> GetByEmailAsync(string email);
        Task<YourNamespace.Models.User?> CreateUserAsync(YourNamespace.Models.User? user);
        Task<bool> ConfirmEmailAsync(YourNamespace.Models.User? user);
        Task UpdateUserAsync(YourNamespace.Models.User? user);
        Task<int> GetUsersCountAsync();
    }
}
