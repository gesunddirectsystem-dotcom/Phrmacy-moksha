using Pharmacy_management_system.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pharmacy_management_system.Repositories
{
    public interface IPharmacyRepository
    {
        Task<Pharmacy?> CreatePharmacyAsync(Pharmacy pharmacy, string? logoPath = null);
        Task<Pharmacy?> UpdatePharmacyAsync(long id, Pharmacy pharmacy, string? logoPath = null);
        Task<bool> DeletePharmacyAsync(long id);
        Task<IEnumerable<Pharmacy>> GetAllPharmaciesAsync();
        Task<Pharmacy?> GenerateApiKeyAsync(long id);
        Task<bool> ToggleApiStatusAsync(long id, bool isActive);
        Task<Pharmacy?> GetPharmacyByIdAsync(long id);
    }
}
