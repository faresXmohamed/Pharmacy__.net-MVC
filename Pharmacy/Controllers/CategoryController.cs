
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;
using Pharmacy.ViewModels;

namespace Pharmacy.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Categories";
            ViewData["Subtitle"] = "Manage medicine categories";
            ViewData["ActivePage"] = "Categories";

            var categories = await _categoryService.GetAllAsync();

            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Title"] = "Create Category";
            ViewData["Subtitle"] = "Add a new medicine category";
            ViewData["ActivePage"] = "Categories";

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Create Category";
                ViewData["Subtitle"] = "Add a new medicine category";
                ViewData["ActivePage"] = "Categories";

                return View(model);
            }

            var category = new Category
            {
                Name = model.Name,
                Description = model.Description
            };

            await _categoryService.AddAsync(category);

            TempData["SuccessMessage"] = "Category created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            ViewData["Title"] = "Edit Category";
            ViewData["Subtitle"] = "Update category information";
            ViewData["ActivePage"] = "Categories";

            var model = new CategoryViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Edit Category";
                ViewData["Subtitle"] = "Update category information";
                ViewData["ActivePage"] = "Categories";

                return View(model);
            }

            var category = await _categoryService.GetByIdAsync(model.Id);

            if (category == null)
            {
                return NotFound();
            }

            category.Name = model.Name;
            category.Description = model.Description;

            await _categoryService.UpdateAsync(category);

            TempData["SuccessMessage"] = "Category updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            try
            {
                await _categoryService.DeleteAsync(id);

                TempData["SuccessMessage"] =
                    "Category deleted successfully.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] =
                    "Cannot delete this category because it is associated with medicines.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
