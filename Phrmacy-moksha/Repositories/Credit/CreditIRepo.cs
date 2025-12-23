using Pharmacy_management_system.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pharmacy_management_system.Repositories.Credit
{
    public interface CreditIRepo
    {
        Task<IEnumerable<CreditDto>> GetAllAsync();
        Task<IEnumerable<CreditDto>> GetByUserIdAsync(long userId);
        Task<CreditDto> GetByIdAsync(long id);
        Task<CreditDto> CreateAsync(CreditDto dto);
        Task<CreditDto> UpdateAsync(CreditDto dto);
        Task<bool> DeleteAsync(long id);
    }
}
