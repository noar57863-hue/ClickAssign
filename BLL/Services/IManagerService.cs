using DTO;

namespace BLL.Services
{
    public interface IManagerService
    {
        Task<ManagerDto?> GetByIdAsync(int id);
        Task<List<ManagerDto>> GetAllAsync();
        Task<ManagerDto> AddAsync(ManagerPostDto dto);
    }
}