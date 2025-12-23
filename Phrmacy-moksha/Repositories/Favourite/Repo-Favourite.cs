using Microsoft.EntityFrameworkCore;
using Pharmacy_management_system.Dto;
using Pharmacy_management_system.Models;
using Pharmacy_system.Appdbcontext;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Pharmacy_management_system.Repositories.Favourite
{
    public class Repo_Favourite : IRepo_Favourite
    {
        private readonly PharmacyDbContext _context;

        public Repo_Favourite(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FavouriteDto>> GetAllAsync()
        {
            return await _context.Favorites
                .Select(f => new FavouriteDto
                {
                    Id = f.Id,
                    ProductId = f.ProductId,
                    userId = f.userId
                }).ToListAsync();
        }

        public async Task<FavouriteDto> GetByIdAsync(long id)
        {
            var f = await _context.Favorites.FindAsync(id);
            if (f == null) return null;
            return new FavouriteDto
            {
                Id = f.Id,
                ProductId = f.ProductId,
                userId = f.userId
            };
        }

        // الدالة الجديدة علشان تجيب المفضلة بتاعة اليوزر
        public async Task<IEnumerable<FavouriteDto>> GetByUserIdAsync(long userId)
        {
            return await _context.Favorites
                .Where(f => f.userId == userId)
                .Select(f => new FavouriteDto
                {
                    Id = f.Id,
                    ProductId = f.ProductId,
                    userId = f.userId
                }).ToListAsync();
        }

        public async Task<FavouriteDto> CreateAsync(FavouriteDto dto)
        {
            var f = new Favorite
            {
                ProductId = dto.ProductId,
                userId = dto.userId
            };
            _context.Favorites.Add(f);
            await _context.SaveChangesAsync();
            dto.Id = f.Id;
            return dto;
        }

        public async Task<FavouriteDto> UpdateAsync(FavouriteDto dto)
        {
            var f = await _context.Favorites.FindAsync(dto.Id);
            if (f == null) return null;
            f.ProductId = dto.ProductId;
            f.userId = dto.userId;
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var f = await _context.Favorites.FindAsync(id);
            if (f == null) return false;
            _context.Favorites.Remove(f);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}