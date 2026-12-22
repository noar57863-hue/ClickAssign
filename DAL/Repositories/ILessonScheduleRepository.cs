using DAL.Models;

namespace DAL.Repositories
{
    public interface ILessonScheduleRepository
    {
        Task<LessonSchedule?> GetByIdAsync(int id);
        Task<List<LessonSchedule>> GetAllAsync();
        Task<List<LessonSchedule>> GetByRequestIdAsync(int requestId);
        Task<LessonSchedule> AddAsync(LessonSchedule lesson);
        Task UpdateAsync(LessonSchedule lesson);
        Task<bool> DeleteAsync(int id);
    }
}