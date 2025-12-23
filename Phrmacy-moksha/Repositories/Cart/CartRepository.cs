using Microsoft.EntityFrameworkCore;
using Pharmacy_management_system.Dtos;
using Pharmacy_management_system.Models;
using Pharmacy_management_system.Repositories.Interfaces;
using Pharmacy_system.Appdbcontext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Pharmacy_management_system.Repositories.Implementations
{
    public class CartRepository : ICartRepository
    {
        private readonly PharmacyDbContext _context;

        public CartRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<CartReadDto> GetByIdAsync(long id)
        {
            var cart = await _context.Carts
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cart == null)
            {
                return null;
            }

            return new CartReadDto
            {
                Id = cart.Id,
                ProductId = cart.productId,
                Quantity = cart.quantity,
                UserId = cart.userId,
                UserFullName = cart.User?.FullName
            };
        }

        public async Task<IEnumerable<CartReadDto>> GetAllAsync()
        {
            return await _context.Carts
                .Include(c => c.User)
                .Select(cart => new CartReadDto
                {
                    Id = cart.Id,
                    ProductId = cart.productId,
                    Quantity = cart.quantity,
                    UserId = cart.userId,
                    UserFullName = cart.User != null ? cart.User.FullName : null
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<CartReadDto>> GetByUserIdAsync(long userId)
        {
            return await _context.Carts
                .Include(c => c.User)
                .Where(c => c.userId == userId)
                .Select(cart => new CartReadDto
                {
                    Id = cart.Id,
                    ProductId = cart.productId,
                    Quantity = cart.quantity,
                    UserId = cart.userId,
                    UserFullName = cart.User != null ? cart.User.FullName : null
                })
                .ToListAsync();
        }

        public async Task<CartReadDto> AddAsync(CartCreateDto cartDto)
        {
            var Ext = _context.Products.FirstOrDefault(x => x.Id == cartDto.ProductId);
            if (Ext != null) {
                var cart = new Cart
                {
                    productId = cartDto.ProductId,
                    quantity = cartDto.Quantity,
                    userId = cartDto.UserId
                };

                await _context.Carts.AddAsync(cart);
                await _context.SaveChangesAsync();

                var user = await _context.Users.FindAsync(cart.userId);
                return new CartReadDto
                {
                    Id = cart.Id,
                    ProductId = cart.productId,
                    Quantity = cart.quantity,
                    UserId = cart.userId,
                    UserFullName = user?.FullName
                };
              
            }
            else
            {
                return null;
            }
        }

        public async Task UpdateAsync(CartUpdateDto cartDto)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.Id == cartDto.Id);
            if (cart == null)
            {
                throw new KeyNotFoundException($"Cart with ID {cartDto.Id} not found.");
            }

            cart.productId = cartDto.ProductId;
            cart.quantity = cartDto.Quantity;
            cart.userId = cartDto.UserId;

            _context.Carts.Update(cart);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.Id == id);
            if (cart != null)
            {
                _context.Carts.Remove(cart);
                await _context.SaveChangesAsync();
            }
        }
    }
}