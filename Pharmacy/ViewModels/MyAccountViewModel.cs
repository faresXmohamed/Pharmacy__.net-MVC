
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Pharmacy.ViewModels
{
    public class MyAccountViewModel
    {
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        public IFormFile? ProfileImage { get; set; }

        public string? ProfileImagePath { get; set; }

        [Display(Name = "Street Address")]
        public string Street { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Area { get; set; } = string.Empty;

        public string? Building { get; set; }

        [Display(Name = "Apartment Number")]
        public string? ApartmentNumber { get; set; }

        public string? AdditionalDetails { get; set; }
    }
}
