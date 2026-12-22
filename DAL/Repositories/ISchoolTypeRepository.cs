using DAL.Models;

namespace DAL.Repositories
{
    public interface ISchoolTypeRepository
    {
        Task<SchoolType?> GetByIdAsync(int id);
        Task<List<SchoolType>> GetAllAsync();
        Task<SchoolType?> GetByNameAsync(string name);
        Task<SchoolType> AddAsync(SchoolType schoolType);
        Task UpdateAsync(SchoolType schoolType);
        Task<bool> DeleteAsync(int id);
    }
}
