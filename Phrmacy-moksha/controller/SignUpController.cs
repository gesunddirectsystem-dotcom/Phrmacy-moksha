//using Microsoft.AspNetCore.Cors;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Caching.Memory;
//using Pharmacy_system.Dto;
//using Pharmacy_system.Repositories.User;
//using Pharmacy_system.Services;
//using System.Security.Cryptography;
//using YourNamespace.Models;

//namespace Pharmacy_system.controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [EnableCors("AllowAll")]
//    public class AuthController : ControllerBase
//    {
//        private readonly IUserRepository _userRepository;
//        private readonly IEmailSender _emailSender;
//        private readonly IPasswordHasher<User> _passwordHasher;
//        private readonly IMemoryCache _cache;

//        public AuthController(IUserRepository userRepository, IEmailSender emailSender, IPasswordHasher<User> passwordHasher, IMemoryCache cache)
//        {
//            _userRepository = userRepository;
//            _emailSender = emailSender;
//            _passwordHasher = passwordHasher;
//            _cache = cache;
//        }

//        [HttpPost("send-code")]
//        [EnableCors("AllowAll")]
//        public async Task<IActionResult> SendCode([FromBody] string email)
//        {
//            var user = await _userRepository.GetByEmailAsync(email);
//            if (user == null)
//            {
//                user = new User { Email = email };
//                user.EmailActivationCode = GenerateRandomCode(6);
//                await _userRepository.CreateUserAsync(user);
//            }
//            else
//            {
//                user.EmailActivationCode = GenerateRandomCode(6);
//                await _userRepository.UpdateUserAsync(user);
//            }

//            _cache.Set(user.EmailActivationCode, email, TimeSpan.FromMinutes(5));
//            await _emailSender.SendEmailAsync(email, "Activation Code", $"Your activation code is {user.EmailActivationCode}");
//            return Ok("Activation code sent to email");
//        }

//        [HttpPost("signup")]
//        public async Task<IActionResult> SignUp([FromBody] SignUpDto dto)
//        {
//            if (!_cache.TryGetValue(dto.ActivationCode, out string email))
//                return BadRequest("Invalid or expired activation code");

//            var user = await _userRepository.GetByEmailAsync(email);
//            if (user == null) return BadRequest("User not found");

//            user.FullName = dto.FullName;
//            user.PhoneNumber = dto.PhoneNumber;
//            user.PostalCode = dto.PostalCode;
//            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
//            user.EmailConfirmed = true;

//            await _userRepository.UpdateUserAsync(user);
//            _cache.Remove(dto.ActivationCode);

//            return Ok("User created successfully");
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


//        // في UserController
//        [HttpGet("count")]
//        public async Task<ActionResult<int>> GetUsersCount()
//        {
//            try
//            {
//                var count = await _userRepository.GetUsersCountAsync();
//                return Ok(new { totalUsers = count });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { error = "حدث خطأ أثناء جلب عدد المستخدمين", details = ex.Message });
//            }
//        }
//    }
//}
