
namespace Pharmacy.ViewModels
{
    public class LowStockMedicineViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int AvailableQuantity { get; set; }

        public bool IsOutOfStock { get; set; }
    }
}
