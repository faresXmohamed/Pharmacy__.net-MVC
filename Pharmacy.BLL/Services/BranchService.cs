using Pharmacy.BLL.Entities;
using Pharmacy.BLL.Interfaces;

namespace Pharmacy.BLL.Services
{
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _branchRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BranchService(
            IBranchRepository branchRepository,
            IUnitOfWork unitOfWork)
        {
            _branchRepository = branchRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Branch>> GetAllAsync()
        {
            return await _branchRepository.GetAllAsync();
        }

        public async Task<Branch?> GetByIdAsync(int id)
        {
            return await _branchRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(Branch branch)
        {
            await _branchRepository.AddAsync(branch);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(Branch branch)
        {
            await _branchRepository.UpdateAsync(branch);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _branchRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
