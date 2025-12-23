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
    public class PharmacistController : ControllerBase
    {
        private readonly PharmacyDbContext _context;
        private readonly IConfiguration _config;
        private readonly IEmailSender _emailSender;

        public PharmacistController(
            PharmacyDbContext context,
            IConfiguration config,
            IEmailSender emailSender)
        {
            _context = context;
            _config = config;
            _emailSender = emailSender;
        }


        [HttpPost("request-reset-password")]
        public async Task<IActionResult> RequestResetPassword([FromBody] PharmacistResetPasswordRequestDto dto)
        {
            var pharmacist = await _context.pharmacists
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (pharmacist == null)
                return NotFound("Email not found.");

            // توليد كود جديد
            pharmacist.ActivationCode = new Random().Next(100000, 999999).ToString();

            await _context.SaveChangesAsync();

            await _emailSender.SendEmailAsync(dto.Email, "Password Reset Code",
                $"<p>Your password reset code is: <b>{pharmacist.ActivationCode}</b></p>");

            return Ok("Verification code sent to your email.");
        }


        [HttpPost("verify-reset-password")]
        public async Task<IActionResult> VerifyResetPassword([FromBody] PharmacistResetPasswordVerifyDto dto)
        {
            var pharmacist = await _context.pharmacists
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (pharmacist == null)
                return NotFound("Email not found.");

            if (pharmacist.ActivationCode != dto.VerificationCode)
                return BadRequest("Incorrect verification code.");

            // تحديث الباسورد
            pharmacist.PasswordHash = dto.NewPassword;

            // تحديث الكود الجديد بدل القديم
            pharmacist.ActivationCode = dto.VerificationCode;

            await _context.SaveChangesAsync();

            await _emailSender.SendEmailAsync(dto.Email, "Password Updated",
                "<p>Your password has been updated successfully.</p>");

            return Ok("Password updated successfully.");
        }







        // ---------------- SIGNUP ----------------
        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] PharmacistSignUpDto dto)
        {
            if (await _context.pharmacists.AnyAsync(x => x.Email == dto.Email))
                return BadRequest("Email already registered.");

            var pharmacy = await _context.Pharmacies
                .FirstOrDefaultAsync(x => x.ApiKey == dto.ApiKey);

            if (pharmacy == null)
                return BadRequest("Invalid pharmacy API key.");

            string activationCode = new Random().Next(100000, 999999).ToString();

            var pharmacist = new Pharmacist
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = dto.Password,
                PhoneNumber = dto.PhoneNumber,
                PharmacyId = pharmacy.Id,
                Status = "Pending",
                ActivationCode = activationCode,
                IsActivated = false
            };

            _context.pharmacists.Add(pharmacist);
            await _context.SaveChangesAsync();

            await _emailSender.SendEmailAsync(dto.Email, "Activation Code",
                $"<h3>Your activation code is:</h3><h1>{activationCode}</h1>");

            return Ok(new
            {
                message = "Account created. Activation code sent to email.",
                pharmacyId = pharmacy.Id,
                pharmacyName = pharmacy.PharmacyName
            });
        }

        // ---------------- ACTIVATE ACCOUNT ----------------
        [HttpPost("activate")]
        public async Task<IActionResult> Activate([FromBody] PharmacistActivationDto dto)
        {
            var user = await _context.pharmacists
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user == null)
                return NotFound("Email not found.");

            if (user.ActivationCode != dto.ActivationCode)
                return BadRequest("Incorrect activation code.");

            user.IsActivated = true;
            user.Status = "Active";
            await _context.SaveChangesAsync();

            return Ok("Account activated successfully.");
        }

        // ---------------- LOGIN ----------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] PharmacistLoginDto dto)
        {
            var user = await _context.pharmacists
                .Include(p => p.Pharmacy) 
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user == null || user.PasswordHash != dto.Password)
                return Unauthorized("Invalid email or password.");

            if (!user.IsActivated)
                return Unauthorized("Account not activated.");

            string token = GenerateJwt(user);

            return Ok(new
            {
                token,
                id = user.Id,
                pharmacyId = user.PharmacyId,
                pharmacyName = user.Pharmacy?.PharmacyName
            });
        }



        // ---------------- JWT ----------------
        private string GenerateJwt(Pharmacist p)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

            var claims = new[]
            {
                new Claim("id", p.Id.ToString()),
                new Claim("email", p.Email),
                new Claim("pharmacyId", p.PharmacyId.ToString())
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
        // ---------------- DELETE PHARMACIST ----------------
        [HttpDelete("pharmacist/{id}")]
        public async Task<IActionResult> DeletePharmacist(long id)
        {
            var pharmacist = await _context.pharmacists.FindAsync(id);

            if (pharmacist == null)
                return NotFound("Pharmacist not found.");

            _context.pharmacists.Remove(pharmacist);
            await _context.SaveChangesAsync();

            return Ok("Pharmacist deleted successfully.");
        }


        // ---------------- DELETE DELIVERY ----------------
        [HttpDelete("delivery/{id}")]
        public async Task<IActionResult> DeleteDelivery(long id)
        {
            var delivery = await _context.deliveries.FindAsync(id);

            if (delivery == null)
                return NotFound("Delivery employee not found.");

            _context.deliveries.Remove(delivery);
            await _context.SaveChangesAsync();

            return Ok("Delivery employee deleted successfully.");
        }



        // ---------------- GET PHARMACIST BY ID ----------------
        [HttpGet("pharmacist/{id}")]
        public async Task<IActionResult> GetPharmacistById(long id)
        {
            var pharmacist = await _context.pharmacists
                .Include(p => p.Pharmacy)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (pharmacist == null)
                return NotFound("Pharmacist not found.");

            return Ok(new
            {
                pharmacist.Id,
                pharmacist.FullName,
                pharmacist.Email,
                pharmacist.PhoneNumber,
                pharmacist.Status,
                pharmacist.IsActivated,
                pharmacist.PharmacyId,
                pharmacyName = pharmacist.Pharmacy?.PharmacyName
            });
        }

        [HttpGet("all-staff")]
        public async Task<IActionResult> GetAllStaff()
        {
            // --- Get all Pharmacists ---
            var pharmacists = await _context.pharmacists
                .Include(x => x.Pharmacy)
                .Select(x => new
                {
                    x.Id,
                    x.FullName,
                    x.Email,
                    x.PhoneNumber,
                    x.Status,
                    x.IsActivated,
                    x.PharmacyId,
                    PharmacyName = x.Pharmacy.PharmacyName,
                    Role = "Pharmacist"
                })
                .ToListAsync();

            // --- Get all Delivery employees ---
            var deliveries = await _context.deliveries
                .Include(x => x.Pharmacy)
                .Select(x => new
                {
                    x.Id,
                    x.FullName,
                    x.Email,
                    x.PhoneNumber,
                    x.Status,
                    x.IsActivated,
                    x.PharmacyId,
                    PharmacyName = x.Pharmacy.PharmacyName,
                    Role = "Delivery"
                })
                .ToListAsync();

            // Combine both lists
            var staff = pharmacists.Concat(deliveries).ToList();

            return Ok(staff);
        }


        // ---------------- GET DELIVERY BY ID ----------------
        [HttpGet("delivery/{id}")]
        public async Task<IActionResult> GetDeliveryById(long id)
        {
            var delivery = await _context.deliveries
                .Include(d => d.Pharmacy)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (delivery == null)
                return NotFound("Delivery employee not found.");

            return Ok(new
            {
                delivery.Id,
                delivery.FullName,
                delivery.Email,
                delivery.PhoneNumber,
                delivery.Status,
                delivery.IsActivated,
                delivery.PharmacyId,
                pharmacyName = delivery.Pharmacy?.PharmacyName
            });
        }
        public class UpdateStaffFullDto
        {
            public string FullName { get; set; }
            public string Email { get; set; }           // لو حابب تعدل الإيميل
            public string PhoneNumber { get; set; }
            public string Status { get; set; }
            public bool? IsActivated { get; set; }     // لتفعيل أو إلغاء تفعيل
            public long? PharmacyId { get; set; }      // لتغيير الصيدلية
        }
        [HttpPut("staff/{role}/{id}")]
        public async Task<IActionResult> UpdateStaff(string role, long id, [FromBody] UpdateStaffFullDto dto)
        {
            if (role.ToLower() == "pharmacist")
            {
                var staff = await _context.pharmacists.FindAsync(id);
                if (staff == null) return NotFound("Pharmacist not found.");

                staff.FullName = dto.FullName ?? staff.FullName;
                staff.Email = dto.Email ?? staff.Email;
                staff.PhoneNumber = dto.PhoneNumber ?? staff.PhoneNumber;
                staff.Status = dto.Status ?? staff.Status;
                staff.IsActivated = dto.IsActivated ?? staff.IsActivated;
                if (dto.PharmacyId.HasValue) staff.PharmacyId = dto.PharmacyId.Value;

                await _context.SaveChangesAsync();
                return Ok("Pharmacist updated successfully.");
            }
            else if (role.ToLower() == "delivery")
            {
                var staff = await _context.deliveries.FindAsync(id);
                if (staff == null) return NotFound("Delivery employee not found.");

                staff.FullName = dto.FullName ?? staff.FullName;
                staff.Email = dto.Email ?? staff.Email;
                staff.PhoneNumber = dto.PhoneNumber ?? staff.PhoneNumber;
                staff.Status = dto.Status ?? staff.Status;
                staff.IsActivated = dto.IsActivated ?? staff.IsActivated;
                if (dto.PharmacyId.HasValue) staff.PharmacyId = dto.PharmacyId.Value;

                await _context.SaveChangesAsync();
                return Ok("Delivery employee updated successfully.");
            }
            else
            {
                return BadRequest("Invalid role. Use 'pharmacist' or 'delivery'.");
            }
        }



        [HttpGet("{pharmacyId}")]
        public async Task<IActionResult> GetStaff(long pharmacyId)
        {
            // --- Get Pharmacists ---
            var pharmacists = await _context.pharmacists
                .Where(x => x.PharmacyId == pharmacyId)
                .Select(x => new StaffDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    Role = "Pharmacist"
                })
                .ToListAsync();

            // --- Get Delivery employees ---
            var deliveries = await _context.deliveries
                .Where(x => x.PharmacyId == pharmacyId)
                .Select(x => new StaffDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    Role = "Delivery"
                })
                .ToListAsync();

            // Combine both
            var staff = pharmacists.Concat(deliveries).ToList();

            return Ok(staff);
        }
    }
}
