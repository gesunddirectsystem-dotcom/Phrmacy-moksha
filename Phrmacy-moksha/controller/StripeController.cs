//using Microsoft.AspNetCore.Mvc;
//using Pharmacy_management_system.Repositories.Interfaces;
//using Stripe;
//using System.Security.Claims;

//namespace Pharmacy_management_system.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class StripeController : ControllerBase
//    {

//        private readonly IPaymentRepository _paymentRepository;

//        public StripeController(IPaymentRepository paymentRepository)
//        {
//            _paymentRepository = paymentRepository;
//        }
//        [HttpPost("create-payment-intent")]
//        [Microsoft.AspNetCore.Authorization.Authorize]
//        public async Task<ActionResult> CreatePaymentIntent([FromBody] CreatePaymentIntentRequest request)
//        {
//            try
//            {
//                // التحقق من صحة المدخلات
//                if (request.Amount <= 0)
//                    return BadRequest("المبلغ يجب أن يكون أكبر من الصفر.");

//                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//                if (string.IsNullOrEmpty(userId))
//                    return Unauthorized("لم يتم العثور على معرف المستخدم.");

//                // 1. إعداد PaymentIntent
//                var options = new PaymentIntentCreateOptions
//                {
//                    Amount = request.Amount, // بالسنت (مثال: 5000 = 50 يورو)
//                    Currency = request.Currency.ToLower(),
//                    PaymentMethodTypes = new List<string> { "klarna" },
//                    Metadata = new Dictionary<string, string>
//                    {
//                        { "userId", userId },
//                        { "orderId", Guid.NewGuid().ToString() }
//                    }
//                };

//                var service = new PaymentIntentService();
//                var intent = await service.CreateAsync(options);

//                // 2. حفظ Intent في قاعدة البيانات (اختياري لكن موصى به)
//                // يمكنك ربطه بجدول Payment لاحقاً

//                return Ok(new { clientSecret = intent.ClientSecret });
//            }
//            catch (StripeException stripeEx)
//            {
//                return BadRequest($"خطأ من Stripe: {stripeEx.StripeError?.Message ?? stripeEx.Message}");
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"حدث خطأ داخلي: {ex.Message}");
//            }
//        }
//    }

//    public class CreatePaymentIntentRequest
//    {
//        public long Amount { get; set; }       // بالسنت (5000 = 50 يورو)
//        public string Currency { get; set; } = "eur";
//    }
//}