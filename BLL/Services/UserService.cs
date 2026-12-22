using AutoMapper;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repository, ITokenService tokenService, IMapper mapper)
        {
            _repository = repository;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            return _mapper.Map<UserDto?>(user);
        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            var users = await _repository.GetAllAsync();
            return _mapper.Map<List<UserDto>>(users);
        }

        public async Task<LoginResponseDto?> LoginAsync(UserLoginDto dto)
        {
            var user = await _repository.GetByUsernameAsync(dto.Username);
            if (user == null || !user.IsActive)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            var userDto = _mapper.Map<UserDto>(user);
            return new LoginResponseDto
            {
                Token = _tokenService.CreateToken(userDto),
                User = userDto
            };
        }
    }
}