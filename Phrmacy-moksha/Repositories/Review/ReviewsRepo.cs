using Microsoft.EntityFrameworkCore;
using Pharmacy_management_system.Dto;
using Pharmacy_management_system.Models;
using Pharmacy_system.Appdbcontext;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using YourNamespace.Models;

namespace Pharmacy_management_system.Repositories.Review
{
    public class ReviewsRepo : ReviewsIRepo
    {
        private readonly PharmacyDbContext _context;

        public ReviewsRepo(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ReviewDto>> GetAllAsync()
        {
            return await _context.Reviews
                
                .Select(r => new ReviewDto
                {
                    UserName = r.UserName,
                    Description = r.Description,
                    Rating = r.Rating,
                    Date = r.Date
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<Pharmacy_system.Models.Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Reviews)
                .OrderBy(p => Guid.NewGuid())
                .ToListAsync();
        }
        public async Task<object> GetTopRatedProductsAsync()
        {
            // نجيب المنتجات اللي عندها تقييم واحد على الأقل أكبر من 2 نجوم
            var products = await _context.Products
                .Include(p => p.Reviews)
                .Where(p => p.Reviews.Any(r => r.Rating > 2))
                .AsNoTracking() // أداء أفضل ومنع الكاش المؤقت
                .ToListAsync();

            // نعمل ترتيب عشوائي
            var random = new Random();
            var shuffledProducts = products.OrderBy(p => random.Next()).ToList();

            // نرجع العدد والمنتجات نفسها بالكامل (من غير ما نختار خصائص معينة)
            var result = new
            {
                Count = shuffledProducts.Count,
                Products = shuffledProducts.Select(p => new
                {
                    // المنتج بالكامل
                    Product = p,

                    // التقييمات الخاصة بيه
                    Reviews = p.Reviews
                        .Where(r => r.Rating > 2)
                        .Select(r => new
                        {
                            r.UserName,
                            r.Description,
                            r.Rating,
                            r.Date
                        })
                })
            };

            return result;
        }

        public async Task<ReviewDto> AddAsync(CreateReviewDto dto)
        {
            var review = new Models.Review
            {
                UserName = dto.UserName,
                Description = dto.Description,
                Rating = dto.Rating,
                Date = dto.Date ?? System.DateTime.Now,
                ProductId = dto.ProductId
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return new ReviewDto
            {
                UserName = review.UserName,
                Description = review.Description,
                Rating = review.Rating,
                Date = review.Date
            };
        }

        public async Task<ReviewDto> UpdateAsync(int id, UpdateReviewDto dto)
        {
            var existing = await _context.Reviews.FindAsync(id);
            if (existing == null) return null;

            existing.Description = dto.Description;
            existing.Rating = dto.Rating;
            existing.Date = dto.Date ?? existing.Date;
            existing.ProductId = dto.ProductId;

            await _context.SaveChangesAsync();

            return new ReviewDto
            {
                UserName = existing.UserName,
                Description = existing.Description,
                Rating = existing.Rating,
                Date = existing.Date
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return false;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
