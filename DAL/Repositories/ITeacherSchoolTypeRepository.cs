using DAL.Models;

namespace DAL.Repositories
{
    public interface ITeacherSchoolTypeRepository
    {
        Task<TeacherSchoolType?> GetAsync(int teacherId, int schoolTypeId);
        Task<List<TeacherSchoolType>> GetAllAsync();
        Task<List<TeacherSchoolType>> GetByTeacherIdAsync(int teacherId);
        Task<TeacherSchoolType> AddAsync(TeacherSchoolType item);
        Task<bool> DeleteAsync(int teacherId, int schoolTypeId);
    }
}