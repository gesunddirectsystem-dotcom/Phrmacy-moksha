using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_system.Appdbcontext;
using Pharmacy_system.DTOs;
using Pharmacy_system.Interfaces;
using Pharmacy_system.Services;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly PharmacyDbContext _context;
    private readonly IPdfOrderService _pdfOrderService;
    private readonly IWebHostEnvironment _environment;

    public OrdersController(IOrderService orderService, IPdfOrderService pdfOrderService, IWebHostEnvironment environment , PharmacyDbContext context)
    {
        _orderService = orderService;
        _pdfOrderService = pdfOrderService;
        _environment = environment;
        _context = context;
    }


    [HttpGet("dashboard/overview")]
    public async Task<IActionResult> GetDashboardOverview()
    {
        try
        {
            var orders = await _orderService.GetAllOrdersAsync();

            // إجمالي عدد الأوردرات
            int totalOrdersCount = orders.Count;

            // إجمالي المبيعات
            decimal totalSales = orders.Sum(o => o.TotalAmount);

            // إجمالي الربح = TotalAmount - TotalPrice لكل أوردر
            decimal totalProfit = orders.Sum(o => o.TotalAmount - o.TotalPrice);

            // بيانات شهرية
            var monthlyData = orders
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new
                {
                    year = g.Key.Year,
                    month = g.Key.Month,
                    totalSales = g.Sum(o => o.TotalAmount),
                    totalProfit = g.Sum(o => o.TotalAmount - o.TotalPrice)
                })
                .OrderBy(d => d.year)
                .ThenBy(d => d.month)
                .ToList();

            return Ok(new
            {
                totalOrders = totalOrdersCount,
                totalSales,
                totalProfit,
                monthly = monthlyData
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto orderDto)
    {
        try
        {
            var order = await _orderService.CreateOrderAsync(orderDto);
            return Ok(order);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message, stack = ex.StackTrace });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(long id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null)
            return NotFound();

        return Ok(order);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetOrdersByUser(long userId)
    {
        var orders = await _orderService.GetOrdersByUserIdAsync(userId);
        return Ok(orders);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return Ok(orders);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(int id, [FromBody] string statusDto)
    {
        try
        {
            var updatedOrder = await _orderService.UpdateOrderStatusAsync(id, statusDto);

            if (updatedOrder == null)
                return NotFound(new { message = "Order not found" });

            // توليد PDF
            var fileName = await _pdfOrderService.GenerateOrderPdfAsync(updatedOrder);

            // حفظ الباث داخل الاوردر
            updatedOrder.PdfPath = $"pdfs/{fileName}";

            // حفظ التعديلات
            await _context.SaveChangesAsync();

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var fileUrl = $"{baseUrl}/{updatedOrder.PdfPath}";

            return Ok(new
            {
                message = "Order updated successfully",
                status = updatedOrder.OrderStatus,
                order = updatedOrder,     // رجّع الاوردر كامل
                invoiceUrl = fileUrl
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }








    [HttpPut("{id}/payment-status")]
    public async Task<IActionResult> UpdatePaymentStatus(long id, [FromBody] string paymentStatus)
    {
        try
        {
            var order = await _orderService.UpdatePaymentStatusAsync(id, paymentStatus);
            return Ok(order);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(long id)
    {
        var result = await _orderService.DeleteOrderAsync(id);
        if (!result)
            return NotFound();

        return Ok(new { message = "Order deleted successfully" });
    }

    [HttpGet("status/{orderStatus}")]
    public async Task<ActionResult<List<OrderDto>>> GetOrdersByStatus(string orderStatus)
    {
        try
        {
            var orders = await _orderService.GetOrdersByStatusAsync(orderStatus);
            return Ok(orders);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("completed-paid/count")]
    public async Task<ActionResult<int>> GetCompletedPaidOrdersCount()
    {
        try
        {
            var count = await _orderService.GetCompletedPaidOrdersCountAsync();
            return Ok(new { count = count });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    [HttpDelete("pdf/{orderId}")]
    public async Task<IActionResult> DeletePdf(long orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null || string.IsNullOrEmpty(order.PdfPath))
            return NotFound(new { message = "PDF not found" });

        var filePath = Path.Combine(_environment.WebRootPath, order.PdfPath);

        if (System.IO.File.Exists(filePath))
            System.IO.File.Delete(filePath);

        order.PdfPath = string.Empty;
        await _context.SaveChangesAsync();

        return Ok(new { message = "PDF deleted successfully" });
    }
    
    [HttpGet("pdfs")]
    public async Task<IActionResult> GetAllPdfs()
    {
        var ordersWithPdfs = await _context.Orders
            .Where(o => !string.IsNullOrEmpty(o.PdfPath))
            .Select(o => new
            {
                o.Id, 
                o.OrderNumber,
                o.PdfPath,
                o.OrderStatus
            })
            .ToListAsync();

        return Ok(ordersWithPdfs);
    }



}