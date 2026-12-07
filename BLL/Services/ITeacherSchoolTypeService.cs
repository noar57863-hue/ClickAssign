using DTO;

namespace BLL.Services
{
    public interface ITeacherSchoolTypeService
    {
        Task<TeacherSchoolTypeDto?> GetAsync(int teacherId, int schoolTypeId);
        Task<List<TeacherSchoolTypeDto>> GetAllAsync();
        Task<List<TeacherSchoolTypeDto>> GetByTeacherIdAsync(int teacherId);
        Task<TeacherSchoolTypeDto> AddAsync(TeacherSchoolTypePostDto dto);
    }
}