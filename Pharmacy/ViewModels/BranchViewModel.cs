
using System.ComponentModel.DataAnnotations;

namespace Pharmacy.ViewModels
{
    public class BranchViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Range(-90, 90)]
        public decimal Latitude { get; set; }

        [Range(-180, 180)]
        public decimal Longitude { get; set; }

        public bool DeliveryAvailable { get; set; }

        [Range(typeof(decimal), "0", "1000")]
        public decimal DeliveryRadiusKm { get; set; }

        [Range(typeof(decimal), "0", "100000")]
        public decimal DeliveryFee { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
