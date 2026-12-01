
using Microsoft.EntityFrameworkCore;
using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;
using Pharmacy.DAL.Context;

namespace Pharmacy.DAL.Repositories
{
    public class BranchRepository : IBranchRepository
    {
        private readonly PharmacyDbContext _context;

        public BranchRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Branch>> GetAllAsync()
        {
            return await _context.Branches
                .AsNoTracking()
                .OrderBy(b => b.Name)
                .ToListAsync();
        }

        public async Task<Branch?> GetByIdAsync(int id)
        {
            return await _context.Branches
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddAsync(Branch branch)
        {
            await _context.Branches.AddAsync(branch);
        }

        public async Task UpdateAsync(Branch branch)
        {
            _context.Branches.Update(branch);
        }

        public async Task DeleteAsync(int id)
        {
            var branch = await GetByIdAsync(id);

            if (branch == null)
                return;

            branch.IsActive = false;
        }
    }
}
