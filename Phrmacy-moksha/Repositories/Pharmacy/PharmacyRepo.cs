using Microsoft.EntityFrameworkCore;
using Pharmacy_management_system.Models;
using Pharmacy_system.Appdbcontext;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pharmacy_management_system.Repositories
{
    public class PharmacyRepository : IPharmacyRepository
    {
        private readonly PharmacyDbContext _context;

        public PharmacyRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<Pharmacy?> CreatePharmacyAsync(Pharmacy pharmacy, string? logoPath = null)
        {
            pharmacy.ApiKey = Guid.NewGuid().ToString("N"); // توليد API Key عشوائي عند الإنشاء
            pharmacy.IsApiActive = false; // مبدئياً موقوف
            if (!string.IsNullOrEmpty(logoPath))
                pharmacy.LogoUrl = logoPath;

            _context.Pharmacies.Add(pharmacy);
            await _context.SaveChangesAsync();
            return pharmacy;
        }

        public async Task<Pharmacy?> UpdatePharmacyAsync(long id, Pharmacy updated, string? logoPath = null)
        {
            var pharmacy = await _context.Pharmacies.FindAsync(id);
            if (pharmacy == null) return null;

            // تحقق من حالة الصيدلية
            if (!pharmacy.IsApiActive)
                return null; // بدل Exception

            pharmacy.PharmacyName = updated.PharmacyName;
            pharmacy.PostalCode = updated.PostalCode;
            pharmacy.WebsiteUrl = updated.WebsiteUrl;
            pharmacy.PhoneNumber = updated.PhoneNumber;
            pharmacy.Email = updated.Email;
            pharmacy.Address = updated.Address;
            if (!string.IsNullOrEmpty(logoPath))
                pharmacy.LogoUrl = logoPath;

            await _context.SaveChangesAsync();
            return pharmacy;
        }



        public async Task<bool> DeletePharmacyAsync(long id)
        {
            var pharmacy = await _context.Pharmacies.FindAsync(id);
            if (pharmacy == null) return false;

            _context.Pharmacies.Remove(pharmacy);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Pharmacy>> GetAllPharmaciesAsync()
        {
            return await _context.Pharmacies
                .Include(p => p.Orders) // لو فيه Orders
                .ToListAsync();
        }

        public async Task<Pharmacy?> GenerateApiKeyAsync(long id)
        {
            var pharmacy = await _context.Pharmacies.FindAsync(id);
            if (pharmacy == null) return null;

            if (string.IsNullOrEmpty(pharmacy.ApiKey))
                pharmacy.ApiKey = Guid.NewGuid().ToString("N");

            await _context.SaveChangesAsync();
            return pharmacy;
        }

        public async Task<bool> ToggleApiStatusAsync(long id, bool isActive)
        {
            var pharmacy = await _context.Pharmacies.FindAsync(id);
            if (pharmacy == null) return false;

            pharmacy.IsApiActive = isActive;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Pharmacy?> GetPharmacyByIdAsync(long id)
        {
            return await _context.Pharmacies.FindAsync(id);
        }
    }
}
