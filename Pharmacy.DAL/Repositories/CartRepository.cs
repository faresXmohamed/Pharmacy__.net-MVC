using Microsoft.EntityFrameworkCore;
using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;
using Pharmacy.DAL.Context;

namespace Pharmacy.DAL.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly PharmacyDbContext _context;

        public CartRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetByUserIdAsync(string userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Medicine)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<CartItem?> GetItemAsync(int cartId, int medicineId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(ci =>
                    ci.CartId == cartId &&
                    ci.MedicineId == medicineId);
        }

        public async Task AddCartAsync(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
        }

        public async Task AddItemAsync(CartItem item)
        {
            await _context.CartItems.AddAsync(item);
        }

        public Task RemoveItemAsync(CartItem item)
        {
            _context.CartItems.Remove(item);
            return Task.CompletedTask;
        }
    }
}