
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.BLL.Enums;
using Pharmacy.BLL.Interfaces;

namespace Pharmacy.Controllers
{
    [Authorize]
    public class MyOrdersController : Controller
    {
        private readonly IOrderService _orderService;

        public MyOrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var orders = await _orderService.GetOrdersByUserIdAsync(userId);

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null || order.UserId != userId)
                return NotFound();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null || order.UserId != userId)
                return NotFound();

            if (order.Status != OrderStatus.Pending &&
                order.Status != OrderStatus.Confirmed)
            {
                TempData["OrderMessage"] =
                    "This order can no longer be cancelled.";

                return RedirectToAction(nameof(Details), new { id });
            }

            var result = await _orderService.UpdateOrderStatusAsync(
                id,
                OrderStatus.Cancelled
            );

            if (result)
            {
                TempData["OrderMessage"] =
                    "Your order has been cancelled successfully.";
            }
            else
            {
                TempData["OrderMessage"] =
                    "Unable to cancel this order. Please try again.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
