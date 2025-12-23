using Microsoft.EntityFrameworkCore;
using Pharmacy_system.Appdbcontext;
using Pharmacy_system.DTOs;
using Pharmacy_system.Interfaces;
using Pharmacy_system.Models;

namespace Pharmacy_system.Services
{
    public class OrderService : IOrderService
    {
        private readonly PharmacyDbContext _context;
        private readonly IPdfOrderService _pdfOrderService;

        public OrderService(PharmacyDbContext context, IPdfOrderService pdfOrderService)
        {
            _context = context;
            _pdfOrderService = pdfOrderService;
        }

        public async Task<Order> CreateOrderAsync(CreateOrderDto orderDto)
        {
            var user = await _context.Users.FindAsync(orderDto.UserId);
            if (user == null) throw new ArgumentException("User not found");

            var products = await _context.Products
                .Where(p => orderDto.ProductIds.Contains(p.Id))
                .ToListAsync();

            if (products.Count != orderDto.ProductIds.Count)
                throw new ArgumentException("One or more products not found");

            var order = new Order
            {
                UserId = orderDto.UserId,
                TotalAmount = orderDto.TotalAmount,
                TotalPrice = orderDto.TotalPrice,
                Quantity = orderDto.Quantity,
                
                PaymentMethod = orderDto.PaymentMethod,
                UserAddress = orderDto.UserAddress,
                DateExpected = orderDto.DateExpected,
                Notes = orderDto.Notes,
                OrderDate = DateTime.Now,
                OrderStatus = "Pending",
                PaymentStatus = "Pending",
                Products = products,
                PharmacyId = orderDto.PharmacyId
            };

            order.OrderNumber = $"ORD-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return order;
        }

        public async Task<Order> UpdateOrderStatusAsync(long orderId, string status)
        {
            var order = await _context.Orders
                .Include(o => o.Products)
                .Include(o => o.User)
                .Include(o => o.Pharmacy)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) throw new ArgumentException("Order not found");

            order.OrderStatus = status;
            if (status.ToLower() == "delivered") order.DateActual = DateTime.Now;

            await _context.SaveChangesAsync();

            if (status.ToLower() == "completed" || status.ToLower() == "delivered" || status.ToLower() == "shipped")
            {
                try
                {
                    var pdfPath = await _pdfOrderService.GenerateOrderPdfAsync(order);
                    order.PdfPath = pdfPath;
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"PDF generation failed: {ex.Message}");
                }
            }

            return order;
        }

        public async Task<Order> UpdatePaymentStatusAsync(long orderId, string paymentStatus)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) throw new ArgumentException("Order not found");

            order.PaymentStatus = paymentStatus;
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<bool> DeleteOrderAsync(long orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<OrderDto> GetOrderByIdAsync(long orderId)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Products)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return null;

            return MapOrderToDto(order);
        }

        public async Task<List<OrderDto>> GetOrdersByUserIdAsync(long userId)
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Products)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapOrderToDto).ToList();
        }

        public async Task<List<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Products)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapOrderToDto).ToList();
        }

        public async Task<List<OrderDto>> GetOrdersByStatusAsync(string orderStatus)
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Products)
                .Where(o => o.OrderStatus.ToLower() == orderStatus.ToLower())
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapOrderToDto).ToList();
        }

        public async Task<int> GetCompletedPaidOrdersCountAsync()
        {
            return await _context.Orders
                .Where(o => o.OrderStatus.ToLower() == "completed" && o.PaymentStatus.ToLower() == "paid")
                .CountAsync();
        }

        // Pharmacy-specific
        public async Task<List<OrderDto>> GetOrdersByPharmacyIdAsync(long pharmacyId)
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Products)
                .Where(o => o.PharmacyId == pharmacyId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapOrderToDto).ToList();
        }

        public async Task<List<OrderDto>> GetOrdersByPharmacyAndStatusAsync(long pharmacyId, string status)
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Products)
                .Where(o => o.PharmacyId == pharmacyId && o.OrderStatus.ToLower() == status.ToLower())
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapOrderToDto).ToList();
        }

        public async Task<List<OrderDto>> SearchOrdersByPharmacyAsync(long pharmacyId, string term)
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Products)
                .Where(o => o.PharmacyId == pharmacyId &&
                            (o.OrderNumber.Contains(term) || o.OrderStatus.Contains(term)))
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapOrderToDto).ToList();
        }

        // Mapping helper
        private OrderDto MapOrderToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                PdfPath = order.PdfPath,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                TotalPrice = order.TotalPrice,
                 
                Quantity = order.Quantity,
                OrderStatus = order.OrderStatus,
                PaymentMethod = order.PaymentMethod,
                PaymentStatus = order.PaymentStatus,
                UserAddress = order.UserAddress,
                DateExpected = order.DateExpected,
                DateActual = order.DateActual,
                Notes = order.Notes,
                UserId = order.UserId,
                UserName = order.User?.FullName ?? "Unknown",
                User = new UserDto
                {
                    Id = order.User.Id,
                    FullName = order.User.FullName,
                    Email = order.User.Email,
                    PasswordHash = order.User.PasswordHash,
                    PhoneNumber = order.User.PhoneNumber,
                    PostalCode = order.User.PostalCode
                },
                Products = order.Products.Select(p => new ProductDto
                {
                    Id = p.Id,
                    PZN = p.PZN,
                    ArtBez = p.ArtBez,
                    Hersteller = p.Hersteller,
                    Menge = p.Menge,
                    Mengeneinheit = p.Mengeneinheit,
                    Dar = p.Dar,
                    ApoVK = p.ApoVK,
                    AKZ = p.AKZ,
                    Bestand = p.Bestand,
                    Description = p.Description
                }).ToList(),
                PharmacyId = order.PharmacyId
            };
        }
    }
}
