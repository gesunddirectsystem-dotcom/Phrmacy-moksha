using Microsoft.AspNetCore.Mvc;
using Pharmacy_system.Interfaces;

namespace Phrmacy_moksha.controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public DashboardController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("pharmacy-summary")]
        public async Task<IActionResult> GetDashboardOverview([FromQuery] long pharmacyId)
        {
            if (pharmacyId <= 0) return BadRequest("Pharmacy ID is required.");

            var orders = await _orderService.GetOrdersByPharmacyIdAsync(pharmacyId);

            int totalOrders = orders.Count;
            decimal totalSales = orders.Sum(o => o.TotalAmount);
            decimal totalProfit = orders.Sum(o => o.TotalAmount - o.TotalPrice);

            var monthly = orders
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new
                {
                    year = g.Key.Year,
                    month = g.Key.Month,
                    totalSales = g.Sum(o => o.TotalAmount),
                    totalProfit = g.Sum(o => o.TotalAmount - o.TotalPrice)
                })
                .OrderBy(d => d.year).ThenBy(d => d.month)
                .ToList();

            return Ok(new
            {
                totalOrders,
                totalSales,
                totalProfit,
                monthly
            });
        }

        [HttpGet("status/{orderStatus}")]
        public async Task<IActionResult> GetOrdersByStatus([FromQuery] long pharmacyId, string orderStatus)
        {
            if (pharmacyId <= 0) return BadRequest("Pharmacy ID is required.");

            var orders = await _orderService.GetOrdersByPharmacyAndStatusAsync(pharmacyId, orderStatus);
            return Ok(orders);
        }

        [HttpGet("search/{term}")]
        public async Task<IActionResult> SearchOrders([FromQuery] long pharmacyId, string term)
        {
            if (pharmacyId <= 0) return BadRequest("Pharmacy ID is required.");

            var orders = await _orderService.SearchOrdersByPharmacyAsync(pharmacyId, term);
            return Ok(orders);
        }

        [HttpGet("pdfs")]
        public async Task<IActionResult> GetPdfsByPharmacy([FromQuery] long pharmacyId)
        {
            if (pharmacyId <= 0) return BadRequest("Pharmacy ID is required.");

            var ordersWithPdfs = await _orderService.GetOrdersByPharmacyIdAsync(pharmacyId);

            var pdfs = ordersWithPdfs
                .Where(o => !string.IsNullOrEmpty(o.PdfPath))
                .Select(o => new
                {
                    o.Id,
                    o.OrderNumber,
                    o.PdfPath,
                    o.OrderStatus
                })
                .ToList();

            return Ok(pdfs);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders([FromQuery] long pharmacyId)
        {
            if (pharmacyId <= 0) return BadRequest("Pharmacy ID is required.");

            var orders = await _orderService.GetOrdersByPharmacyIdAsync(pharmacyId);
            return Ok(orders);
        }
    }
}
