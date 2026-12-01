using Pharmacy.BLL.Entities;

namespace Pharmacy.BLL.Interfaces
{
    public interface ICartService
    {
        Task<Cart?> GetByUserIdAsync(string userId);

        Task AddItemAsync(string userId, int medicineId, int quantity);

        Task UpdateItemQuantityAsync(string userId, int medicineId, int quantity);

        Task RemoveItemAsync(string userId, int medicineId);

        Task ClearAsync(string userId);
    }
}