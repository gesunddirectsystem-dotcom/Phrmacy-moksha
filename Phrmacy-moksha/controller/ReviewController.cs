//using Microsoft.AspNetCore.Mvc;
//using Pharmacy_management_system.Dto;
//using Pharmacy_management_system.Models;
//using Pharmacy_management_system.Repositories.Review;
//using System.Threading.Tasks;

//namespace Pharmacy_management_system.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ReviewController : ControllerBase
//    {
//        private readonly ReviewsIRepo _repo;

//        public ReviewController(ReviewsIRepo repo)
//        {
//            _repo = repo;
//        }

//        [HttpGet("all-reviews")]
//        public async Task<IActionResult> GetAllReviews()
//        {
//            var reviews = await _repo.GetAllAsync();
//            return Ok(reviews);
//        }

//        [HttpGet("all-products")]
//        public async Task<IActionResult> GetAllProducts()
//        {
//            var products = await _repo.GetAllProductsAsync();
//            return Ok(products);
//        }

//        [HttpGet("top-rated-products")]
//        public async Task<IActionResult> GetTopRatedProducts()
//        {
//            var products = await _repo.GetTopRatedProductsAsync();
//            return Ok(products);
//        }

//        [HttpPost]
//        public async Task<IActionResult> AddReview([FromBody] CreateReviewDto dto)
//        {
//            var added = await _repo.AddAsync(dto);
//            return Ok(added);
//        }

//        [HttpPut("{id}")]
//        public async Task<IActionResult> UpdateReview(int id, [FromBody] UpdateReviewDto dto)
//        {
//            var updated = await _repo.UpdateAsync(id, dto);
//            if (updated == null) return NotFound();
//            return Ok(updated);
//        }

//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeleteReview(int id)
//        {
//            var deleted = await _repo.DeleteAsync(id);
//            if (!deleted) return NotFound();
//            return NoContent();
//        }
//    }
//}
