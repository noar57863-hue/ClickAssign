using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class ManagerService : IManagerService
    {
        private readonly IManagerRepository _repository;
        private readonly IMapper _mapper;

        public ManagerService(IManagerRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ManagerDto?> GetByIdAsync(int id)
        {
            var manager = await _repository.GetByIdAsync(id);
            return _mapper.Map<ManagerDto?>(manager);
        }

        public async Task<List<ManagerDto>> GetAllAsync()
        {
            var managers = await _repository.GetAllAsync();
            return _mapper.Map<List<ManagerDto>>(managers);
        }

        public async Task<ManagerDto> AddAsync(ManagerPostDto dto)
        {
            var manager = _mapper.Map<Manager>(dto);
            manager.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var added = await _repository.AddAsync(manager);
            return _mapper.Map<ManagerDto>(added);
        }
    }
}