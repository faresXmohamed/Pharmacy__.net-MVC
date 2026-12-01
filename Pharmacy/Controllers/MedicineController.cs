
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;
using Pharmacy.ViewModels;

namespace Pharmacy.Controllers
{
    public class MedicineController : Controller
    {
        private readonly IMedicineService _medicineService;
        private readonly ICategoryService _categoryService;
        private readonly IBranchService _branchService;
        private readonly IWebHostEnvironment _environment;

        private const int MaxImageSize = 5 * 1024 * 1024;

        private static readonly string[] AllowedImageExtensions =
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        public MedicineController(
            IMedicineService medicineService,
            ICategoryService categoryService,
            IBranchService branchService,
            IWebHostEnvironment environment)
        {
            _medicineService = medicineService;
            _categoryService = categoryService;
            _branchService = branchService;
            _environment = environment;
        }

        public async Task<IActionResult> Index(int? category, string? search)
        {
            var medicines = await _medicineService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();
            var branches = await _branchService.GetAllAsync();

            if (category.HasValue)
            {
                medicines = medicines
                    .Where(m => m.CategoryId == category.Value)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                medicines = medicines
                    .Where(m =>
                        m.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        (m.Description != null &&
                         m.Description.Contains(search, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            ViewBag.Categories = categories;
            ViewBag.Branches = branches;

            return View(medicines);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadFormDataAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MedicineViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync();
                return View(model);
            }

            var medicine = new Medicine
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                ImageUrl = model.ImageUrl,
                IsActive = model.IsActive,
                Barcode = model.Barcode,
                DosageForm = model.DosageForm,
                RequiresPrescription = model.RequiresPrescription,
                CategoryId = model.CategoryId
            };

            await _medicineService.AddAsync(medicine);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFromAdmin(
            MedicineViewModel model)
        {
            var branches = await _branchService.GetAllAsync();

            ValidateInventoryInput(model, branches.Select(b => b.Id).ToHashSet());

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Please check the medicine details, branches and batches.";

                return RedirectToAction("Medicines", "Admin");
            }

            var medicine = new Medicine
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                IsActive = model.IsActive,
                Barcode = model.Barcode,
                DosageForm = model.DosageForm,
                RequiresPrescription = model.RequiresPrescription,
                CategoryId = model.CategoryId,
                BranchInventories = new List<BranchInventory>()
            };

            foreach (var inventoryModel in model.BranchInventories)
            {
                var inventory = new BranchInventory
                {
                    BranchId = inventoryModel.BranchId,
                    Batches = new List<MedicineBatch>()
                };

                foreach (var batchModel in inventoryModel.Batches)
                {
                    inventory.Batches.Add(new MedicineBatch
                    {
                        BatchNumber = batchModel.BatchNumber.Trim(),
                        ExpiryDate = batchModel.ExpiryDate!.Value,
                        Quantity = batchModel.Quantity,
                        ReservedQuantity = 0
                    });
                }

                medicine.BranchInventories.Add(inventory);
            }

            if (model.ImageFile != null)
            {
                medicine.ImageUrl = await SaveImageAsync(model.ImageFile);
            }

            await _medicineService.AddAsync(medicine);

            TempData["SuccessMessage"] =
                "Medicine added successfully.";

            return RedirectToAction("Medicines", "Admin");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var medicine = await _medicineService.GetByIdAsync(id);

            if (medicine == null)
                return NotFound();

            var model = new MedicineViewModel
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
                CategoryId = medicine.CategoryId
            };

            await LoadFormDataAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MedicineViewModel model)
        {
            var medicine = await _medicineService.GetByIdAsync(model.Id);

            if (medicine == null)
                return NotFound();

            var branches = await _branchService.GetAllAsync();

            ValidateInventoryInput(
                model,
                branches.Select(b => b.Id).ToHashSet());

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Please check the submitted medicine and inventory details.";

                return RedirectToAction("Medicines", "Admin");
            }

            medicine.Name = model.Name;
            medicine.Description = model.Description;
            medicine.Price = model.Price;
            medicine.IsActive = model.IsActive;
            medicine.Barcode = model.Barcode;
            medicine.DosageForm = model.DosageForm;
            medicine.RequiresPrescription = model.RequiresPrescription;
            medicine.CategoryId = model.CategoryId;

            if (model.ImageFile != null)
            {
                medicine.ImageUrl = await SaveImageAsync(model.ImageFile);
            }

            var existingInventories = medicine.BranchInventories.ToList();

