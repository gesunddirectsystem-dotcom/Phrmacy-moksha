//using Microsoft.AspNetCore.Mvc;
//using Pharmacy_management_system.Dto;
//using Pharmacy_management_system.Models;
//using Pharmacy_management_system.Repositories.Favourite;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace Pharmacy_management_system.controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class FavouriteController : ControllerBase
//    {
//        private readonly IRepo_Favourite _repo;

//        public FavouriteController(IRepo_Favourite repo)
//        {
//            _repo = repo;
//        }

//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<FavouriteDto>>> GetAll()
//        {
//            var favourites = await _repo.GetAllAsync();
//            return Ok(favourites);
//        }

//        [HttpGet("{id:long}")]
//        public async Task<ActionResult<FavouriteDto>> GetById(long id)
//        {
//            var favourite = await _repo.GetByIdAsync(id);
//            if (favourite == null) return NotFound();
//            return Ok(favourite);
//        }

//        // الدالة الجديدة علشان تجيب الفافوريت بتاعة اليوزر
//        [HttpGet("user/{userId:long}")]
//        public async Task<ActionResult<IEnumerable<FavouriteDto>>> GetByUserId(long userId)
//        {
//            var favourites = await _repo.GetByUserIdAsync(userId);
//            return Ok(favourites);
//        }

//        [HttpPost]
//        public async Task<ActionResult<FavouriteDto>> Create([FromBody] FavouriteDto dto)
//        {
//            if (!ModelState.IsValid) return BadRequest(ModelState);
//            var created = await _repo.CreateAsync(dto);
//            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
//        }

//        [HttpPut("{id:long}")]
//        public async Task<IActionResult> Update(long id, [FromBody] FavouriteDto dto)
//        {
//            if (id != dto.Id) return BadRequest();
//            var updated = await _repo.UpdateAsync(dto);
//            if (updated == null) return NotFound();
//            return Ok(updated);
//        }

//        [HttpDelete("{id:long}")] 
//        public async Task<IActionResult> Delete(long id)
//        {
//            var deleted = await _repo.DeleteAsync(id);
//            if (!deleted) return NotFound();
//            return NoContent();
//        }
//    }
//}