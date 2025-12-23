using System.Collections.Generic;
using System.Threading.Tasks;
using Pharmacy_management_system.Dtos;
using Pharmacy_management_system.Models;

namespace Pharmacy_management_system.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<CartReadDto> GetByIdAsync(long id);
        Task<IEnumerable<CartReadDto>> GetAllAsync();
        Task<IEnumerable<CartReadDto>> GetByUserIdAsync(long userId); // موجودة أصلاً
        Task<CartReadDto> AddAsync(CartCreateDto cart);
        Task UpdateAsync(CartUpdateDto cart);
        Task DeleteAsync(long id);
    }
}