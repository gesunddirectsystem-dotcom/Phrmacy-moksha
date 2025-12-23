//using Microsoft.AspNetCore.Cors;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Caching.Memory;
//using Pharmacy_system.Dto;
//using Pharmacy_system.Repositories.User;
//using Pharmacy_system.Services;
//using System.Security.Cryptography;
//using System.Threading.Tasks;
//using YourNamespace.Models;

//namespace Pharmacy_system.controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [EnableCors("AllowAll")]
//    public class LoginController : ControllerBase
//    {
//        private readonly IUserRepository _userRepository;
//        private readonly ITokenService _tokenService;
//        private readonly IPasswordHasher<User> _passwordHasher;
//        private readonly IEmailSender _emailSender;
//        private readonly IMemoryCache _cache;

//        public LoginController(
//            IUserRepository userRepository,
//            ITokenService tokenService,
//            IEmailSender emailSender,
//            IMemoryCache cache)
//        {
//            _userRepository = userRepository;
//            _tokenService = tokenService;
//            _emailSender = emailSender;
//            _cache = cache;
//            _passwordHasher = new PasswordHasher<User>();
//        }

      
//        [HttpPost]
//        public async Task<IActionResult> Post([FromBody] LoginDto dto)
//        {
//            if (dto is null) return BadRequest();
//            var user = await _userRepository.GetByEmailAsync(dto.Email);
//            if (user is null) return Unauthorized();

//            var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash ?? string.Empty, dto.Password);
//            if (verificationResult == PasswordVerificationResult.Failed) return Unauthorized();

//            var token = _tokenService.GenerateToken(user.Id, user.Email ?? string.Empty);
//            return Ok(new { token, userId = user.Id, email = user.Email, fullName = user.FullName });
//        }

     
//        [HttpPost("forgot-password")]
//        public async Task<IActionResult> ForgotPassword([FromBody] string email)
//        {
//            if (string.IsNullOrWhiteSpace(email))
//                return BadRequest("Email is required");

//            var user = await _userRepository.GetByEmailAsync(email);
//            if (user == null)
//                return NotFound("User not found");

//            var code = GenerateRandomCode(6);
//            _cache.Set(code, email, TimeSpan.FromMinutes(10));

//            await _emailSender.SendEmailAsync(email, "Password Reset Code", $"Your password reset code is {code}");
//            return Ok("Password reset code sent to your email.");
//        }

       
//        [HttpPost("reset-password")]
//        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
//        {
//            if (!_cache.TryGetValue(dto.ActivationCode, out string email))
//                return BadRequest("Invalid or expired activation code");

//            var user = await _userRepository.GetByEmailAsync(email);
//            if (user == null)
//                return NotFound("User not found");

//            user.PasswordHash = _passwordHasher.HashPassword(user, dto.NewPassword);
//            await _userRepository.UpdateUserAsync(user);
//            _cache.Remove(dto.ActivationCode);

//            return Ok("Password reset successfully.");
//        }

      
//        private string GenerateRandomCode(int length)
//        {
//            using var rng = RandomNumberGenerator.Create();
//            var bytes = new byte[length];
//            rng.GetBytes(bytes);
//            var code = "";
//            foreach (var b in bytes) code += (b % 10).ToString();
//            return code;
//        }
//    }

//    public class ResetPasswordDto
//    {
//        public string ActivationCode { get; set; } = string.Empty;
//        public string NewPassword { get; set; } = string.Empty;
//    }
//}
