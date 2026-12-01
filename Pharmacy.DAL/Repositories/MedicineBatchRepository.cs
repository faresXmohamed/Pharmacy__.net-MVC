using Microsoft.EntityFrameworkCore;
using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;
using Pharmacy.DAL.Context;

namespace Pharmacy.DAL.Repositories
{
    public class MedicineBatchRepository : IMedicineBatchRepository
    {
        private readonly PharmacyDbContext _context;

        public MedicineBatchRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MedicineBatch>> GetAllAsync()
        {
            return await _context.MedicineBatches
                .Include(b => b.BranchInventory)
                .ToListAsync();
        }

        public async Task<MedicineBatch?> GetByIdAsync(int id)
        {
            return await _context.MedicineBatches
                .Include(b => b.BranchInventory)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<MedicineBatch>> GetByInventoryIdAsync(
            int branchInventoryId)
        {
            return await _context.MedicineBatches
                .Where(b => b.BranchInventoryId == branchInventoryId)
                .ToListAsync();
        }

        public async Task AddAsync(MedicineBatch batch)
        {
            await _context.MedicineBatches.AddAsync(batch);
        }

        public async Task UpdateAsync(MedicineBatch batch)
        {
            _context.MedicineBatches.Update(batch);
        }

        public async Task DeleteAsync(int id)
        {
            var batch = await GetByIdAsync(id);

            if (batch != null)
            {
                _context.MedicineBatches.Remove(batch);
            }
        }
    }
}
