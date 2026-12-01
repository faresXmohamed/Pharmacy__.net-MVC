using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;

namespace Pharmacy.BLL.Services
{
    public class MedicineBatchService : IMedicineBatchService
    {
        private readonly IMedicineBatchRepository _batchRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MedicineBatchService(
            IMedicineBatchRepository batchRepository,
            IUnitOfWork unitOfWork)
        {
            _batchRepository = batchRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MedicineBatch>> GetAllAsync()
        {
            return await _batchRepository.GetAllAsync();
        }

        public async Task<MedicineBatch?> GetByIdAsync(int id)
        {
            return await _batchRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<MedicineBatch>> GetByInventoryIdAsync(
            int branchInventoryId)
        {
            return await _batchRepository.GetByInventoryIdAsync(
                branchInventoryId);
        }

        public async Task AddAsync(MedicineBatch batch)
        {
            await _batchRepository.AddAsync(batch);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(MedicineBatch batch)
        {
            await _batchRepository.UpdateAsync(batch);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _batchRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
