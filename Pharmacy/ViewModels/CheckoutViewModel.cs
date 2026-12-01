using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Pharmacy.ViewModels
{
    public class CheckoutViewModel
    {
        [Required]
        [StringLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public int? BranchId { get; set; }

        public List<SelectListItem> Branches { get; set; } = new();

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Area { get; set; } = string.Empty;

        [Required]
        public string StreetAddress { get; set; } = string.Empty;

        public string? BuildingNumber { get; set; }

        public string? ApartmentNumber { get; set; }

        public string? DeliveryNotes { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = "CashOnDelivery";

        public List<CheckoutItemViewModel> Items { get; set; } = new();

        public decimal SubTotal { get; set; }

        public decimal DeliveryFee { get; set; }

        public decimal Total { get; set; }
    }

    public class CheckoutItemViewModel
    {
        public string MedicineName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Total { get; set; }
    }
}