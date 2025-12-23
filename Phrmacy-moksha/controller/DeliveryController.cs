using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Pharmacy_system.Appdbcontext;
using Pharmacy_system.Services;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_system.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryController : ControllerBase
    {
        private readonly PharmacyDbContext _context;
        private readonly IConfiguration _config;
        private readonly IEmailSender _emailSender;

        public DeliveryController(
            PharmacyDbContext context,
            IConfiguration config,
            IEmailSender emailSender)
        {
            _context = context;
            _config = config;
            _emailSender = emailSender;
        }

        // ---------------- SIGNUP ----------------
        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] DeliverySignUpDto dto)
        {
            if (await _context.deliveries.AnyAsync(x => x.Email == dto.Email))
                return BadRequest("Email already registered.");

            var pharmacy = await _context.Pharmacies
                .FirstOrDefaultAsync(x => x.ApiKey == dto.PharmacyApiKey);

            if (pharmacy == null)
                return BadRequest("Invalid pharmacy API key.");

            string activationCode = new Random().Next(100000, 999999).ToString();

            var delivery = new Delivery
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = dto.Password,
                PhoneNumber = dto.PhoneNumber,
                PharmacyId = pharmacy.Id,
                Status = "Pending",
                IsAvailable = false,
                ActivationCode = activationCode,
                IsActivated = false
            };

            _context.deliveries.Add(delivery);
            await _context.SaveChangesAsync();

            await _emailSender.SendEmailAsync(dto.Email, "Activation Code",
                $"<h2>Your activation code is:</h2><h1>{activationCode}</h1>");

            return Ok(new
            {
                message = "Delivery account created. Activation code sent.",
                pharmacyId = pharmacy.Id,
                pharmacyName = pharmacy.PharmacyName
            });
        }

        // ---------------- ACTIVATE ACCOUNT ----------------
        [HttpPost("activate")]
        public async Task<IActionResult> Activate([FromBody] DeliveryActivationDto dto)
        {
            var d = await _context.deliveries
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (d == null)
                return NotFound("Email not found.");

            if (d.ActivationCode != dto.ActivationCode)
                return BadRequest("Incorrect activation code.");

            d.IsActivated = true;
            d.Status = "Active";
            await _context.SaveChangesAsync();

            return Ok("Account activated successfully.");
        }

        // ---------------- LOGIN ----------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] DeliveryLoginDto dto)
        {
            var d = await _context.deliveries
                .Include(x => x.Pharmacy) // نجيب بيانات الصيدلية
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (d == null || d.PasswordHash != dto.Password)
                return Unauthorized("Invalid credentials.");

            if (!d.IsActivated)
                return Unauthorized("Account not activated.");

            string token = GenerateJwt(d);

            return Ok(new
            {
                token,
                id = d.Id,
                pharmacyId = d.PharmacyId,
                pharmacyName = d.Pharmacy?.PharmacyName
            });
        }


        // ---------------- RESET PASSWORD ----------------
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] DeliveryResetPasswordDto dto)
        {
            var d = await _context.deliveries
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (d == null)
                return NotFound("Email not found.");

            d.PasswordHash = dto.NewPassword;
            await _context.SaveChangesAsync();

            await _emailSender.SendEmailAsync(dto.Email, "Password Updated",
                "<p>Your delivery password has been updated successfully.</p>");

            return Ok("Password updated.");
        }
        [HttpPost("request-reset-password")]
        public async Task<IActionResult> RequestResetPassword([FromBody] DeliveryResetPasswordRequestDto dto)
        {
            var delivery = await _context.deliveries.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if (delivery == null)
                return NotFound("Email not found.");

            // توليد كود مؤقت
            delivery.ActivationCode = new Random().Next(100000, 999999).ToString();
            await _context.SaveChangesAsync();

            await _emailSender.SendEmailAsync(dto.Email, "Password Reset Code",
                $"<p>Your password reset code is: <b>{delivery.ActivationCode}</b></p>");

            return Ok("Verification code sent to your email.");
        }

        [HttpPost("verify-reset-password")]
        public async Task<IActionResult> VerifyResetPassword([FromBody] DeliveryResetPasswordVerifyDto dto)
        {
            // جلب الدليفري من قاعدة البيانات
            var delivery = await _context.deliveries
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (delivery == null)
                return NotFound("Email not found.");

            // التحقق من كود التحقق
            if (delivery.ActivationCode != dto.VerificationCode)
                return BadRequest("Incorrect verification code.");

            // تحديث الباسورد
            delivery.PasswordHash = dto.NewPassword;

            // تحديث ActivationCode بالكود الجديد اللي ادخله المستخدم
            delivery.ActivationCode = dto.VerificationCode; // حفظه بدل القديم

            // حفظ التغييرات في قاعدة البيانات
            await _context.SaveChangesAsync();

            // إرسال رسالة تأكيد
            await _emailSender.SendEmailAsync(dto.Email, "Password Updated",
                "<p>Your password has been updated successfully.</p>");

            return Ok("Password updated successfully.");
        }



        // ---------------- JWT ----------------
        private string GenerateJwt(Delivery d)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

            var claims = new[]
            {
                new Claim("id", d.Id.ToString()),
                new Claim("email", d.Email),
                new Claim("pharmacyId", d.PharmacyId.ToString())
            };

            var token = new JwtSecurityToken(
                expires: DateTime.Now.AddDays(1),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256),
                claims: claims
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
