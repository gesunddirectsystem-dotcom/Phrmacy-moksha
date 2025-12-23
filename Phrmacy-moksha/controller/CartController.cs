//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Pharmacy_management_system.Dtos;
//using Pharmacy_management_system.Repositories.Interfaces;

//namespace Pharmacy_management_system.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class CartController : ControllerBase
//    {
//        private readonly ICartRepository _cartRepository;

//        public CartController(ICartRepository cartRepository)
//        {
//            _cartRepository = cartRepository;
//        }

//        // GET: api/Cart
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<CartReadDto>>> GetAll()
//        {
//            var carts = await _cartRepository.GetAllAsync();
//            return Ok(carts);
//        }

//        // GET: api/Cart/{id}
//        [HttpGet("{id}")]
//        public async Task<ActionResult<CartReadDto>> GetById(long id)
//        {
//            var cart = await _cartRepository.GetByIdAsync(id);
//            if (cart == null)
//            {
//                return NotFound();
//            }
//            return Ok(cart);
//        }

//        // GET: api/Cart/user/{userId}
//        [HttpGet("user/{userId}")]
//        public async Task<ActionResult<IEnumerable<CartReadDto>>> GetByUserId(long userId)
//        {
//            var carts = await _cartRepository.GetByUserIdAsync(userId);
//            return Ok(carts);
//        }

//        // POST: api/Cart
//        [HttpPost]
//        public async Task<ActionResult<CartReadDto>> Create([FromBody] CartCreateDto cartDto)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }

//            var createdCart = await _cartRepository.AddAsync(cartDto);
//            return Ok();
//        }

//        // PUT: api/Cart/{id}
//        [HttpPut("{id}")]   
//        public async Task<IActionResult> Update(long id, [FromBody] CartUpdateDto cartDto)
//        {
//            if (id != cartDto.Id)
//            {
//                return BadRequest("Cart ID mismatch.");
//            }

//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }

//            try
//            {
//                await _cartRepository.UpdateAsync(cartDto);
//                return NoContent();
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//        }

//        // DELETE: api/Cart/{id}
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(long id)
//        {
//            var cart = await _cartRepository.GetByIdAsync(id);
//            if (cart == null)
//            {
//                return NotFound();
//            }

//            await _cartRepository.DeleteAsync(id);
//            return NoContent();
//        }
//    }
//}