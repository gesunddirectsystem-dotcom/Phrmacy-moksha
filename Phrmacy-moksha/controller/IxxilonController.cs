using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhrmacyV2.Services;
using Microsoft.Extensions.Logging;

namespace PhrmacyV2.controller
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    public class IxxilonController : ControllerBase
    {
        private readonly IIxxilonService _ixxilonService;
        private readonly ILogger<IxxilonController> _logger;

        public IxxilonController(IIxxilonService ixxilonService, ILogger<IxxilonController> logger)
        {
            _ixxilonService = ixxilonService;
            _logger = logger;
        }

        [HttpGet("test")]
        public async Task<IActionResult> TestConnection()
        {
            _logger.LogInformation("اختبار الاتصال بـ Ixxilon API");

            var isConnected = await _ixxilonService.TestConnectionAsync();
            return Ok(new
            {
                Connected = isConnected,
                Message = isConnected ? "الاتصال ناجح" : "فشل الاتصال"
            });
        }

        [HttpGet("product/{pzn}")]
        public async Task<IActionResult> GetProductFromIxxilon(string pzn)
        {
            _logger.LogInformation($"جلب بيانات المنتج PZN: {pzn}");

            var product = await _ixxilonService.GetProductByPznAsync(pzn);

            if (product == null)
                return NotFound(new
                {
                    Message = "المنتج غير موجود في Ixxilon",
                    PZN = pzn
                });

            return Ok(product);
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetProductsFromIxxilon([FromQuery] int page = 1)
        {
            _logger.LogInformation($"جلب قائمة المنتجات - الصفحة: {page}");

            var products = await _ixxilonService.GetProductsAsync(page);

            if (products == null)
                return BadRequest(new
                {
                    Message = "فشل في جلب البيانات من Ixxilon"
                });

            return Ok(products);
        }

        [HttpGet("image")]
        public async Task<IActionResult> DownloadImage([FromQuery] string imagePath, [FromQuery] int width = 300)
        {
            _logger.LogInformation($"طلب صورة: {imagePath}, العرض: {width}");

            if (string.IsNullOrEmpty(imagePath))
                return BadRequest(new { Message = "مسار الصورة مطلوب" });

            try
            {
                var imageData = await _ixxilonService.DownloadImageAsync(imagePath, width);

                if (imageData == null || imageData.Length == 0)
                {
                    _logger.LogWarning($"الصورة غير موجودة: {imagePath}");
                    return NotFound(new { Message = "الصورة غير موجودة" });
                }

                _logger.LogInformation($"تم جلب الصورة بنجاح: {imagePath}, الحجم: {imageData.Length} bytes");
                return File(imageData, "image/jpeg");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"خطأ في جلب الصورة: {imagePath}");
                return StatusCode(500, new { Message = $"خطأ في جلب الصورة: {ex.Message}" });
            }
        }

        [HttpGet("image-by-id/{imageId}")]
        public async Task<IActionResult> DownloadImageById(string imageId, [FromQuery] int width = 300)
        {
            _logger.LogInformation($"طلب صورة بالـ ID: {imageId}, العرض: {width}");

            if (string.IsNullOrEmpty(imageId))
                return BadRequest(new { Message = "معرف الصورة مطلوب" });

            try
            {
                var imageData = await _ixxilonService.DownloadImageAsync(imageId, width);

                if (imageData == null || imageData.Length == 0)
                {
                    _logger.LogWarning($"الصورة غير موجودة: {imageId}");
                    return NotFound(new { Message = "الصورة غير موجودة" });
                }

                _logger.LogInformation($"تم جلب الصورة بنجاح: {imageId}, الحجم: {imageData.Length} bytes");
                return File(imageData, "image/jpeg");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"خطأ في جلب الصورة: {imageId}");
                return StatusCode(500, new { Message = $"خطأ في جلب الصورة: {ex.Message}" });
            }
        }

        [HttpGet("pdf")]
        public async Task<IActionResult> DownloadPdf([FromQuery] string pdfPath)
        {
            _logger.LogInformation($"طلب PDF: {pdfPath}");

            if (string.IsNullOrEmpty(pdfPath))
                return BadRequest(new { Message = "مسار PDF مطلوب" });

            var pdfData = await _ixxilonService.DownloadPdfAsync(pdfPath);

            if (pdfData == null)
            {
                _logger.LogWarning($"ملف PDF غير موجود: {pdfPath}");
                return NotFound(new { Message = "ملف PDF غير موجود" });
            }

            _logger.LogInformation($"تم جلب PDF بنجاح: {pdfPath}, الحجم: {pdfData.Length} bytes");
            return File(pdfData, "application/pdf");
        }

        [HttpGet("test-image/{imageId}")]
        public async Task<IActionResult> TestImage(string imageId = "247460")
        {
            _logger.LogInformation($"اختبار جلب صورة: {imageId}");

            var imageData = await _ixxilonService.DownloadImageAsync(imageId, 300);

            if (imageData == null)
            {
                return BadRequest(new
                {
                    Message = "الخدمة مش شغالة - بيرجع null",
                    ImageId = imageId
                });
            }

            return File(imageData, "image/jpeg");
        }
    }
}