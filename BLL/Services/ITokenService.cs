using DTO;

namespace BLL.Services
{
    public interface ITokenService
    {
        string CreateToken(UserDto user);
    }
}
