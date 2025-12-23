using Microsoft.EntityFrameworkCore;
using Pharmacy_system.Appdbcontext;
using Pharmacy_system.Dto;
using Pharmacy_system.Services;
using PhrmacyV2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Pharmacy_system.Models;

namespace Pharmacy_system.Repositories.Product
{
    public class ProductRepository : IProductRepository
    {
        private readonly PharmacyDbContext _context;
        private readonly IIxxilonService _ixxilonService;

        public ProductRepository(PharmacyDbContext context, IIxxilonService ixxilonService)
        {
            _context = context;
            _ixxilonService = ixxilonService;
        }

        // كل الدوال القديمة تبقى كما هي
        public async Task<IEnumerable<Pharmacy_system.Models.Product>> GetLast12ProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Reviews)
                .OrderBy(x => Guid.NewGuid()) // ✅ ترتيب عشوائي
                .Take(12)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pharmacy_system.Models.Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Reviews)
                .AsNoTracking()
                .OrderBy(x => Guid.NewGuid()) // ✅ ترتيب عشوائي كل مرة
                .ToListAsync();
        }


        public async Task<Pharmacy_system.Models.Product> GetProductByIdAsync(long id)
        {
            return await _context.Products
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Pharmacy_system.Models.Product> GetProductByPznAsync(string pzn)
        {
            return await _context.Products
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.PZN == pzn);
        }


        public async Task<IEnumerable<Pharmacy_system.Models.Product>> SearchByPznAsync(string pzn)
        {
            return await _context.Products
                .Include(p => p.Reviews)
                .Where(p => p.PZN.Contains(pzn))
                .ToListAsync();
        }

        public async Task<IEnumerable<Pharmacy_system.Models.Product>> SearchByNameAsync(string name)
        {
            return await _context.Products
                .Include(p => p.Reviews)
                .Where(p => p.ArtBez.Contains(name))
                .ToListAsync();
        }

        public async Task<Pharmacy_system.Models.Product> AddProductAsync(Pharmacy_system.Models.Product product)
        {
            var existing = await _context.Products.FirstOrDefaultAsync(p => p.PZN == product.PZN);
            if (existing != null) return null;

            if (product.ImagePath == null)
                product.ImagePath = new List<string>();

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task UpdateProductAsync(Pharmacy_system.Models.Product product)
        {
            if (product.ImagePath == null)
                product.ImagePath = new List<string>();

            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(long id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        // الدوال الجديدة للتكامل مع Ixxilon API

        public async Task<bool> UpdateProductFromIxxilonAsync(string pzn)
        {
            try
            {
                // البحث عن المنتج في الداتابيز
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.PZN == pzn);

                if (product == null) return false;

                // جلب البيانات المحدثة من Ixxilon
                var ixxilonData = await _ixxilonService.GetProductByPznAsync(pzn);

                if (ixxilonData == null) return false;

                // تحديث البيانات اللي بتجيل من API فقط - ما تلمس البيانات اللي دخلها اليوزر
                product.Description = ixxilonData.Text1; // من API
                product.MandatoryInfo = ixxilonData.Text2; // من API
                product.Ingredients = ixxilonData.Text3; // من API
                product.InciIngredients = ixxilonData.Text4; // من API

                // تحديث روابط الصور من API
                product.Image1Url = ixxilonData.Image1;
                product.Image2Url = ixxilonData.Image2;
                product.Image3Url = ixxilonData.Image3;
                product.Image4Url = ixxilonData.Image4;
                product.Image5Url = ixxilonData.Image5;
                product.Image6Url = ixxilonData.Image6;
                product.Image7Url = ixxilonData.Image7;
                product.Image8Url = ixxilonData.Image8;

                // تحديث روابط PDF من API
                product.Pdf1Url = ixxilonData.Pdf1;
                product.Pdf2Url = ixxilonData.Pdf2;
                product.Pdf3Url = ixxilonData.Pdf3;
                product.Pdf4Url = ixxilonData.Pdf4;
                product.Pdf5Url = ixxilonData.Pdf5;
                product.Pdf6Url = ixxilonData.Pdf6;
                product.Pdf7Url = ixxilonData.Pdf7;
                product.Pdf8Url = ixxilonData.Pdf8;

                product.LastIxxilonUpdate = DateTime.UtcNow;
                product.HasIxxilonData = true;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating Ixxilon data for PZN {pzn}: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> UpdateAllProductsFromIxxilonAsync()
        {
            try
            {
                // جلب جميع المنتجات التي تحتاج تحديث
                var productsToUpdate = await _context.Products
                    .Where(p => p.WebshopImport) // فقط المنتجات المفعلة للويب شوب
                    .ToListAsync();

                var successCount = 0;

                foreach (var product in productsToUpdate)
                {
                    var updated = await UpdateProductFromIxxilonAsync(product.PZN);
                    if (updated) successCount++;

                    // انتظار 100ms بين الطلبات لتجنب حظر API
                    await Task.Delay(100);
                }

                return successCount > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating all Ixxilon data: {ex.Message}");
                return false;
            }
        }

        public async Task<IEnumerable<Pharmacy_system.Models.Product>> GetProductsNeedingUpdateAsync()
        {
            // جلب المنتجات التي لم يتم تحديثها منذ أكثر من أسبوع
            var oneWeekAgo = DateTime.UtcNow.AddDays(-7);

            return await _context.Products
                .Where(p => p.WebshopImport &&
                           (p.LastIxxilonUpdate == null || p.LastIxxilonUpdate < oneWeekAgo))
                .ToListAsync();
        }

        // دالة مساعدة لإنشاء منتج جديد مع بيانات Ixxilon - دي اللي كانت ناقصة
        public async Task<Models.Product> CreateProductWithIxxilonDataAsync(CreateProductDto createDto)
        {
            try
            {
                // التحقق من وجود المنتج مسبقاً
                var existingProduct = await _context.Products
                    .FirstOrDefaultAsync(p => p.PZN == createDto.PZN);

                if (existingProduct != null)
                    return null; // المنتج موجود بالفعل

                // إنشاء المنتج الأساسي بالبيانات اللي بتدخلها انت فقط
                var product = new Models.Product
                {
                    // البيانات اللي بتدخلها انت
                    PZN = createDto.PZN,
                    ArtBez = createDto.ArtBez,
                    Hersteller = createDto.Hersteller,
                    Menge = createDto.Menge,
                    Mengeneinheit = createDto.Mengeneinheit,
                    Dar = createDto.Dar,
                    ApoVK = createDto.ApoVK,
                    AKZ = createDto.AKZ,
                    Bestand = createDto.Bestand,
                    WebshopImport = createDto.WebshopImport,
                    ImagePath = createDto.ImagePaths ?? new List<string>(),

                    // القيم الافتراضية للبيانات اللي هتجيل من API
                    Description = null,
                    MandatoryInfo = null,
                    Ingredients = null,
                    InciIngredients = null,
                    HasIxxilonData = false,
                    LastIxxilonUpdate = null
                };

                // إضافة المنتج للداتابيز أولاً
                var addedProduct = await AddProductAsync(product);
                if (addedProduct == null)
                    return null;

                // جلب البيانات من Ixxilon API أوتوماتيك وتحديث المنتج
                await UpdateProductFromIxxilonAsync(createDto.PZN);

                // إعادة جلب المنتج مع البيانات المحدثة من API
                var updatedProduct = await GetProductByPznAsync(createDto.PZN);

                return updatedProduct ?? addedProduct; // يرجع المنتج المحدث أو الأساسي إذا فشل التحديث
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating product with Ixxilon data: {ex.Message}");
                return null;
            }
        }
        public async Task<IEnumerable<Models.Product>> SearchProductsByCompanyAsync(string companyName)
        {
            if (string.IsNullOrEmpty(companyName))
                return new List<Models.Product>();

            return await _context.Products
                .Where(p => p.Hersteller != null && p.Hersteller.ToLower().Contains(companyName.ToLower()))
                .Include(p => p.Reviews) // لو عندك الريفيوز متوصلة
                .ToListAsync();
        }

        public async Task<IEnumerable<TopCompanyDto>> GetTop5CompaniesAsync()
        {
            return await _context.Products
                .Where(p => !string.IsNullOrEmpty(p.Hersteller)) // نستبعد المنتجات اللي مفيهاش اسم شركة
                .GroupBy(p => p.Hersteller)
                .Select(g => new TopCompanyDto
                {
                    Hersteller = g.Key,
                    ProductCount = g.Count()
                })
                .OrderByDescending(x => x.ProductCount)
                .Take(5)
                .ToListAsync();
        }

    }

}