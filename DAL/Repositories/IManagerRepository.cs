using DAL.Models;

namespace DAL.Repositories
{
    public interface IManagerRepository
    {
        Task<Manager?> GetByIdAsync(int id);
        Task<List<Manager>> GetAllAsync();
        Task<Manager> AddAsync(Manager manager);
        Task UpdateAsync(Manager manager);
        Task<bool> DeleteAsync(int id);
        Task<Manager?> GetByUsernameAsync(string username);
    }
}