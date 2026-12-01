using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;

namespace Pharmacy.BLL.Services
{
    public class BranchInventoryService : IBranchInventoryService
    {
        private readonly IBranchInventoryRepository _inventoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BranchInventoryService(
            IBranchInventoryRepository inventoryRepository,
            IUnitOfWork unitOfWork)
        {
            _inventoryRepository = inventoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<BranchInventory>> GetAllAsync()
        {
            return await _inventoryRepository.GetAllAsync();
        }

        public async Task<BranchInventory?> GetByIdAsync(int id)
        {
            return await _inventoryRepository.GetByIdAsync(id);
        }

        public async Task<BranchInventory?> GetByBranchAndMedicineAsync(
            int branchId,
            int medicineId)
        {
            return await _inventoryRepository.GetByBranchAndMedicineAsync(
                branchId, medicineId);
        }

        public async Task AddAsync(BranchInventory inventory)
        {
            await _inventoryRepository.AddAsync(inventory);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(BranchInventory inventory)
        {
            await _inventoryRepository.UpdateAsync(inventory);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _inventoryRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}