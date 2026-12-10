using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;

namespace Pharmacy.BLL.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IMedicineRepository _medicineRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CartService(
            ICartRepository cartRepository,
            IMedicineRepository medicineRepository,
            IUnitOfWork unitOfWork)
        {
            _cartRepository = cartRepository;
            _medicineRepository = medicineRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Cart?> GetByUserIdAsync(string userId)
        {
            return await _cartRepository.GetByUserIdAsync(userId);
        }

        public async Task AddItemAsync(
            string userId,
            int medicineId,
            int quantity)
        {
            if (quantity < 1 || quantity > 99)
                throw new ArgumentException("Invalid quantity.");

            var medicine = await _medicineRepository.GetByIdAsync(medicineId);

            if (medicine == null || !medicine.IsActive)
                throw new InvalidOperationException("Medicine is unavailable.");

            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId
                };

                await _cartRepository.AddCartAsync(cart);

                await _unitOfWork.SaveChangesAsync();
            }

            var existingItem = await _cartRepository.GetItemAsync(
                cart.Id,
                medicineId
            );

            if (existingItem != null)
            {
                if (existingItem.Quantity + quantity > 99)
                    throw new InvalidOperationException(
                        "Maximum quantity is 99."
                    );

                existingItem.Quantity += quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    MedicineId = medicineId,
                    Quantity = quantity
                };

                await _cartRepository.AddItemAsync(cartItem);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateItemQuantityAsync(
            string userId,
            int medicineId,
            int quantity)
        {
            if (quantity < 1 || quantity > 99)
                throw new ArgumentException("Invalid quantity.");

            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null)
                throw new InvalidOperationException("Cart not found.");

            var item = cart.CartItems.FirstOrDefault(
                ci => ci.MedicineId == medicineId
            );

            if (item == null)
                throw new InvalidOperationException("Item not found.");

            item.Quantity = quantity;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoveItemAsync(
            string userId,
            int medicineId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null)
                return;

            var item = cart.CartItems.FirstOrDefault(
                ci => ci.MedicineId == medicineId
            );

            if (item == null)
                return;

            await _cartRepository.RemoveItemAsync(item);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ClearAsync(string userId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null)
                return;

            foreach (var item in cart.CartItems.ToList())
            {
                await _cartRepository.RemoveItemAsync(item);
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
}