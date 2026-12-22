using DTO;

namespace BLL.Services
{
    public interface ISchoolTypeService
    {
        Task<SchoolTypeDto?> GetByIdAsync(int id);
        Task<List<SchoolTypeDto>> GetAllAsync();
        Task<SchoolTypeDto> AddAsync(SchoolTypePostDto dto);
    }
}