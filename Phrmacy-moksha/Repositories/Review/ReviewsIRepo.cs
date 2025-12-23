using System.Collections.Generic;
using System.Threading.Tasks;
using Pharmacy_management_system.Dto;
using Pharmacy_management_system.Models;
using YourNamespace.Models;

namespace Pharmacy_management_system.Repositories.Review
{
    public interface ReviewsIRepo
    {
        Task<IEnumerable<ReviewDto>> GetAllAsync();
        Task<IEnumerable<Pharmacy_system.Models.Product>> GetAllProductsAsync();
        public Task<object> GetTopRatedProductsAsync();
        Task<ReviewDto> AddAsync(CreateReviewDto review);
        Task<ReviewDto> UpdateAsync(int id, UpdateReviewDto review);
        Task<bool> DeleteAsync(int id);
    }
}
