using Pharmacy_management_system.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pharmacy_management_system.Repositories.Favourite
{
    public interface IRepo_Favourite
    {
        Task<IEnumerable<FavouriteDto>> GetAllAsync();
        Task<FavouriteDto> GetByIdAsync(long id);
        Task<IEnumerable<FavouriteDto>> GetByUserIdAsync(long userId); // أضفنا الدالة الجديدة
        Task<FavouriteDto> CreateAsync(FavouriteDto dto);
        Task<FavouriteDto> UpdateAsync(FavouriteDto dto);
        Task<bool> DeleteAsync(long id);
    }
}