            foreach (var inventoryModel in model.BranchInventories)
            {
                BranchInventory inventory;

                if (inventoryModel.Id == 0)
                {
                    inventory = new BranchInventory
                    {
                        BranchId = inventoryModel.BranchId,
                        Batches = new List<MedicineBatch>()
                    };

                    medicine.BranchInventories.Add(inventory);
                }
                else
                {
                    inventory = existingInventories.FirstOrDefault(
                        item => item.Id == inventoryModel.Id
                    );

                    if (inventory == null)
                    {
                        ModelState.AddModelError(
                            "",
                            "An inventory record does not belong to this medicine.");

                        TempData["ErrorMessage"] =
                            "The submitted inventory data is invalid.";

                        return RedirectToAction("Medicines", "Admin");
                    }

                    inventory.BranchId = inventoryModel.BranchId;
                }

                foreach (var batchModel in inventoryModel.Batches)
                {
                    if (batchModel.Id == 0)
                    {
                        inventory.Batches.Add(new MedicineBatch
                        {
                            BatchNumber = batchModel.BatchNumber.Trim(),
                            ExpiryDate = batchModel.ExpiryDate!.Value,
                            Quantity = batchModel.Quantity,
                            ReservedQuantity = 0
                        });

                        continue;
                    }

                    var existingBatch = inventory.Batches.FirstOrDefault(
                        batch => batch.Id == batchModel.Id
                    );

                    if (existingBatch == null)
                    {
                        TempData["ErrorMessage"] =
                            "A submitted batch does not belong to the selected inventory.";

                        return RedirectToAction("Medicines", "Admin");
                    }

                    if (batchModel.Quantity < existingBatch.ReservedQuantity)
                    {
                        TempData["ErrorMessage"] =
                            $"Batch {existingBatch.BatchNumber} cannot have a quantity lower than its reserved quantity.";

                        return RedirectToAction("Medicines", "Admin");
                    }

                    existingBatch.BatchNumber = batchModel.BatchNumber.Trim();
                    existingBatch.ExpiryDate = batchModel.ExpiryDate!.Value;
                    existingBatch.Quantity = batchModel.Quantity;

                    // ReservedQuantity is intentionally preserved from the database.
                }
            }

            await _medicineService.UpdateAsync(medicine);

            TempData["SuccessMessage"] =
                "Medicine updated successfully.";

            return RedirectToAction("Medicines", "Admin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var medicine = await _medicineService.GetByIdAsync(id);

            if (medicine == null)
                return NotFound();

            try
            {
                await _medicineService.DeleteAsync(id);

                TempData["SuccessMessage"] =
                    "Medicine deleted successfully.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] =
                    "Cannot delete this medicine because it is associated with inventory or orders.";
            }

            return RedirectToAction("Medicines", "Admin");
        }

        private void ValidateInventoryInput(
            MedicineViewModel model,
            HashSet<int> validBranchIds)
        {
            if (model.BranchInventories == null ||
                model.BranchInventories.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(model.BranchInventories),
                    "At least one branch is required.");

                return;
            }

            var selectedBranchIds = model.BranchInventories
                .Select(inventory => inventory.BranchId)
                .ToList();

            if (selectedBranchIds.Any(id => !validBranchIds.Contains(id)))
            {
                ModelState.AddModelError(
                    nameof(model.BranchInventories),
                    "One or more selected branches are invalid.");
            }

            if (selectedBranchIds.Distinct().Count() != selectedBranchIds.Count)
            {
                ModelState.AddModelError(
                    nameof(model.BranchInventories),
                    "A branch cannot be selected more than once.");
            }

            foreach (var inventory in model.BranchInventories)
            {
                if (inventory.Batches == null ||
                    inventory.Batches.Count == 0)
                {
                    ModelState.AddModelError(
                        nameof(model.BranchInventories),
                        "Every branch must have at least one batch.");

                    continue;
                }

                foreach (var batch in inventory.Batches)
                {
                    if (string.IsNullOrWhiteSpace(batch.BatchNumber))
                    {
                        ModelState.AddModelError(
                            nameof(batch.BatchNumber),
                            "Batch number is required.");
                    }

                    if (!batch.ExpiryDate.HasValue)
                    {
                        ModelState.AddModelError(
                            nameof(batch.ExpiryDate),
                            "Expiry date is required.");
                    }
                    else if (batch.Id == 0 &&
                             batch.ExpiryDate.Value.Date <= DateTime.Today)
                    {
                        ModelState.AddModelError(
                            nameof(batch.ExpiryDate),
                            "New batches must have a future expiry date.");
                    }

                    if (batch.Quantity < 0 || batch.Quantity > 100000)
                    {
                        ModelState.AddModelError(
                            nameof(batch.Quantity),
                            "Batch quantity must be between 0 and 100000.");
                    }
                }
            }

            if (model.ImageFile != null)
            {
                ValidateImage(model.ImageFile);
            }
        }

        private void ValidateImage(IFormFile image)
        {
            var extension = Path.GetExtension(image.FileName)
                .ToLowerInvariant();

            if (!AllowedImageExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    "ImageFile",
                    "Only JPG, JPEG, PNG and WEBP images are allowed.");
            }

            if (image.Length == 0 || image.Length > MaxImageSize)
            {
                ModelState.AddModelError(
                    "ImageFile",
                    "Image size must be greater than 0 and not exceed 5 MB.");
            }
        }

        private async Task<string> SaveImageAsync(IFormFile image)
        {
            var extension = Path.GetExtension(image.FileName)
                .ToLowerInvariant();

            var fileName = $"{Guid.NewGuid()}{extension}";

            var imagesFolder = Path.Combine(
                _environment.WebRootPath,
                "images",
                "medicines");

            Directory.CreateDirectory(imagesFolder);

            var filePath = Path.Combine(imagesFolder, fileName);

            await using var stream = new FileStream(
                filePath,
                FileMode.Create);

            await image.CopyToAsync(stream);

            return $"/images/medicines/{fileName}";
        }

        private async Task LoadFormDataAsync()
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Branches = await _branchService.GetAllAsync();
        }
    }
}
