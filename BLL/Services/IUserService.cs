using DTO;

namespace BLL.Services
{
    public interface IUserService
    {
        Task<UserDto?> GetByIdAsync(int id);
        Task<List<UserDto>> GetAllAsync();
        Task<UserDto?> LoginAsync(UserLoginDto dto);
    }
}