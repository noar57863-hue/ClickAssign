using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class SchoolTypeService : ISchoolTypeService
    {
        private readonly ISchoolTypeRepository _repository;
        private readonly IMapper _mapper;

        public SchoolTypeService(ISchoolTypeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<SchoolTypeDto?> GetByIdAsync(int id)
        {
            var schoolType = await _repository.GetByIdAsync(id);
            return _mapper.Map<SchoolTypeDto?>(schoolType);
        }

        public async Task<List<SchoolTypeDto>> GetAllAsync()
        {
            var schoolTypes = await _repository.GetAllAsync();
            return _mapper.Map<List<SchoolTypeDto>>(schoolTypes);
        }

        public async Task<SchoolTypeDto> AddAsync(SchoolTypePostDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("חובה להזין שם לסוג המוסד");

            dto.Name = dto.Name.Trim();

            var existing = await _repository.GetByNameAsync(dto.Name);
            if (existing != null)
                throw new InvalidOperationException("סוג מוסד בשם הזה כבר קיים");

            var schoolType = _mapper.Map<SchoolType>(dto);
            var added = await _repository.AddAsync(schoolType);
            return _mapper.Map<SchoolTypeDto>(added);
        }
    }
}