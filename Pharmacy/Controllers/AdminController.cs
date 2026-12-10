
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Enums;
using Pharmacy.BLL.Interfaces;
using Pharmacy.ViewModels;

namespace Pharmacy.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IMedicineService _medicineService;
        private readonly ICategoryService _categoryService;
        private readonly IBranchService _branchService;
        private readonly IOrderService _orderService;

        public AdminController(
            IMedicineService medicineService,
            ICategoryService categoryService,
            IBranchService branchService,
            IOrderService orderService)
        {
            _medicineService = medicineService;
            _categoryService = categoryService;
            _branchService = branchService;
            _orderService = orderService;
        }

        private static TimeZoneInfo GetEgyptTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(
                    "Egypt Standard Time");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.FindSystemTimeZoneById(
                    "Africa/Cairo");
            }
        }

        private static DateTime ConvertEgyptTimeToUtc(DateTime egyptTime)
        {
            var timeZone = GetEgyptTimeZone();

            return TimeZoneInfo.ConvertTimeToUtc(
                DateTime.SpecifyKind(
                    egyptTime,
                    DateTimeKind.Unspecified),
                timeZone);
        }

        public async Task<IActionResult> Dashboard()
        {
            var medicines = await _medicineService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();
            var branches = await _branchService.GetAllAsync();

            var totalOrders = await _orderService.GetTotalOrdersAsync();
            var totalSales = await _orderService.GetTotalSalesAsync();
            var recentOrders = await _orderService.GetRecentOrdersAsync(5);

            var egyptTimeZone = GetEgyptTimeZone();

            var egyptNow = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                egyptTimeZone);

            var todayStart = egyptNow.Date;
            var tomorrowStart = todayStart.AddDays(1);

            var monthStart = new DateTime(
                egyptNow.Year,
                egyptNow.Month,
                1);

            var nextMonthStart = monthStart.AddMonths(1);

            var yearStart = new DateTime(
                egyptNow.Year,
                1,
                1);

            var nextYearStart = yearStart.AddYears(1);

            var todayStartUtc = ConvertEgyptTimeToUtc(todayStart);
            var tomorrowStartUtc = ConvertEgyptTimeToUtc(tomorrowStart);

            var monthStartUtc = ConvertEgyptTimeToUtc(monthStart);
            var nextMonthStartUtc = ConvertEgyptTimeToUtc(nextMonthStart);

            var yearStartUtc = ConvertEgyptTimeToUtc(yearStart);
            var nextYearStartUtc = ConvertEgyptTimeToUtc(nextYearStart);

            // Sales totals
            var todaySales = await _orderService.GetSalesByPeriodAsync(
                todayStartUtc,
                tomorrowStartUtc);

            var monthSales = await _orderService.GetSalesByPeriodAsync(
                monthStartUtc,
                nextMonthStartUtc);

            var yearSales = await _orderService.GetSalesByPeriodAsync(
                yearStartUtc,
                nextYearStartUtc);

            // Sales by branch
            var dailyBranchSales =
                await _orderService.GetBranchSalesByPeriodAsync(
                    todayStartUtc,
                    tomorrowStartUtc);

            var monthlyBranchSales =
                await _orderService.GetBranchSalesByPeriodAsync(
                    monthStartUtc,
                    nextMonthStartUtc);

            var yearlyBranchSales =
                await _orderService.GetBranchSalesByPeriodAsync(
                    yearStartUtc,
                    nextYearStartUtc);

            // Include branches with zero sales
            var dailyBranchSalesComplete = branches
                .Select(branch => new
                {
                    BranchId = branch.Id,
                    BranchName = branch.Name,
                    TotalSales = dailyBranchSales
                        .FirstOrDefault(s => s.BranchId == branch.Id)
                        ?.TotalSales ?? 0m
                })
                .OrderByDescending(branch => branch.TotalSales)
                .ToList();

            var monthlyBranchSalesComplete = branches
                .Select(branch => new
                {
                    BranchId = branch.Id,
                    BranchName = branch.Name,
                    TotalSales = monthlyBranchSales
                        .FirstOrDefault(s => s.BranchId == branch.Id)
                        ?.TotalSales ?? 0m
                })
                .OrderByDescending(branch => branch.TotalSales)
                .ToList();

            var yearlyBranchSalesComplete = branches
                .Select(branch => new
                {
                    BranchId = branch.Id,
                    BranchName = branch.Name,
                    TotalSales = yearlyBranchSales
                        .FirstOrDefault(s => s.BranchId == branch.Id)
                        ?.TotalSales ?? 0m
                })
                .OrderByDescending(branch => branch.TotalSales)
                .ToList();

            // Low stock medicines
            var lowStockMedicines = medicines
                .Where(medicine => medicine.IsActive)
                .Select(medicine => new LowStockMedicineViewModel
                {
                    Id = medicine.Id,
                    Name = medicine.Name,
                    AvailableQuantity = medicine.BranchInventories
                        .SelectMany(inventory => inventory.Batches)
                        .Sum(batch => Math.Max(
                            0,
                            batch.Quantity - batch.ReservedQuantity))
                })
                .Where(medicine => medicine.AvailableQuantity <= 10)
                .OrderBy(medicine => medicine.AvailableQuantity)
                .Take(5)
                .ToList();

            foreach (var medicine in lowStockMedicines)
            {
                medicine.IsOutOfStock =
                    medicine.AvailableQuantity == 0;
            }

            ViewBag.TotalMedicines = medicines.Count();
            ViewBag.TotalCategories = categories.Count();
            ViewBag.ActiveBranches = branches.Count(b => b.IsActive);

            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalSales = totalSales;

            ViewBag.TodaySales = todaySales;
            ViewBag.MonthSales = monthSales;
            ViewBag.YearSales = yearSales;

            ViewBag.DailyBranchSales = dailyBranchSalesComplete;
            ViewBag.MonthlyBranchSales = monthlyBranchSalesComplete;
            ViewBag.YearlyBranchSales = yearlyBranchSalesComplete;

            ViewBag.RecentOrders = recentOrders;
            ViewBag.LowStockMedicines = lowStockMedicines;

            return View();
        }

        public async Task<IActionResult> Branches()
        {
            var branches = await _branchService.GetAllAsync();

            var model = branches
                .Select(branch => new BranchViewModel
                {
                    Id = branch.Id,
                    Name = branch.Name,
                    Address = branch.Address,
                    Phone = branch.Phone,
                    Latitude = branch.Latitude,
                    Longitude = branch.Longitude,
                    DeliveryAvailable = branch.DeliveryAvailable,
                    DeliveryRadiusKm = branch.DeliveryRadiusKm,
                    DeliveryFee = branch.DeliveryFee,
                    IsActive = branch.IsActive
                })
                .ToList();

            ViewBag.TotalBranches = model.Count;
            ViewBag.ActiveBranches = model.Count(b => b.IsActive);
            ViewBag.InactiveBranches = model.Count(b => !b.IsActive);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBranch(BranchViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors
                            .Select(e => e.ErrorMessage)
                            .ToArray());

                return BadRequest(new
                {
                    success = false,
                    errors
                });
            }

            var branch = new Branch
            {
                Name = model.Name.Trim(),
                Address = model.Address.Trim(),
                Phone = model.Phone.Trim(),
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                DeliveryAvailable = model.DeliveryAvailable,
                DeliveryRadiusKm = model.DeliveryRadiusKm,
                DeliveryFee = model.DeliveryFee,
                IsActive = model.IsActive
            };

            await _branchService.AddAsync(branch);

            return Ok(new
            {
                success = true,
                message = "Branch created successfully."
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetBranch(int id)
        {
            var branch = await _branchService.GetByIdAsync(id);

            if (branch == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Branch not found."
                });
            }

            var model = new BranchViewModel
            {
                Id = branch.Id,
                Name = branch.Name,
                Address = branch.Address,
                Phone = branch.Phone,
                Latitude = branch.Latitude,
                Longitude = branch.Longitude,
                DeliveryAvailable = branch.DeliveryAvailable,
                DeliveryRadiusKm = branch.DeliveryRadiusKm,
                DeliveryFee = branch.DeliveryFee,
                IsActive = branch.IsActive
            };

            return Ok(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBranch(BranchViewModel model)
        {
            if (model.Id <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid branch ID."
                });
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors
                            .Select(e => e.ErrorMessage)
                            .ToArray());

                return BadRequest(new
                {
                    success = false,
                    errors
                });
            }

            var branch = await _branchService.GetByIdAsync(model.Id);

            if (branch == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Branch not found."
                });
            }

            branch.Name = model.Name.Trim();
            branch.Address = model.Address.Trim();
            branch.Phone = model.Phone.Trim();
            branch.Latitude = model.Latitude;
            branch.Longitude = model.Longitude;
            branch.DeliveryAvailable = model.DeliveryAvailable;
            branch.DeliveryRadiusKm = model.DeliveryRadiusKm;
            branch.DeliveryFee = model.DeliveryFee;
            branch.IsActive = model.IsActive;

            await _branchService.UpdateAsync(branch);

            return Ok(new
            {
                success = true,
                message = "Branch updated successfully."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateBranch(int id)
        {
            var branch = await _branchService.GetByIdAsync(id);

            if (branch == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Branch not found."
                });
            }

            if (!branch.IsActive)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Branch is already inactive."
                });
            }

            await _branchService.DeleteAsync(id);

            return Ok(new
            {
                success = true,
                message = "Branch deactivated successfully."
            });
        }

        public async Task<IActionResult> Medicines()
        {
            var medicines = await _medicineService.GetAllAsync();

            var model = medicines.Select(medicine => new MedicineViewModel
            {
                Id = medicine.Id,
                Name = medicine.Name,
                Description = medicine.Description,
                Price = medicine.Price,
                ImageUrl = medicine.ImageUrl,
                IsActive = medicine.IsActive,
                Barcode = medicine.Barcode,
                DosageForm = medicine.DosageForm,
                RequiresPrescription = medicine.RequiresPrescription,

                CategoryId = medicine.CategoryId,
                CategoryName = medicine.Category?.Name,

                BranchInventories = medicine.BranchInventories
                    .Select(inventory => new BranchInventoryViewModel
                    {
                        Id = inventory.Id,
                        BranchId = inventory.BranchId,
                        BranchName = inventory.Branch?.Name,

                        Batches = inventory.Batches
                            .Select(batch => new MedicineBatchViewModel
                            {
                                Id = batch.Id,
                                BatchNumber = batch.BatchNumber,
                                ExpiryDate = batch.ExpiryDate,
                                Quantity = batch.Quantity,
                                ReservedQuantity = batch.ReservedQuantity
                            })
                            .ToList()
                    })
                    .ToList()
            }).ToList();

            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Branches = await _branchService.GetAllAsync();

            return View(model);
        }

        public async Task<IActionResult> Orders()
        {
            var orders = await _orderService.GetAllOrdersAsync();

            ViewBag.TotalOrders = orders.Count;

            ViewBag.PendingOrders = orders.Count(o =>
                o.Status == OrderStatus.Pending);

            ViewBag.ProcessingOrders = orders.Count(o =>
                o.Status == OrderStatus.Confirmed ||
                o.Status == OrderStatus.Preparing ||
                o.Status == OrderStatus.OutForDelivery);

            ViewBag.DeliveredOrders = orders.Count(o =>
                o.Status == OrderStatus.Delivered);

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Order not found."
                });
            }

            return Ok(new
            {
                success = true,
                order = new
                {
                    order.Id,
                    CustomerName = order.User?.FullName ?? "Unknown Customer",
                    order.CreatedAt,
                    BranchName = order.Branch?.Name ?? "N/A",

                    order.DeliveryCity,
                    order.DeliveryStreet,
                    order.DeliveryBuilding,

                    order.SubTotal,
                    order.DeliveryFee,
                    order.TotalAmount,
                    order.Notes,

                    Status = order.Status.ToString(),
                    PaymentMethod = order.PaymentMethod.ToString(),
                    PaymentStatus = order.PaymentStatus.ToString(),

                    Items = order.OrderItems.Select(item => new
                    {
                        item.MedicineName,
                        item.Quantity,
                        item.UnitPrice,
                        Total = item.Quantity * item.UnitPrice
                    }).ToList()
                }
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(
            int id,
            OrderStatus status)
        {
            if (!Enum.IsDefined(typeof(OrderStatus), status))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid order status."
                });
            }

            var updated = await _orderService.UpdateOrderStatusAsync(
                id,
                status);

            if (!updated)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Order not found."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Order status updated successfully.",
                status = status.ToString()
            });
        }
    }
}
