using Pharmacy.BLL.Entities;

namespace Pharmacy.BLL.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart?> GetByUserIdAsync(string userId);

        Task<CartItem?> GetItemAsync(int cartId, int medicineId);

        Task AddCartAsync(Cart cart);

        Task AddItemAsync(CartItem item);

        Task RemoveItemAsync(CartItem item);
    }
}