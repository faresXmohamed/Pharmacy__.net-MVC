
using System;
using System.ComponentModel.DataAnnotations;

namespace Pharmacy.ViewModels
{
    public class MedicineBatchViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string BatchNumber { get; set; } = string.Empty;

        [Required]
        public DateTime? ExpiryDate { get; set; }

        [Required]
        [Range(0, 100000)]
        public int Quantity { get; set; }

        public int ReservedQuantity { get; set; }
    }
}
