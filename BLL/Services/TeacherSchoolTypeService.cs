using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class TeacherSchoolTypeService : ITeacherSchoolTypeService
    {
        private readonly ITeacherSchoolTypeRepository _repository;
        private readonly IMapper _mapper;

        public TeacherSchoolTypeService(ITeacherSchoolTypeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<TeacherSchoolTypeDto?> GetAsync(int teacherId, int schoolTypeId)
        {
            var item = await _repository.GetAsync(teacherId, schoolTypeId);
            return _mapper.Map<TeacherSchoolTypeDto?>(item);
        }

        public async Task<List<TeacherSchoolTypeDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return _mapper.Map<List<TeacherSchoolTypeDto>>(items);
        }

        public async Task<List<TeacherSchoolTypeDto>> GetByTeacherIdAsync(int teacherId)
        {
            var items = await _repository.GetByTeacherIdAsync(teacherId);
            return _mapper.Map<List<TeacherSchoolTypeDto>>(items);
        }

        public async Task<TeacherSchoolTypeDto> AddAsync(TeacherSchoolTypePostDto dto)
        {
            var item = _mapper.Map<TeacherSchoolType>(dto);
            var added = await _repository.AddAsync(item);
            return _mapper.Map<TeacherSchoolTypeDto>(added);
        }
    }
}