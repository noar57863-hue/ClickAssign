using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class SchoolService : ISchoolService
    {
        private readonly ISchoolRepository _repository;
        private readonly ISchoolTypeRepository _schoolTypeRepository;
        private readonly IManagerRepository _managerRepository;
        private readonly IMapper _mapper;

        public SchoolService(
            ISchoolRepository repository,
            ISchoolTypeRepository schoolTypeRepository,
            IManagerRepository managerRepository,
            IMapper mapper)
        {
            _repository = repository;
            _schoolTypeRepository = schoolTypeRepository;
            _managerRepository = managerRepository;
            _mapper = mapper;
        }

        public async Task<SchoolDto?> GetByIdAsync(int id)
        {
            var school = await _repository.GetByIdAsync(id);
            return _mapper.Map<SchoolDto?>(school);
        }

        public async Task<List<SchoolDto>> GetAllAsync()
        {
            var schools = await _repository.GetAllAsync();
            return _mapper.Map<List<SchoolDto>>(schools);
        }

        public async Task<List<SchoolDto>> GetByManagerIdAsync(int managerId)
        {
            var schools = await _repository.GetByManagerIdAsync(managerId);
            return _mapper.Map<List<SchoolDto>>(schools);
        }

        public async Task<SchoolDto> AddAsync(SchoolPostDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("חובה להזין שם למוסד");

            if (string.IsNullOrWhiteSpace(dto.City))
                throw new ArgumentException("חובה להזין עיר");

            if (await _schoolTypeRepository.GetByIdAsync(dto.SchoolTypeId) == null)
                throw new ArgumentException("סוג המוסד שנבחר לא קיים");

            if (await _managerRepository.GetByIdAsync(dto.ManagerId) == null)
                throw new ArgumentException("המנהל שנבחר לא קיים");

            dto.Name = dto.Name.Trim();
            dto.City = dto.City.Trim();
            dto.Address = dto.Address?.Trim() ?? string.Empty;

            var existing = await _repository.GetByManagerAndNameAsync(dto.ManagerId, dto.Name);
            if (existing != null)
                throw new InvalidOperationException("למנהל הזה כבר יש מוסד בשם הזה");

            var school = _mapper.Map<School>(dto);
            var added = await _repository.AddAsync(school);
            return _mapper.Map<SchoolDto>(added);
        }
    }
}