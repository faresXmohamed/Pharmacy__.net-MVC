using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.ViewModels;
using Pharmacy.BLL.Interfaces;

namespace Pharmacy.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMedicineService _medicineService;
        private readonly ICategoryService _categoryService;

        public HomeController(
            ILogger<HomeController> logger,
            IMedicineService medicineService,
            ICategoryService categoryService)
        {
            _logger = logger;
            _medicineService = medicineService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var medicines = await _medicineService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            var model = new HomeViewModel
            {
                Medicines = medicines,
                Categories = categories
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}