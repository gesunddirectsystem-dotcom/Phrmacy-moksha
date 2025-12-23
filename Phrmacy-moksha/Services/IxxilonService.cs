using System.Text.Json;

using Pharmacy_system.Models;
using System.Text.Json;
using System.Threading.Tasks;
using PhrmacyV2.Models;

namespace PhrmacyV2.Services
{
    public interface IIxxilonService
    {
        Task<IxxilonProduct> GetProductByPznAsync(string pzn); // يجيب بيانات منتج واحد من Ixxilon
        Task<IxxilonApiResponse> GetProductsAsync(int page = 1); // يجيب قائمة منتجات
        Task<byte[]> DownloadImageAsync(string imagePath, int width = 300); // يحمل الصور
        Task<byte[]> DownloadPdfAsync(string pdfPath); // يحمل ملفات PDF
        Task<bool> TestConnectionAsync(); // يختبر الاتصال بالـ API
    }

    public class IxxilonService : IIxxilonService
    {
        private readonly HttpClient _httpClient;
        private const string ApiBaseUrl = "https://api.ixxilon-apothekenservice.de";
        private const string ApiKey = "97949aa88e5298e3d61e5f50cf839aa4"; // المفتاح السري

        public IxxilonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            // إضافة الهيدرات المطلوبة للـ API
            _httpClient.DefaultRequestHeaders.Add("X-AUTH-TOKEN", ApiKey);
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/ld+json");
        }

        public async Task<IxxilonProduct> GetProductByPznAsync(string pzn)
        {
            try
            {
                // إرسال طلب لجلب بيانات المنتج باستخدام PZN
                var response = await _httpClient.GetAsync($"{ApiBaseUrl}/api/products/{pzn}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    // تحويل JSON إلى كائن IxxilonProduct
                    return JsonSerializer.Deserialize<IxxilonProduct>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true // تجاهل حالة الأحرف
                    });
                }
                return null; // إذا كان المنتج غير موجود
            }
            catch (Exception ex)
            {
                // في المستقبل تسجل الخطأ في system log
                return null;
            }
        }

        public async Task<IxxilonApiResponse> GetProductsAsync(int page = 1)
        {
            try
            {
                // جلب قائمة المنتجات مع نظام الصفحات
                var response = await _httpClient.GetAsync($"{ApiBaseUrl}/api/products?page={page}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<IxxilonApiResponse>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<byte[]> DownloadImageAsync(string imagePath, int width = 300)
        {
            try
            {
                // تحميل الصورة بحجم معين
                var response = await _httpClient.GetAsync($"{ApiBaseUrl}{imagePath}?width={width}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsByteArrayAsync(); // إرجاع الصورة كـ byte array
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<byte[]> DownloadPdfAsync(string pdfPath)
        {
            try
            {
                // تحميل ملف PDF
                var response = await _httpClient.GetAsync($"{ApiBaseUrl}{pdfPath}");

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsByteArrayAsync(); // إرجاع PDF كـ byte array
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                // اختبار الاتصال بالـ API
                var response = await _httpClient.GetAsync($"{ApiBaseUrl}/api/products?page=1");
                return response.IsSuccessStatusCode; // true إذا كان الاتصال ناجح
            }
            catch
            {
                return false; // false إذا فشل الاتصال
            }
        }
    }
}