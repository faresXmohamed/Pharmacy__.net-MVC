using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.BLL.Interfaces;
using Pharmacy.ViewModels;
using System.Security.Claims;

namespace Pharmacy.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var cart = await _cartService.GetByUserIdAsync(userId);

            var model = new CartViewModel();

            if (cart != null)
                model.Items = cart.CartItems.ToList();

            model.Subtotal = model.Items.Sum(item =>
                item.Quantity * item.Medicine.Price);

            model.DeliveryFee = model.Items.Count > 0 ? 20 : 0;
            model.Total = model.Subtotal + model.DeliveryFee;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(int medicineId, int quantity = 1)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                await _cartService.AddItemAsync(
                    userId,
                    medicineId,
                    quantity
                );

                return Json(new
                {
                    success = true,
                    message = "Medicine added to cart successfully."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var cart = await _cartService.GetByUserIdAsync(userId);

            var count = cart?.CartItems.Sum(item => item.Quantity) ?? 0;

            return Json(new { count });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int medicineId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            await _cartService.RemoveItemAsync(userId, medicineId);

            var cart = await _cartService.GetByUserIdAsync(userId);

            var count = cart?.CartItems.Sum(item => item.Quantity) ?? 0;

            return Json(new
            {
                success = true,
                count,
                message = "Product removed from cart."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int medicineId, int quantity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                await _cartService.UpdateItemQuantityAsync(
                    userId,
                    medicineId,
                    quantity
                );

                var cart = await _cartService.GetByUserIdAsync(userId);
                var count = cart?.CartItems.Sum(item => item.Quantity) ?? 0;

                return Json(new
                {
                    success = true,
                    count,
                    message = "Cart updated successfully."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}