using DAL.Models;

namespace DAL.Repositories
{
    public interface ITeacherSubjectRepository
    {
        Task<TeacherSubject?> GetAsync(int teacherId, int subjectId);
        Task<List<TeacherSubject>> GetAllAsync();
        Task<List<TeacherSubject>> GetByTeacherIdAsync(int teacherId);
        Task<TeacherSubject> AddAsync(TeacherSubject item);
        Task<bool> DeleteAsync(int teacherId, int subjectId);
    }
}