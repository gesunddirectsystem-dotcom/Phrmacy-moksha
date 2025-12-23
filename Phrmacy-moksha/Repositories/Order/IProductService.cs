using Microsoft.EntityFrameworkCore;
using Pharmacy_system.Appdbcontext;
using Pharmacy_system.DTOs;
using Pharmacy_system.Interfaces;
using Pharmacy_system.Models;

namespace Pharmacy_system.Services
{
    public interface IProductService
    {
        Task<Product> AddProductAsync(AddProductDto productDto);
        Task<List<ProductDto>> GetAllProductsAsync();
        Task<ProductDto> GetProductByIdAsync(long id);
        Task<bool> DeleteProductAsync(long id);
    }

    public class ProductService : IProductService
    {
        private readonly PharmacyDbContext _context;

        public ProductService(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<Product> AddProductAsync(AddProductDto productDto)
        {
            var product = new Product
            {
                PZN = productDto.PZN,
                ArtBez = productDto.ArtBez,
                Hersteller = productDto.Hersteller,
                Menge = productDto.Menge,
                Mengeneinheit = productDto.Mengeneinheit,
                Dar = productDto.Dar,
                ApoVK = productDto.ApoVK,
                AKZ = productDto.AKZ,
                Bestand = productDto.Bestand,
                WebshopImport = productDto.WebshopImport,
                Description = productDto.Description,
                MandatoryInfo = productDto.MandatoryInfo,
                Ingredients = productDto.Ingredients,
                InciIngredients = productDto.InciIngredients,
                Image1Url = productDto.Image1Url,
                Image2Url = productDto.Image2Url,
                Image3Url = productDto.Image3Url,
                Image4Url = productDto.Image4Url,
                Image5Url = productDto.Image5Url,
                Image6Url = productDto.Image6Url,
                Image7Url = productDto.Image7Url,
                Image8Url = productDto.Image8Url,
                Pdf1Url = productDto.Pdf1Url,
                Pdf2Url = productDto.Pdf2Url,
                Pdf3Url = productDto.Pdf3Url,
                Pdf4Url = productDto.Pdf4Url,
                Pdf5Url = productDto.Pdf5Url,
                Pdf6Url = productDto.Pdf6Url,
                Pdf7Url = productDto.Pdf7Url,
                Pdf8Url = productDto.Pdf8Url,
                LastIxxilonUpdate = null,
                HasIxxilonData = false
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<List<ProductDto>> GetAllProductsAsync()
        {
            return await _context.Products
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    PZN = p.PZN,
                    ArtBez = p.ArtBez,
                    Hersteller = p.Hersteller,
                    Menge = p.Menge,
                    Mengeneinheit = p.Mengeneinheit,
                    Dar = p.Dar,
                    ApoVK = p.ApoVK,
                    AKZ = p.AKZ,
                    Bestand = p.Bestand,
                    Description = p.Description
                })
                .ToListAsync();
        }

        public async Task<ProductDto> GetProductByIdAsync(long id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;

            return new ProductDto
            {
                Id = product.Id,
                PZN = product.PZN,
                ArtBez = product.ArtBez,
                Hersteller = product.Hersteller,
                Menge = product.Menge,
                Mengeneinheit = product.Mengeneinheit,
                Dar = product.Dar,
                ApoVK = product.ApoVK,
                AKZ = product.AKZ,
                Bestand = product.Bestand,
                Description = product.Description
            };
        }

        public async Task<bool> DeleteProductAsync(long id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}