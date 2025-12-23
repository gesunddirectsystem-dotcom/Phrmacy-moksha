using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_system.Dto;
using Pharmacy_system.Models;
using Pharmacy_system.Repositories.Product;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace Pharmacy_system.controller
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // كل الدوال القديمة تبقى كما هي

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllProducts()
        {
            var products = await _productRepository.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("last12")]
        public async Task<ActionResult<IEnumerable<Product>>> GetLast12Products()
        {
            var products = await _productRepository.GetLast12ProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<Product>> GetProductById(long id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        [HttpGet("search/pzn/{partialPzn}")]
        public async Task<ActionResult<IEnumerable<Product>>> SearchByPzn(string partialPzn)
        {
            var products = await _productRepository.SearchByPznAsync(partialPzn);
            return Ok(products);
        }

        [HttpGet("search/name/{partialName}")]
        public async Task<ActionResult<IEnumerable<Product>>> SearchByName(string partialName)
        {
            var products = await _productRepository.SearchByNameAsync(partialName);
            return Ok(products);
        }

        // الدوال الجديدة للتكامل مع Ixxilon

        [HttpPost("create-with-ixxilon")]
        public async Task<ActionResult<Product>> CreateProductWithIxxilonData([FromBody] CreateProductDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var product = await _productRepository.CreateProductWithIxxilonDataAsync(createDto);

                if (product == null)
                    return Conflict("Product with the same PZN already exists.");

                return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating product: {ex.Message}");
            }
        }

        [HttpPut("update-ixxilon-data/{pzn}")]
        public async Task<ActionResult> UpdateIxxilonData(string pzn)
        {
            try
            {
                var success = await _productRepository.UpdateProductFromIxxilonAsync(pzn);

                if (!success)
                    return NotFound($"Product with PZN {pzn} not found or no Ixxilon data available");

                return Ok(new
                {
                    Message = "Ixxilon data updated successfully",
                    PZN = pzn
                });
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating Ixxilon data: {ex.Message}");
            }
        }

        [HttpPost("update-all-ixxilon-data")]
        public async Task<ActionResult> UpdateAllIxxilonData()
        {
            try
            {
                var success = await _productRepository.UpdateAllProductsFromIxxilonAsync();

                return Ok(new
                {
                    Message = "Bulk Ixxilon update completed",
                    Success = success
                });
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating all Ixxilon data: {ex.Message}");
            }
        }

        [HttpGet("needs-update")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsNeedingUpdate()
        {
            var products = await _productRepository.GetProductsNeedingUpdateAsync();
            return Ok(products);
        }

        // الدالة الأصلية مع تحسينات
        [HttpPost]
        public async Task<ActionResult<object>> AddProduct([FromBody] object productData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var jsonString = productData.ToString();

                if (jsonString.TrimStart().StartsWith("["))
                {
                    var products = JsonSerializer.Deserialize<List<Product>>(jsonString,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    return await HandleBulkProducts(products);
                }
                else
                {
                    // محاولة Deserialize كـ CreateProductDto أولاً
                    try
                    {
                        var createDto = JsonSerializer.Deserialize<CreateProductDto>(jsonString,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        return await CreateProductWithIxxilonData(createDto);
                    }
                    catch
                    {
                        // إذا فشل، استخدم الطريقة القديمة
                        var product = JsonSerializer.Deserialize<Product>(jsonString,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        return await HandleSingleProduct(product);
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error processing request: {ex.Message}");
            }
        }

        private async Task<ActionResult<Product>> HandleSingleProduct(Product product)
        {
            if (product.ImagePath == null)
                product.ImagePath = new List<string>();

            var addedProduct = await _productRepository.AddProductAsync(product);
            if (addedProduct == null)
                return Conflict("Product with the same PZN already exists.");

            // تحديث بيانات Ixxilon تلقائياً للمنتج الجديد
            await _productRepository.UpdateProductFromIxxilonAsync(product.PZN);

            return CreatedAtAction(nameof(GetProductById), new { id = addedProduct.Id }, addedProduct);
        }

        private async Task<ActionResult<object>> HandleBulkProducts(List<Product> products)
        {
            var addedProducts = new List<Product>();
            var errors = new List<object>();

            foreach (var product in products)
            {
                try
                {
                    if (product.ImagePath == null)
                        product.ImagePath = new List<string>();

                    var addedProduct = await _productRepository.AddProductAsync(product);
                    if (addedProduct != null)
                    {
                        addedProducts.Add(addedProduct);

                        // تحديث بيانات Ixxilon تلقائياً
                        await _productRepository.UpdateProductFromIxxilonAsync(product.PZN);
                    }
                    else
                    {
                        errors.Add(new
                        {
                            pzn = product.PZN,
                            error = "Product with the same PZN already exists"
                        });
                    }
                }
                catch (Exception ex)
                {
                    errors.Add(new
                    {
                        pzn = product.PZN,
                        error = ex.Message
                    });
                }
            }

            return Ok(new
            {
                Message = $"Successfully added {addedProducts.Count} out of {products.Count} products",
                SuccessCount = addedProducts.Count,
                ErrorCount = errors.Count,
                AddedProducts = addedProducts,
                Errors = errors
            });
        }
        [HttpPut("{id:long}")]
        public async Task<ActionResult<Product>> UpdateProduct(long id, [FromBody] Product updatedProduct)
        {
            if (id != updatedProduct.Id)
                return BadRequest("Product ID mismatch.");

            var existingProduct = await _productRepository.GetProductByIdAsync(id);
            if (existingProduct == null)
                return NotFound($"Product with ID {id} not found.");

            // تحديث البيانات (خلي بالك: ممكن تعدل بس الحقول اللي انت عايزها)
            
            existingProduct.ArtBez = updatedProduct.ArtBez;
            existingProduct.Hersteller = updatedProduct.Hersteller;
            existingProduct.Menge = updatedProduct.Menge;
            existingProduct.Mengeneinheit = updatedProduct.Mengeneinheit;
            existingProduct.Dar = updatedProduct.Dar;
            existingProduct.ApoVK = updatedProduct.ApoVK;
            existingProduct.AKZ = updatedProduct.AKZ;
            existingProduct.Bestand = updatedProduct.Bestand;
            existingProduct.WebshopImport = updatedProduct.WebshopImport;
            existingProduct.ImagePath = updatedProduct.ImagePath ?? new List<string>();

            await _productRepository.UpdateProductAsync(existingProduct);

            return Ok(existingProduct);
        }
        [HttpDelete("{id:long}")]
        public async Task<ActionResult> DeleteProduct(long id)
        {
            var existingProduct = await _productRepository.GetProductByIdAsync(id);
            if (existingProduct == null)
                return NotFound($"Product with ID {id} not found.");

            await _productRepository.DeleteProductAsync(id);

            return Ok(new { Message = $"Product with ID {id} deleted successfully." });
        }
 

        [HttpGet("top5companies")]
        public async Task<ActionResult<IEnumerable<TopCompanyDto>>> GetTop5Companies()
        {
            var topCompanies = await _productRepository.GetTop5CompaniesAsync();
            return Ok(topCompanies);
        }
        [HttpGet("search/company/{companyName}")]
        public async Task<ActionResult<IEnumerable<Product>>> SearchProductsByCompany(string companyName)
        {
            var products = await _productRepository.SearchProductsByCompanyAsync(companyName);

            if (products == null || !products.Any())
                return NotFound($"No products found for company '{companyName}'.");

            return Ok(products);
        }


    }
}