using Pharmacy.BLL.Entities;

namespace Pharmacy.BLL.Interfaces
{
    public interface IBranchRepository
    {
        Task<IEnumerable<Branch>> GetAllAsync();

        Task<Branch?> GetByIdAsync(int id);

        Task AddAsync(Branch branch);

        Task UpdateAsync(Branch branch);

        Task DeleteAsync(int id);
    }
}
