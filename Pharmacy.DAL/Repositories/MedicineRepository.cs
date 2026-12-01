using Microsoft.EntityFrameworkCore;
using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;
using Pharmacy.DAL.Context;

namespace Pharmacy.DAL.Repositories
{
    public class MedicineRepository : IMedicineRepository
    {
        private readonly PharmacyDbContext _context;

        public MedicineRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<List<Medicine>> GetAllAsync()
        {
            return await _context.Medicines
                .Where(m => m.IsActive)
                .Include(m => m.Category)
                .Include(m => m.BranchInventories)
                    .ThenInclude(bi => bi.Branch)
                .Include(m => m.BranchInventories)
                    .ThenInclude(bi => bi.Batches)
                .ToListAsync();
        }

        public async Task<Medicine?> GetByIdAsync(int id)
        {
            return await _context.Medicines
                .Include(m => m.Category)
                .Include(m => m.BranchInventories)
                    .ThenInclude(bi => bi.Branch)
                .Include(m => m.BranchInventories)
                    .ThenInclude(bi => bi.Batches)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AddAsync(Medicine medicine)
        {
            await _context.Medicines.AddAsync(medicine);
        }

        public Task UpdateAsync(Medicine medicine)
        {
            if (_context.Entry(medicine).State == EntityState.Detached)
            {
                _context.Medicines.Update(medicine);
            }

            return Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var medicine = await _context.Medicines
                .Include(m => m.BranchInventories)
                    .ThenInclude(bi => bi.Batches)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medicine == null)
                return;

            foreach (var inventory in medicine.BranchInventories)
            {
                _context.MedicineBatches.RemoveRange(inventory.Batches);
            }

            _context.BranchInventories.RemoveRange(medicine.BranchInventories);

            _context.Medicines.Remove(medicine);
        }
    }
}
