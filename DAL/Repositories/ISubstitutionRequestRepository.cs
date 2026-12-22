using DAL.Models;

namespace DAL.Repositories
{
    public interface ISubstitutionRequestRepository
    {
        Task<SubstitutionRequest?> GetByIdAsync(int id);
        Task<List<SubstitutionRequest>> GetAllAsync();
        Task<List<SubstitutionRequest>> GetBySchoolIdAsync(int schoolId);
        Task<List<SubstitutionRequest>> GetByManagerIdAsync(int managerId);
        Task<SubstitutionRequest> AddAsync(SubstitutionRequest request);
        Task UpdateAsync(SubstitutionRequest request);
        Task<bool> DeleteAsync(int id);
    }
}