using Pharmacy.BLL.Entities;

namespace Pharmacy.BLL.Interfaces
{
    public interface IMedicineService
    {
        Task<List<Medicine>> GetAllAsync();
        Task<Medicine?> GetByIdAsync(int id);
        Task AddAsync(Medicine medicine);
        Task UpdateAsync(Medicine medicine);
        Task DeleteAsync(int id);
    }
}