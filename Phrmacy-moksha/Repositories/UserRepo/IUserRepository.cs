using System.Collections.Generic;
using System.Threading.Tasks;
using Pharmacy_management_system.Dtos;
using Pharmacy_management_system.Models;

namespace Pharmacy_management_system.Repositories.Interfaces
{
    public interface IUserRepositoryyy
    {
        Task<UserReadDto> GetByIdAsync(long id);
        Task<IEnumerable<UserReadDto>> GetAllAsync();
        Task<UserReadDto> GetByEmailAsync(string email);
        Task<UserReadWithRelationsDto> GetByIdWithRelationsAsync(long id);
        Task<UserReadDto> AddAsync(UserCreateDto user);
        Task UpdateAsync(UserUpdateDto user);
        Task DeleteAsync(long id);
    }
}