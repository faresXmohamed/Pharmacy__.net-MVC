using Microsoft.EntityFrameworkCore;
using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;
using Pharmacy.DAL.Context;


namespace Pharmacy.DAL.Repositories
{
    public class BranchInventoryRepository : IBranchInventoryRepository
    {
        private readonly PharmacyDbContext _context;

        public BranchInventoryRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BranchInventory>> GetAllAsync()
        {
            return await _context.BranchInventories
                .Include(i => i.Branch)
                .Include(i => i.Medicine)
                .ToListAsync();
        }

        public async Task<BranchInventory?> GetByIdAsync(int id)
        {
            return await _context.BranchInventories
                .Include(i => i.Branch)
                .Include(i => i.Medicine)
                .Include(i => i.Batches)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<BranchInventory?> GetByBranchAndMedicineAsync(
            int branchId,
            int medicineId)
        {
            return await _context.BranchInventories
                .Include(i => i.Batches)
                .FirstOrDefaultAsync(i =>
                    i.BranchId == branchId &&
                    i.MedicineId == medicineId);
        }

        public async Task AddAsync(BranchInventory inventory)
        {
            await _context.BranchInventories.AddAsync(inventory);
        }

        public async Task UpdateAsync(BranchInventory inventory)
        {
            _context.BranchInventories.Update(inventory);
        }

        public async Task DeleteAsync(int id)
        {
            var inventory = await GetByIdAsync(id);

            if (inventory != null)
            {
                _context.BranchInventories.Remove(inventory);
            }
        }
    }
}
