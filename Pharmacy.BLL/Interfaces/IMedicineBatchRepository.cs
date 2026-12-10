using Pharmacy.BLL.Entities;

namespace Pharmacy.BLL.Interfaces
{
    public interface IMedicineBatchRepository
    {
        Task<IEnumerable<MedicineBatch>> GetAllAsync();

        Task<MedicineBatch?> GetByIdAsync(int id);

        Task<IEnumerable<MedicineBatch>> GetByInventoryIdAsync(
            int branchInventoryId);

        Task AddAsync(MedicineBatch batch);

        Task UpdateAsync(MedicineBatch batch);

        Task DeleteAsync(int id);
    }
}
