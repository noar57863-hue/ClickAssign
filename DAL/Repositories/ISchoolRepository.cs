using DAL.Models;

namespace DAL.Repositories
{
    public interface ISchoolRepository
    {
        Task<School?> GetByIdAsync(int id);
        Task<List<School>> GetAllAsync();
        Task<List<School>> GetByManagerIdAsync(int managerId);
        Task<School?> GetByManagerAndNameAsync(int managerId, string name);
        Task<School> AddAsync(School school);
        Task UpdateAsync(School school);
        Task<bool> DeleteAsync(int id);
    }
}