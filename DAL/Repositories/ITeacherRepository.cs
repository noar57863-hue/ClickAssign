using DAL.Models;

namespace DAL.Repositories
{
    public interface ITeacherRepository
    {
        Task<Teacher?> GetByIdAsync(int id);
        Task<List<Teacher>> GetAllAsync();
        Task<Teacher> AddAsync(Teacher teacher);
        Task UpdateAsync(Teacher teacher);
        Task<bool> DeleteAsync(int id);
        Task<List<Teacher>> GetLookingForWorkAsync();
    }
}
