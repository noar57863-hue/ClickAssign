using DAL.Models;

namespace DAL.Repositories
{
    public interface ISubjectRepository
    {
        Task<Subject?> GetByIdAsync(int id);
        Task<List<Subject>> GetAllAsync();
        Task<Subject?> GetByNameAsync(string name);
        Task<Subject> AddAsync(Subject subject);
        Task UpdateAsync(Subject subject);
        Task<bool> DeleteAsync(int id);
    }
}