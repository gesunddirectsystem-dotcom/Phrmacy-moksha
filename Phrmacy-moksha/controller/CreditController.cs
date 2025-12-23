//using Microsoft.AspNetCore.Mvc;
//using Pharmacy_management_system.Dto;
//using Pharmacy_management_system.Repositories.Credit;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace Pharmacy_management_system.controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class CreditController : ControllerBase
//    {
//        private readonly CreditIRepo _repo;

//        public CreditController(CreditIRepo repo)
//        {
//            _repo = repo;
//        }

//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<CreditDto>>> GetAll()
//        {
//            var credits = await _repo.GetAllAsync();
//            return Ok(credits);
//        }
//        [HttpGet("user/{userId}")]
//        public async Task<IActionResult> GetCreditsByUserId(long userId)
//        {
//            var credits = await _repo.GetByUserIdAsync(userId);
//            return Ok(credits);
//        }

//        [HttpGet("{id:long}")]
//        public async Task<ActionResult<CreditDto>> GetById(long id)
//        {
//            var credit = await _repo.GetByIdAsync(id);
//            if (credit == null) return NotFound();
//            return Ok(credit);
//        }

//        [HttpPost]
//        public async Task<ActionResult<CreditDto>> Create([FromBody] CreditDto dto)
//        {
//            if (!ModelState.IsValid) return BadRequest(ModelState);
//            var created = await _repo.CreateAsync(dto);
//            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
//        }

//        [HttpPut("{id:long}")]
//        public async Task<IActionResult> Update(long id, [FromBody] CreditDto dto)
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
