using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;
using Pharmacy.ViewModels;

namespace Pharmacy.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IBranchService _branchService;
        private readonly IOrderService _orderService;

        public CheckoutController(
            ICartService cartService,
            IBranchService branchService,
            IOrderService orderService)
        {
            _cartService = cartService;
            _branchService = branchService;
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var cart = await _cartService.GetByUserIdAsync(userId);

            if (cart == null || !cart.CartItems.Any())
                return RedirectToAction("Index", "Cart");

            var model = new CheckoutViewModel();

            await PopulateCheckoutModel(model, userId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            if (!ModelState.IsValid)
            {
                await PopulateCheckoutModel(model, userId);
                return View("Index", model);
            }

            if (model.PaymentMethod != "CashOnDelivery")
            {
                ModelState.AddModelError(
                    nameof(model.PaymentMethod),
                    "The selected payment method is not supported.");

                await PopulateCheckoutModel(model, userId);
                return View("Index", model);
            }

            var address = new Address
            {
                UserId = userId,
                City = model.City.Trim(),
                Area = model.Area.Trim(),
                Street = model.StreetAddress.Trim(),
                Building = string.IsNullOrWhiteSpace(model.BuildingNumber)
                    ? "Not specified"
                    : model.BuildingNumber.Trim(),
                ApartmentNumber = model.ApartmentNumber?.Trim(),
                IsDefault = false
            };

            var order = new Order
            {
                UserId = userId,
                BranchId = model.BranchId!.Value,
                Address = address,
                DeliveryCity = model.City.Trim(),
                DeliveryStreet = model.StreetAddress.Trim(),
                DeliveryBuilding = string.IsNullOrWhiteSpace(model.BuildingNumber)
                    ? "Not specified"
                    : model.BuildingNumber.Trim(),
                Notes = model.DeliveryNotes?.Trim()
            };

            try
            {
                var orderId = await _orderService.CreateOrderFromCartAsync(
                    order,
                    userId);

                TempData["OrderSuccess"] = "Your order has been placed successfully.";

                return RedirectToAction(nameof(Success), new { id = orderId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await PopulateCheckoutModel(model, userId);

                return View("Index", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null || order.UserId != userId)
                return NotFound();

            return View(order);
        }

        private async Task PopulateCheckoutModel(
            CheckoutViewModel model,
            string userId)
        {
            var branches = await _branchService.GetAllAsync();

            model.Branches = branches
                .Where(b => b.IsActive && b.DeliveryAvailable)
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = b.Name
                })
                .ToList();

            var cart = await _cartService.GetByUserIdAsync(userId);

            if (cart == null)
                return;

            model.Items = cart.CartItems.Select(item => new CheckoutItemViewModel
            {
                MedicineName = item.Medicine.Name,
                Quantity = item.Quantity,
                UnitPrice = item.Medicine.Price,
                Total = item.Medicine.Price * item.Quantity
            }).ToList();

            model.SubTotal = model.Items.Sum(i => i.Total);

            var selectedBranch = branches.FirstOrDefault(
                b => b.Id == model.BranchId &&
                     b.IsActive &&
                     b.DeliveryAvailable);

            model.DeliveryFee = selectedBranch?.DeliveryFee ?? 0;
            model.Total = model.SubTotal + model.DeliveryFee;
        }
    }
}