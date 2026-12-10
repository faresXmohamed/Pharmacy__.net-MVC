
using Pharmacy.BLL.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pharmacy.BLL.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();

        Task<Category?> GetByIdAsync(int id);

        Task AddAsync(Category category);

        Task UpdateAsync(Category category);

        Task DeleteAsync(int id);
    }
}

