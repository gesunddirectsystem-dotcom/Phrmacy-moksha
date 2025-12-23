//using Microsoft.AspNetCore.Mvc;
//using Pharmacy_management_system.DTOs;
//using Pharmacy_management_system.Models;
//using Pharmacy_management_system.Repositories.Interfaces;
//using Pharmacy_management_system.Services;

//namespace Pharmacy_management_system.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class KlarnaPaymentsController : ControllerBase
//    {
//        private readonly IKlarnaService _klarnaService;
//        private readonly IPaymentRepository _paymentRepository;
//        private readonly ILogger<KlarnaPaymentsController> _logger;

//        public KlarnaPaymentsController(
//            IKlarnaService klarnaService,
//            IPaymentRepository paymentRepository,
//            ILogger<KlarnaPaymentsController> logger)
//        {
//            _klarnaService = klarnaService;
//            _paymentRepository = paymentRepository;
//            _logger = logger;
//        }

//        // POST: api/klarnapayments/session
//        [HttpPost("session")]
//        public async Task<ActionResult<KlarnaSessionResponse>> CreateSession([FromBody] KlarnaPaymentRequestDto request)
//        {
//            try
//            {
//                if (!ModelState.IsValid)
//                {
//                    return BadRequest(ModelState);
//                }

//                _logger.LogInformation("🔹 Creating Klarna session for user {UserId}, amount {Amount}", request.UserId, request.Amount);

//                var session = await _klarnaService.CreateSessionAsync(request);

//                // حفظ بيانات الجلسة مؤقتاً في قاعدة البيانات
//                var payment = new Payment
//                {
//                    UserId = request.UserId,
//                    Amount = request.Amount,
//                    Currency = request.Currency,
//                    PaymentMethod = "Klarna",
//                    PaymentStatus = "session_created",
//                    KlarnaSessionId = session.SessionId,
//                    Description = request.Description,
//                    CreatedAt = DateTime.UtcNow
//                };

//                var createdPayment = await _paymentRepository.CreatePaymentAsync(payment);

//                _logger.LogInformation("✅ Klarna session created successfully. SessionId: {SessionId}, PaymentId: {PaymentId}",
//                    session.SessionId, createdPayment.Id);

//                return Ok(new
//                {
//                    Success = true,
//                    SessionId = session.SessionId,
//                    ClientToken = session.ClientToken,
//                    PaymentMethods = session.PaymentMethods,
//                    PaymentId = createdPayment.Id
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Error creating Klarna session for user {UserId}", request.UserId);
//                return StatusCode(500, new { Success = false, Message = "Failed to create payment session" });
//            }
//        }

//        // POST: api/klarnapayments/confirm
//        [HttpPost("confirm")]
//        public async Task<ActionResult> ConfirmPayment([FromBody] KlarnaConfirmationDto confirmation)
//        {
//            try
//            {
//                if (!ModelState.IsValid)
//                {
//                    return BadRequest(ModelState);
//                }

//                _logger.LogInformation("🔹 Confirming payment with OrderId: {OrderId}", confirmation.OrderId);

//                // 🔹 التصحيح: جلب البيانات الأصلية من الداتابيز
//                if (!long.TryParse(confirmation.OrderId, out var paymentId))
//                {
//                    return BadRequest(new { Success = false, Message = "Invalid OrderId format" });
//                }

//                var originalPayment = await _paymentRepository.GetPaymentByIdAsync(paymentId);
//                if (originalPayment == null)
//                {
//                    return NotFound(new { Success = false, Message = $"Payment with ID {confirmation.OrderId} not found." });
//                }

//                // 🔹 بناء الـ request من البيانات المحفوظة
//                var originalRequest = new KlarnaPaymentRequestDto
//                {
//                    UserId = originalPayment.UserId,
//                    Amount = originalPayment.Amount,
//                    Currency = originalPayment.Currency,
//                    Country = "DE", // يمكن تخزينها في الداتابيز مستقبلاً
//                    Locale = "de-DE",
//                    OrderLines = new List<KlarnaOrderLine>
//                    {
//                        new()
//                        {
//                            Name = originalPayment.Description ?? "Pharmacy Product",
//                            Quantity = 1,
//                            UnitPrice = originalPayment.Amount,
//                            TotalAmount = originalPayment.Amount,
//                            Type = "physical"
//                        }
//                    },
//                    Description = originalPayment.Description
//                };

//                var order = await _klarnaService.CreateOrderAsync(confirmation.AuthorizationToken, originalRequest);

