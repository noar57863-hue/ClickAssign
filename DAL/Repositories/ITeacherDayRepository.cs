using DAL.Models;

namespace DAL.Repositories
{
    public interface ITeacherDayRepository
    {
        Task<TeacherDay?> GetByIdAsync(int id);
        Task<List<TeacherDay>> GetAllAsync();
        Task<TeacherDay> AddAsync(TeacherDay teacherDay);
        Task UpdateAsync(TeacherDay teacherDay);
        Task<bool> DeleteAsync(int id);
        Task<List<TeacherDay>> GetByTeacherIdAsync(int teacherId);
    }
}