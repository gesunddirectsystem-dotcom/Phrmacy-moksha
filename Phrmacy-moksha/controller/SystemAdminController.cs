using Microsoft.AspNetCore.Mvc;
using Pharmacy_system.Repositories.SystemAdmins;
using Phrmacy_moksha.Dto;
using YourNamespace.Models;

namespace PhrmacyV2.controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemAdminController : ControllerBase
    {
        private readonly ISystemAdminRepository _repo;

        public SystemAdminController(ISystemAdminRepository repo)
        {
            _repo = repo;
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login(AdminLoginDto dto)
        {
            var admin = await _repo.Login(dto.Email, dto.Password);

            if (admin == null) return Unauthorized("Username or password incorrect");

            return Ok(new SystemAdminResponseDto
            {
                Id = admin.Id,
                Username = admin.Username,
                Password = admin.Password,
                Token = admin.Token!
            });
        }

        // إنشاء Admin جديد بدون CreatorId
        [HttpPost("create-admin")]
        public async Task<IActionResult> CreateAdmin(CreateAdminDto dto)
        {
            var newAdmin = new SystemAdmin
            {
                Username = dto.Username,
                Password = dto.Password
            };

            var created = await _repo.CreateSystemAdmin(newAdmin);

            if (created == null) return BadRequest("Failed to create admin");

            return Ok(new SystemAdminResponseDto
            {
                Id = created.Id,
                Username = created.Username,
                Password = created.Password,
                Token = created.Token!
            });
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllAdmins()
        {
            var admins = await _repo.GetAllSystemAdmins();
            return Ok(admins.Select(a => new
            {
                a.Id,
                a.Username
            }));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdmin(long id)
        {
            var result = await _repo.DeleteSystemAdmin(id);
            if (!result) return NotFound("Admin not found");
            return Ok("Admin deleted successfully");
        }


        // تغيير الباسورد
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(AdminResetPasswordDto dto)
        {
            var result = await _repo.ResetPassword(dto.Username, dto.NewPassword);

            if (!result) return NotFound("Admin not found");

            return Ok("Password updated successfully");
        }
    }
}