//                // تحديث حالة الدفع
//                originalPayment.KlarnaOrderId = order.OrderId;
//                originalPayment.PaymentStatus = order.Status;
//                originalPayment.AuthorizationToken = confirmation.AuthorizationToken;
//                originalPayment.UpdatedAt = DateTime.UtcNow;

//                await _paymentRepository.UpdatePaymentAsync(originalPayment);

//                _logger.LogInformation("✅ Payment confirmed successfully. KlarnaOrderId: {KlarnaOrderId}, Status: {Status}",
//                    order.OrderId, order.Status);

//                return Ok(new
//                {
//                    Success = true,
//                    OrderId = order.OrderId,
//                    Status = order.Status,
//                    PaymentId = paymentId,
//                    Message = "Payment confirmed successfully"
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Error confirming Klarna payment for OrderId: {OrderId}", confirmation.OrderId);
//                return StatusCode(500, new { Success = false, Message = "Failed to confirm payment" });
//            }
//        }

//        // GET: api/klarnapayments/order/{orderId}
//        [HttpGet("order/{orderId}")]
//        public async Task<ActionResult> GetOrderStatus(string orderId)
//        {
//            try
//            {
//                _logger.LogInformation("🔹 Getting order status for: {OrderId}", orderId);

//                var order = await _klarnaService.GetOrderAsync(orderId);

//                _logger.LogInformation("✅ Order status retrieved. Status: {Status}, FraudStatus: {FraudStatus}",
//                    order.Status, order.FraudStatus);

//                return Ok(new
//                {
//                    Success = true,
//                    OrderId = order.OrderId,
//                    Status = order.Status,
//                    FraudStatus = order.FraudStatus
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Error getting Klarna order status for: {OrderId}", orderId);
//                return StatusCode(500, new { Success = false, Message = "Failed to get order status" });
//            }
//        }

//        // POST: api/klarnapayments/capture
//        [HttpPost("capture")]
//        public async Task<ActionResult> CapturePayment([FromBody] KlarnaCaptureRequestDto captureRequest)
//        {
//            try
//            {
//                _logger.LogInformation("🔹 Capturing payment for OrderId: {OrderId}, Amount: {Amount}",
//                    captureRequest.OrderId, captureRequest.Amount);

//                var success = await _klarnaService.CapturePaymentAsync(captureRequest.OrderId, captureRequest.Amount);

//                if (success)
//                {
//                    // البحث عن الـ payment المرتبط بالـ order
//                    var payments = await _paymentRepository.GetAllPaymentsAsync();
//                    var payment = payments.FirstOrDefault(p => p.KlarnaOrderId == captureRequest.OrderId);

//                    if (payment != null)
//                    {
//                        payment.PaymentStatus = "captured";
//                        payment.UpdatedAt = DateTime.UtcNow;
//                        await _paymentRepository.UpdatePaymentAsync(payment);
//                    }

//                    _logger.LogInformation("✅ Payment captured successfully for OrderId: {OrderId}", captureRequest.OrderId);

//                    return Ok(new
//                    {
//                        Success = true,
//                        Message = "Payment captured successfully",
//                        OrderId = captureRequest.OrderId
//                    });
//                }
//                else
//                {
//                    _logger.LogWarning("⚠️ Failed to capture payment for OrderId: {OrderId}", captureRequest.OrderId);
//                    return BadRequest(new { Success = false, Message = "Failed to capture payment" });
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Error capturing Klarna payment for OrderId: {OrderId}", captureRequest.OrderId);
//                return StatusCode(500, new { Success = false, Message = "Failed to capture payment" });
//            }
//        }

//        // POST: api/klarnapayments/cancel
//        [HttpPost("cancel")]
//        public async Task<ActionResult> CancelPayment([FromBody] KlarnaCancelRequestDto cancelRequest)
//        {
//            try
//            {
//                _logger.LogInformation("🔹 Cancelling payment for OrderId: {OrderId}", cancelRequest.OrderId);

//                var success = await _klarnaService.CancelPaymentAsync(cancelRequest.OrderId);

//                if (success)
//                {
//                    // البحث عن الـ payment المرتبط بالـ order
//                    var payments = await _paymentRepository.GetAllPaymentsAsync();
//                    var payment = payments.FirstOrDefault(p => p.KlarnaOrderId == cancelRequest.OrderId);

