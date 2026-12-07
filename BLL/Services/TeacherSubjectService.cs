using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class TeacherSubjectService : ITeacherSubjectService
    {
        private readonly ITeacherSubjectRepository _repository;
        private readonly IMapper _mapper;

        public TeacherSubjectService(ITeacherSubjectRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<TeacherSubjectDto?> GetAsync(int teacherId, int subjectId)
        {
            var item = await _repository.GetAsync(teacherId, subjectId);
            return _mapper.Map<TeacherSubjectDto?>(item);
        }

        public async Task<List<TeacherSubjectDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return _mapper.Map<List<TeacherSubjectDto>>(items);
        }

        public async Task<List<TeacherSubjectDto>> GetByTeacherIdAsync(int teacherId)
        {
            var items = await _repository.GetByTeacherIdAsync(teacherId);
            return _mapper.Map<List<TeacherSubjectDto>>(items);
        }

        public async Task<TeacherSubjectDto> AddAsync(TeacherSubjectPostDto dto)
        {
            var item = _mapper.Map<TeacherSubject>(dto);
            var added = await _repository.AddAsync(item);
            return _mapper.Map<TeacherSubjectDto>(added);
        }
    }
}