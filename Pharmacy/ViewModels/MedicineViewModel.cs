
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pharmacy.ViewModels
{
    public class MedicineViewModel
    {
        public int Id { get; set; }

        public string FormMode { get; set; } = "Create";

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, 999999)]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }

        public bool IsActive { get; set; } = true;

        [StringLength(50)]
        public string? Barcode { get; set; }

        [StringLength(100)]
        public string? DosageForm { get; set; }

        public bool RequiresPrescription { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public List<BranchInventoryViewModel> BranchInventories { get; set; } = new();
    }
}