//                    if (payment != null)
//                    {
//                        payment.PaymentStatus = "cancelled";
//                        payment.UpdatedAt = DateTime.UtcNow;
//                        await _paymentRepository.UpdatePaymentAsync(payment);
//                    }

//                    _logger.LogInformation("✅ Payment cancelled successfully for OrderId: {OrderId}", cancelRequest.OrderId);

//                    return Ok(new
//                    {
//                        Success = true,
//                        Message = "Payment cancelled successfully",
//                        OrderId = cancelRequest.OrderId
//                    });
//                }
//                else
//                {
//                    _logger.LogWarning("⚠️ Failed to cancel payment for OrderId: {OrderId}", cancelRequest.OrderId);
//                    return BadRequest(new { Success = false, Message = "Failed to cancel payment" });
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Error cancelling Klarna payment for OrderId: {OrderId}", cancelRequest.OrderId);
//                return StatusCode(500, new { Success = false, Message = "Failed to cancel payment" });
//            }
//        }

//        // POST: api/klarnapayments/refund
//        [HttpPost("refund")]
//        public async Task<ActionResult> RefundPayment([FromBody] KlarnaRefundRequestDto refundRequest)
//        {
//            try
//            {
//                _logger.LogInformation("🔹 Refunding payment for OrderId: {OrderId}, Amount: {Amount}",
//                    refundRequest.OrderId, refundRequest.Amount);

//                var success = await _klarnaService.RefundPaymentAsync(refundRequest.OrderId, refundRequest.Amount);

//                if (success)
//                {
//                    // البحث عن الـ payment المرتبط بالـ order
//                    var payments = await _paymentRepository.GetAllPaymentsAsync();
//                    var payment = payments.FirstOrDefault(p => p.KlarnaOrderId == refundRequest.OrderId);

//                    if (payment != null)
//                    {
//                        payment.PaymentStatus = "refunded";
//                        payment.UpdatedAt = DateTime.UtcNow;
//                        await _paymentRepository.UpdatePaymentAsync(payment);
//                    }

//                    _logger.LogInformation("✅ Payment refunded successfully for OrderId: {OrderId}", refundRequest.OrderId);

//                    return Ok(new
//                    {
//                        Success = true,
//                        Message = "Payment refunded successfully",
//                        OrderId = refundRequest.OrderId,
//                        RefundAmount = refundRequest.Amount
//                    });
//                }
//                else
//                {
//                    _logger.LogWarning("⚠️ Failed to refund payment for OrderId: {OrderId}", refundRequest.OrderId);
//                    return BadRequest(new { Success = false, Message = "Failed to refund payment" });
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Error refunding Klarna payment for OrderId: {OrderId}", refundRequest.OrderId);
//                return StatusCode(500, new { Success = false, Message = "Failed to refund payment" });
//            }
//        }

//        // GET: api/klarnapayments/success
//        [HttpGet("success")]
//        public IActionResult PaymentSuccess()
//        {
//            _logger.LogInformation("✅ Payment completed successfully - Success callback");
//            return Ok(new { Message = "Payment completed successfully" });
//        }

//        // GET: api/klarnapayments/cancel
//        [HttpGet("cancel")]
//        public IActionResult PaymentCancel()
//        {
//            _logger.LogInformation("⚠️ Payment was cancelled - Cancel callback");
//            return Ok(new { Message = "Payment was cancelled" });
//        }

//        // GET: api/klarnapayments/error
//        [HttpGet("error")]
//        public IActionResult PaymentError()
//        {
//            _logger.LogError("❌ An error occurred during payment - Error callback");
//            return BadRequest(new { Message = "An error occurred during payment" });
//        }

//        // GET: api/klarnapayments/test
//        [HttpGet("test")]
//        public IActionResult TestEndpoint()
//        {
//            _logger.LogInformation("🧪 Klarna Payments Test Endpoint called");
//            return Ok(new
//            {
//                Success = true,
//                Message = "Klarna Payments API is running",
//                Timestamp = DateTime.UtcNow,
//                Version = "1.0"
//            });
//        }
//    }

//    // DTOs إضافية للـ Controller
//    public class KlarnaCaptureRequestDto
//    {
//        public string OrderId { get; set; } = string.Empty;
//        public decimal Amount { get; set; }
//    }

//    public class KlarnaCancelRequestDto
//    {
//        public string OrderId { get; set; } = string.Empty;
//    }

//    public class KlarnaRefundRequestDto
//    {
//        public string OrderId { get; set; } = string.Empty;
//        public decimal Amount { get; set; }
//    }
//}