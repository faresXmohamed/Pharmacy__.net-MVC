
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pharmacy.ViewModels
{
    public class BranchInventoryViewModel
    {
        public int Id { get; set; }

        [Required]
        public int BranchId { get; set; }

        public string? BranchName { get; set; }

        public List<MedicineBatchViewModel> Batches { get; set; } = new();
    }
}
