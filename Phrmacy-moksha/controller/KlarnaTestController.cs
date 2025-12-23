//using Microsoft.AspNetCore.Mvc;
//using Pharmacy_management_system.DTOs;
//using Pharmacy_management_system.Models;
//using Pharmacy_management_system.Repositories.Interfaces;
//using Pharmacy_management_system.Services;

//namespace Pharmacy_management_system.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class KlarnaTestController : ControllerBase
//    {
//        private readonly IKlarnaService _klarnaService;
//        private readonly IPaymentRepository _paymentRepository;
//        private readonly ILogger<KlarnaTestController> _logger;

//        public KlarnaTestController(
//            IKlarnaService klarnaService,
//            IPaymentRepository paymentRepository,
//            ILogger<KlarnaTestController> logger)
//        {
//            _klarnaService = klarnaService;
//            _paymentRepository = paymentRepository;
//            _logger = logger;
//        }

//        // GET: api/klarnatest/runall
//        [HttpGet("runall")]
//        public async Task<ActionResult> RunAllTests()
//        {
//            var testResults = new List<object>();

//            try
//            {
//                // 🔹 Test 1: Create Session
//                _logger.LogInformation("🧪 Starting Test 1: Create Session");
//                var sessionResult = await TestCreateSession();
//                testResults.Add(sessionResult);

//                // 🔹 Test 2: Confirm Payment  
//                _logger.LogInformation("🧪 Starting Test 2: Confirm Payment");
//                var confirmResult = await TestConfirmPayment(sessionResult);
//                testResults.Add(confirmResult);

//                // 🔹 Test 3: Get Order Status
//                _logger.LogInformation("🧪 Starting Test 3: Get Order Status");
//                var statusResult = await TestGetOrderStatus(confirmResult);
//                testResults.Add(statusResult);

//                // 🔹 Test 4: Capture Payment
//                _logger.LogInformation("🧪 Starting Test 4: Capture Payment");
//                var captureResult = await TestCapturePayment(confirmResult);
//                testResults.Add(captureResult);

//                return Ok(new
//                {
//                    Success = true,
//                    Message = "All tests completed successfully",
//                    Tests = testResults
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Test suite failed");
//                return StatusCode(500, new
//                {
//                    Success = false,
//                    Message = "Test suite failed",
//                    Error = ex.Message,
//                    CompletedTests = testResults
//                });
//            }
//        }

//        // 🔹 Test 1: Create Session
//        private async Task<dynamic> TestCreateSession()
//        {
//            var testRequest = new KlarnaPaymentRequestDto
//            {
//                UserId = 1, // test user
//                Amount = 99.99m,
//                Currency = "USD",
//                Country = "US",
//                Locale = "en-US",
//                OrderLines = new List<KlarnaOrderLine>
//                {
//                    new()
//                    {
//                        Name = "Test Product - Vitamin C",
//                        Quantity = 2,
//                        UnitPrice = 49.99m,
//                        TotalAmount = 99.98m,
//                        Type = "physical"
//                    }
//                },
//                Customer = new KlarnaCustomer
//                {
//                    Email = "testuser@example.com",
//                    Phone = "+20123456789",
//                    BillingAddress = new KlarnaAddress
//                    {
//                        Street = "123 Test Street",
//                        City = "Cairo",
//                        PostalCode = "11511",
//                        Country = "EG"
//                    }
//                },
//                Description = "Test Order - Vitamins"
//            };

//            var session = await _klarnaService.CreateSessionAsync(testRequest);

//            // Save to database
//            var payment = new Payment
//            {
//                UserId = testRequest.UserId,
//                Amount = testRequest.Amount,
//                Currency = testRequest.Currency,
//                PaymentMethod = "Klarna",
//                PaymentStatus = "session_created",
//                KlarnaSessionId = session.SessionId,
//                Description = testRequest.Description,
//                CreatedAt = DateTime.UtcNow
//            };

//            var savedPayment = await _paymentRepository.CreatePaymentAsync(payment);

//            return new
//            {
//                Test = "CreateSession",
//                Status = "✅ PASSED",
//                SessionId = session.SessionId,
//                PaymentId = savedPayment.Id,
//                ClientToken = session.ClientToken
//            };
//        }

//        // 🔹 Test 2: Confirm Payment
//        private async Task<dynamic> TestConfirmPayment(dynamic sessionResult)
//        {
//            var paymentId = (long)sessionResult.PaymentId;

//            var confirmation = new KlarnaConfirmationDto
//            {
//                AuthorizationToken = $"mock_auth_token_{Guid.NewGuid()}",
//                OrderId = paymentId.ToString()
//            };

