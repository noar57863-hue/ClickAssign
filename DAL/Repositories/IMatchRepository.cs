using DAL.Models;

namespace DAL.Repositories
{
    public interface IMatchRepository
    {
        Task<Match?> GetByIdAsync(int id);
        Task<List<Match>> GetAllAsync();
        Task<List<Match>> GetByRequestIdAsync(int requestId);
        Task<List<Match>> GetByTeacherIdAsync(int teacherId);
        Task<Match?> GetByRequestAndTeacherAsync(int requestId, int teacherId);
        Task<Match> AddAsync(Match match);
        Task UpdateAsync(Match match);
        Task<bool> DeleteAsync(int id);
    }
}