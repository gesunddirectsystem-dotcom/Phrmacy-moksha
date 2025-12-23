using Microsoft.EntityFrameworkCore;
using Pharmacy_management_system.Dto;
using Pharmacy_management_system.Models;
using Pharmacy_system.Appdbcontext;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Pharmacy_management_system.Repositories.Credit
{
    public class CreditRepo : CreditIRepo
    {
        private readonly PharmacyDbContext _context;

        public CreditRepo(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CreditDto>> GetAllAsync()
        {
            return await _context.Credits
                .Select(c => new CreditDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    CardHolderName = c.CardHolderName,
                    CardNumber = c.CardNumber,
                    CardType = c.CardType,
                    ExpiryYear = c.ExpiryYear,
                    ExpiryMonth = c.ExpiryMonth
                }).ToListAsync();
        }

        public async Task<CreditDto> GetByIdAsync(long id)
        {
            var c = await _context.Credits.FindAsync(id);
            if (c == null) return null;
            return new CreditDto
            {
                Id = c.Id,
                UserId = c.UserId,
                CardHolderName = c.CardHolderName,
                CardNumber = c.CardNumber,
                CardType = c.CardType,
                ExpiryYear = c.ExpiryYear,
                ExpiryMonth = c.ExpiryMonth
            };
        }

        public async Task<CreditDto> CreateAsync(CreditDto dto)
        {
            var c = new Models.Credit
            {
                UserId = dto.UserId,
                CardHolderName = dto.CardHolderName,
                CardNumber = dto.CardNumber,
                CardType = dto.CardType,
                ExpiryYear = dto.ExpiryYear,
                ExpiryMonth = dto.ExpiryMonth
            };
            _context.Credits.Add(c);
            await _context.SaveChangesAsync();
            dto.Id = c.Id;
            return dto;
        }

        public async Task<CreditDto> UpdateAsync(CreditDto dto)
        {
            var c = await _context.Credits.FindAsync(dto.Id);
            if (c == null) return null;
            c.UserId = dto.UserId;
            c.CardHolderName = dto.CardHolderName;
            c.CardNumber = dto.CardNumber;
            c.CardType = dto.CardType;
            c.ExpiryYear = dto.ExpiryYear;
            c.ExpiryMonth = dto.ExpiryMonth;
            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var c = await _context.Credits.FindAsync(id);
            if (c == null) return false;
            _context.Credits.Remove(c);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CreditDto>> GetByUserIdAsync(long userId)
        {
            return await _context.Credits
                .Where(c => c.UserId == userId)
                .Select(c => new CreditDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    CardHolderName = c.CardHolderName,
                    CardNumber = c.CardNumber,
                    CardType = c.CardType,
                    ExpiryYear = c.ExpiryYear,
                    ExpiryMonth = c.ExpiryMonth
                })
                .ToListAsync();
        }
    }
}