//            // Get the original payment
//            var originalPayment = await _paymentRepository.GetPaymentByIdAsync(paymentId);
//            if (originalPayment == null)
//                throw new Exception("Payment not found for confirmation");

//            var originalRequest = new KlarnaPaymentRequestDto
//            {
//                UserId = originalPayment.UserId,
//                Amount = originalPayment.Amount,
//                Currency = originalPayment.Currency,
//                Country = "US",
//                Locale = "en-US",
//                OrderLines = new List<KlarnaOrderLine>
//                {
//                    new()
//                    {
//                        Name = originalPayment.Description ?? "Test Product",
//                        Quantity = 1,
//                        UnitPrice = originalPayment.Amount,
//                        TotalAmount = originalPayment.Amount,
//                        Type = "physical"
//                    }
//                },
//                Description = originalPayment.Description
//            };

//            var order = await _klarnaService.CreateOrderAsync(confirmation.AuthorizationToken, originalRequest);

//            // Update payment
//            originalPayment.KlarnaOrderId = order.OrderId;
//            originalPayment.PaymentStatus = order.Status;
//            originalPayment.AuthorizationToken = confirmation.AuthorizationToken;
//            originalPayment.UpdatedAt = DateTime.UtcNow;

//            await _paymentRepository.UpdatePaymentAsync(originalPayment);

//            return new
//            {
//                Test = "ConfirmPayment",
//                Status = "✅ PASSED",
//                OrderId = order.OrderId,
//                PaymentStatus = order.Status,
//                PaymentId = paymentId
//            };
//        }

//        // 🔹 Test 3: Get Order Status
//        private async Task<dynamic> TestGetOrderStatus(dynamic confirmResult)
//        {
//            var orderId = (string)confirmResult.OrderId;
//            var order = await _klarnaService.GetOrderAsync(orderId);

//            return new
//            {
//                Test = "GetOrderStatus",
//                Status = "✅ PASSED",
//                OrderId = order.OrderId,
//                CurrentStatus = order.Status,
//                FraudStatus = order.FraudStatus
//            };
//        }

//        // 🔹 Test 4: Capture Payment
//        private async Task<dynamic> TestCapturePayment(dynamic confirmResult)
//        {
//            var orderId = (string)confirmResult.OrderId;
//            var paymentId = (long)confirmResult.PaymentId;

//            var success = await _klarnaService.CapturePaymentAsync(orderId, 99.99m);

//            if (success)
//            {
//                // Update payment status
//                var payment = await _paymentRepository.GetPaymentByIdAsync(paymentId);
//                if (payment != null)
//                {
//                    payment.PaymentStatus = "captured";
//                    payment.UpdatedAt = DateTime.UtcNow;
//                    await _paymentRepository.UpdatePaymentAsync(payment);
//                }

//                return new
//                {
//                    Test = "CapturePayment",
//                    Status = "✅ PASSED",
//                    OrderId = orderId,
//                    Message = "Payment captured successfully"
//                };
//            }
//            else
//            {
//                throw new Exception("Capture payment failed");
//            }
//        }

//        // GET: api/klarnatest/checkdatabase
//        [HttpGet("checkdatabase")]
//        public async Task<ActionResult> CheckDatabase()
//        {
//            var payments = await _paymentRepository.GetAllPaymentsAsync();
//            var klarnaPayments = payments.Where(p => p.PaymentMethod == "Klarna").ToList();

//            return Ok(new
//            {
//                TotalKlarnaPayments = klarnaPayments.Count,
//                Payments = klarnaPayments.Select(p => new
//                {
//                    p.Id,
//                    p.UserId,
//                    p.Amount,
//                    p.PaymentStatus,
//                    p.KlarnaSessionId,
//                    p.KlarnaOrderId,
//                    p.CreatedAt
//                })
//            });
//        }

//        // POST: api/klarnatest/cleartestdata
//        [HttpPost("cleartestdata")]
//        public async Task<ActionResult> ClearTestData()
//        {
//            var payments = await _paymentRepository.GetAllPaymentsAsync();
//            var testPayments = payments.Where(p => p.PaymentMethod == "Klarna" && p.Description.Contains("Test")).ToList();

//            foreach (var payment in testPayments)
//            {
//                await _paymentRepository.DeletePaymentAsync(payment.Id);
//            }

//            return Ok(new
//            {
//                Message = $"Cleared {testPayments.Count} test payments",
//                DeletedIds = testPayments.Select(p => p.Id)
//            });
//        }
//    }
//}