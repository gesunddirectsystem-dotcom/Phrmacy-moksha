using Microsoft.EntityFrameworkCore;
using Pharmacy_management_system.Dtos;
using Pharmacy_management_system.Models;
using Pharmacy_management_system.Repositories.Interfaces;
using Pharmacy_system.Appdbcontext;
using Pharmacy_system.Repositories.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using YourNamespace.Models;

namespace Pharmacy_management_system.Repositories.Implementations
{
    public class UserRepositoryyy : IUserRepositoryyy
    {
        private readonly PharmacyDbContext _context;

        public UserRepositoryyy(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<UserReadDto> GetByIdAsync(long id)
        {
            var user = await _context.Users
                .Include(u => u.Orders)
                .Include(u => u.Carts)
                .Include(u => u.Favorites)
                .Include(u => u.Credits)
                .Include(u => u.Payments)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return null;
            }

            return new UserReadDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                PostalCode = user.PostalCode,
                EmailConfirmed = user.EmailConfirmed,
                OrderCount = user.Orders.Count,
                CartCount = user.Carts.Count,
                FavoriteCount = user.Favorites.Count,
                CreditCount = user.Credits.Count,
                PaymentCount = user.Payments.Count
            };
        }

        public async Task<IEnumerable<UserReadDto>> GetAllAsync()
        {
            return await _context.Users
                .Include(u => u.Orders)
                .Include(u => u.Carts)
                .Include(u => u.Favorites)
                .Include(u => u.Credits)
                .Include(u => u.Payments)
                .Select(user => new UserReadDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    PostalCode = user.PostalCode,
                    EmailConfirmed = user.EmailConfirmed,
                    OrderCount = user.Orders.Count,
                    CartCount = user.Carts.Count,
                    FavoriteCount = user.Favorites.Count,
                    CreditCount = user.Credits.Count,
                    PaymentCount = user.Payments.Count
                })
                .ToListAsync();
        }

        public async Task<UserReadDto> GetByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.Orders)
                .Include(u => u.Carts)
                .Include(u => u.Favorites)
                .Include(u => u.Credits)
                .Include(u => u.Payments)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                return null;
            }

            return new UserReadDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                PostalCode = user.PostalCode,
                EmailConfirmed = user.EmailConfirmed,
                OrderCount = user.Orders.Count,
                CartCount = user.Carts.Count,
                FavoriteCount = user.Favorites.Count,
                CreditCount = user.Credits.Count,
                PaymentCount = user.Payments.Count
            };
        }

        public async Task<UserReadWithRelationsDto> GetByIdWithRelationsAsync(long id)
        {
            var user = await _context.Users
                .Include(u => u.Orders)
                .Include(u => u.Carts)
                .Include(u => u.Favorites)
                .Include(u => u.Credits)
                .Include(u => u.Payments)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return null;
            }

            return new UserReadWithRelationsDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Password = user.PasswordHash,
                PhoneNumber = user.PhoneNumber,
                PostalCode = user.PostalCode,

                EmailConfirmed = user.EmailConfirmed,
                Orders = user.Orders.Select(o => new OrderReadDto
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.OrderStatus,
                    PaymentMethod = o.PaymentMethod,
                    PaymentStatus = o.PaymentStatus,
                    DeliveryAddress = o.UserAddress,
                    DeliveryDateExpected = o.DateExpected,
                    DeliveryDateActual = o.DateActual,
                    Notes = o.Notes
                    // Note: Products list omitted; add if Product model is provided
                }).ToList(),
                Carts = user.Carts.Select(c => new CartReadDto
                {
                    Id = c.Id,
                    ProductId = c.productId,
                    Quantity = c.quantity,
                    UserId = c.userId,
                    UserFullName = user.FullName
                }).ToList(),
                Favorites = user.Favorites.Select(f => new FavoriteReadDto
                {
                    Id = f.Id,
                    ProductId = f.ProductId,
                    UserId = f.userId,
                    UserFullName = user.FullName
                }).ToList(),
                Credits = user.Credits.Select(c => new CreditReadDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    CardHolderName = c.CardHolderName,
                    CardNumber = c.CardNumber, // Mask card number
                    CardType = c.CardType,
                    ExpiryYear = c.ExpiryYear,
                    ExpiryMonth = c.ExpiryMonth
                }).ToList(),
                Payments = user.Payments.Select(p => new PaymentReadDto
                {
                    Id = p.Id,
                    UserId = p.UserId,
                    CreditId = p.CreditId,
                    Amount = p.Amount,
                    Currency = p.Currency,
                    PaymentStatus = p.PaymentStatus,
                    PaymentMethod = p.PaymentMethod,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt
                }).ToList()
            };
        }

        public async Task<UserReadDto> AddAsync(UserCreateDto userDto)
        {
            var user = new User
            {
                FullName = userDto.FullName,
                PasswordHash = userDto.PasswordHash, // Note: Hash password in a real app
                Email = userDto.Email,
                PhoneNumber = userDto.PhoneNumber,
                PostalCode = userDto.PostalCode,
                EmailConfirmed = false,
                EmailActivationCode = Guid.NewGuid().ToString()
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return new UserReadDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                PostalCode = user.PostalCode,
                EmailConfirmed = user.EmailConfirmed,
                OrderCount = 0,
                CartCount = 0,
                FavoriteCount = 0,
                CreditCount = 0,
                PaymentCount = 0
            };
        }
        public async Task UpdateAsync(UserUpdateDto userDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userDto.Id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {userDto.Id} not found.");
            }

            // تحديث الحقول الأساسية فقط
            user.FullName = userDto.FullName;
            user.Email = userDto.Email;
            user.PhoneNumber = userDto.PhoneNumber;
            user.PostalCode = userDto.PostalCode;

            // لا تقم بتحديث الحقول التالية:
            // user.PasswordHash - تبقى كما هي إلا إذا تم إرسال قيمة جديدة
            // user.EmailConfirmed - تبقى كما هي
            // user.EmailActivationCode - تبقى كما هي

            // لا حاجة لـ Update لأن الكائن متتبع بالفعل
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(long id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
    }
}