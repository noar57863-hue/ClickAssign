using DTO;

namespace BLL.Services
{
    public interface ITeacherDayService
    {
        Task<TeacherDayDto?> GetByIdAsync(int id);
        Task<List<TeacherDayDto>> GetAllAsync();
        Task<List<TeacherDayDto>> GetByTeacherIdAsync(int teacherId);
        Task<TeacherDayDto> AddAsync(TeacherDayPostDto dto);
    }
}