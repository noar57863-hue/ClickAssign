using DTO;

namespace BLL.Services
{
    public interface ITeacherSubjectService
    {
        Task<TeacherSubjectDto?> GetAsync(int teacherId, int subjectId);
        Task<List<TeacherSubjectDto>> GetAllAsync();
        Task<List<TeacherSubjectDto>> GetByTeacherIdAsync(int teacherId);
        Task<TeacherSubjectDto> AddAsync(TeacherSubjectPostDto dto);
    }
}