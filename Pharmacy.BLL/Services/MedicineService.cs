using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;

namespace Pharmacy.BLL.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _medicineRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MedicineService(
            IMedicineRepository medicineRepository,
            IUnitOfWork unitOfWork)
        {
            _medicineRepository = medicineRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Medicine>> GetAllAsync()
        {
            return await _medicineRepository.GetAllAsync();
        }

        public async Task<Medicine?> GetByIdAsync(int id)
        {
            return await _medicineRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(Medicine medicine)
        {
            await _medicineRepository.AddAsync(medicine);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(Medicine medicine)
        {
            await _medicineRepository.UpdateAsync(medicine);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _medicineRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
