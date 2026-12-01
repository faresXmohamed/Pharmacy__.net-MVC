using Pharmacy.BLL.Entities;

namespace Pharmacy.BLL.Interfaces
{
    public interface IBranchInventoryService
    {
        Task<IEnumerable<BranchInventory>> GetAllAsync();

        Task<BranchInventory?> GetByIdAsync(int id);

        Task<BranchInventory?> GetByBranchAndMedicineAsync(
            int branchId,
            int medicineId);

        Task AddAsync(BranchInventory inventory);

        Task UpdateAsync(BranchInventory inventory);

        Task DeleteAsync(int id);
    }
}
