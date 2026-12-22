using DTO;

namespace BLL.Services
{
    public interface ISchoolService
    {
        Task<SchoolDto?> GetByIdAsync(int id);
        Task<List<SchoolDto>> GetAllAsync();
        Task<List<SchoolDto>> GetByManagerIdAsync(int managerId);
        Task<SchoolDto> AddAsync(SchoolPostDto dto);
    }
}