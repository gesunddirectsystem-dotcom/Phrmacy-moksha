using System.Collections.Generic;
using System.Threading.Tasks;
using Pharmacy_system.Dto;
using Pharmacy_system.Models;

namespace Pharmacy_system.Repositories.Product
{
    public interface IProductRepository
    {
        Task<IEnumerable<Pharmacy_system.Models.Product>> GetAllProductsAsync();
        Task<IEnumerable<Pharmacy_system.Models.Product>> GetLast12ProductsAsync();
        Task<Pharmacy_system.Models.Product> GetProductByIdAsync(long id);
        Task<Pharmacy_system.Models.Product> GetProductByPznAsync(string pzn);
        Task<IEnumerable<Pharmacy_system.Models.Product>> SearchByPznAsync(string partialPzn);
        Task<IEnumerable<Pharmacy_system.Models.Product>> SearchByNameAsync(string partialName);
        Task<Pharmacy_system.Models.Product> AddProductAsync(Pharmacy_system.Models.Product product);
        Task UpdateProductAsync(Pharmacy_system.Models.Product product);
        Task DeleteProductAsync(long id);
        Task<IEnumerable<TopCompanyDto>> GetTop5CompaniesAsync();


        Task<IEnumerable<Models.Product>> SearchProductsByCompanyAsync(string companyName);

        // دوال جديدة للتحديث من Ixxilon
        Task<bool> UpdateProductFromIxxilonAsync(string pzn);
        Task<bool> UpdateAllProductsFromIxxilonAsync();
        Task<IEnumerable<Pharmacy_system.Models.Product>> GetProductsNeedingUpdateAsync();

        // إضافة الدالة الناقصة
        Task<Pharmacy_system.Models.Product> CreateProductWithIxxilonDataAsync(CreateProductDto createDto);
    }
}