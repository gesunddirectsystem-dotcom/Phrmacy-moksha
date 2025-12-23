using Microsoft.AspNetCore.Mvc;
using Pharmacy_management_system.Dto;
using Pharmacy_management_system.Models;
using Pharmacy_management_system.Repositories;
using Pharmacy_system.Appdbcontext;

namespace Pharmacy_management_system.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PharmacyController : ControllerBase
    {
        private readonly PharmacyDbContext _context;
        private readonly IPharmacyRepository _repo;
        private readonly IWebHostEnvironment _env;

        public PharmacyController(IPharmacyRepository repo, IWebHostEnvironment env , PharmacyDbContext context)
        {
            _repo = repo;
             _context = context;
            _env = env;
        }

        // إنشاء صيدلية + رفع لوجو
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] PharmacyCreateDto dto, IFormFile? logo)
        {
            string? logoPath = null;
            if (logo != null)
            {
                // الفولدر داخل wwwroot
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var filePath = Path.Combine(uploads, logo.FileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await logo.CopyToAsync(stream);

                // مسار نسبي لتخزينه في قاعدة البيانات
                logoPath = $"/uploads/{logo.FileName}";
            }

            var pharmacy = new Pharmacy
            {
                PharmacyName = dto.PharmacyName,
                PostalCode = dto.PostalCode,
                WebsiteUrl = dto.WebsiteUrl,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Address = dto.Address
            };

            var created = await _repo.CreatePharmacyAsync(pharmacy, logoPath);
            return Ok(created);
        }
        // تحديث صيدلية

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromForm] PharmacyUpdateDto dto, IFormFile? logo)
        {
            string? logoPath = null;
            if (logo != null)
            {
                // الفولدر داخل wwwroot
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var filePath = Path.Combine(uploads, logo.FileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await logo.CopyToAsync(stream);

                // مسار نسبي لتخزينه في قاعدة البيانات
                logoPath = $"/uploads/{logo.FileName}";
            }

            var pharmacy = new Pharmacy
            {
                PharmacyName = dto.PharmacyName,
                PostalCode = dto.PostalCode,
                WebsiteUrl = dto.WebsiteUrl,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Address = dto.Address
            };

            var updated = await _repo.UpdatePharmacyAsync(id, pharmacy, logoPath);

            if (updated == null)
            {
                var existing = await _repo.GetPharmacyByIdAsync(id);
                if (existing == null)
                    return NotFound("الصيدلية مش موجودة");

                return StatusCode(403, "لا مالكش صلاحية لتحديث الصيدلية لأنها مقفولة");
            }

            return Ok(updated);
        }
        [HttpGet("{id}/logo")]
        public IActionResult GetPharmacyLogo(long id)
        {
            var pharmacy = _context.Pharmacies.Find(id);
            if (pharmacy == null || string.IsNullOrEmpty(pharmacy.LogoUrl))
                return NotFound("Logo not found");

            // بناء مسار الملف داخل wwwroot
            var filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                pharmacy.LogoUrl.TrimStart('/')
            );

            if (!System.IO.File.Exists(filePath))
                return NotFound("Logo file not found");

            // تحديد نوع الصورة
            var mimeType = "image/" + Path.GetExtension(filePath).Trim('.');

            // قراءة الصورة كـ bytes
            var imageBytes = System.IO.File.ReadAllBytes(filePath);

            return File(imageBytes, mimeType);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var pharmacy = await _repo.GetPharmacyByIdAsync(id);

            if (pharmacy == null)
                return NotFound("Pharmacy not found");

            return Ok(pharmacy);
        }


        // حذف صيدلية
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _repo.DeletePharmacyAsync(id);
            if (!result) return NotFound();
            return Ok("Deleted successfully");
        }

        // عرض كل الصيدليات
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repo.GetAllPharmaciesAsync();
            return Ok(list);
        }

        // توليد API Key للصيدلية (مرة واحدة فقط)
        [HttpPost("{id}/generate-api-key")]
        public async Task<IActionResult> GenerateApiKey(long id)
        {
            var pharmacy = await _repo.GenerateApiKeyAsync(id);
            if (pharmacy == null) return NotFound();
            return Ok(pharmacy.ApiKey);
        }

        // تغيير حالة الـ API
        [HttpPost("{id}/toggle-api")]
        public async Task<IActionResult> ToggleApi(long id, [FromBody] PharmacyToggleApiDto dto)
        {
            var result = await _repo.ToggleApiStatusAsync(id, dto.IsApiActive);
            if (!result) return NotFound();
            return Ok("API status updated successfully");
        }


    }
}
