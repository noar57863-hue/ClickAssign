using DTO;

namespace BLL.Services
{
    public interface ITeacherService
    {
        Task<TeacherDto?> GetByIdAsync(int id);
        Task<List<TeacherDto>> GetAllAsync();
        Task<TeacherDto> AddAsync(TeacherPostDto teacherDto);
        Task<List<TeacherDto>> GetLookingForWorkAsync();
    }
}
