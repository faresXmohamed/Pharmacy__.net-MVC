using Pharmacy.BLL.Entities;

namespace Pharmacy.ViewModels
{
    public class HomeViewModel
    {
        public List<Medicine> Medicines { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }
}