using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _repository;
        private readonly IMapper _mapper;

        public SubjectService(ISubjectRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<SubjectDto?> GetByIdAsync(int id)
        {
            var subject = await _repository.GetByIdAsync(id);
            return _mapper.Map<SubjectDto?>(subject);
        }

        public async Task<List<SubjectDto>> GetAllAsync()
        {
            var subjects = await _repository.GetAllAsync();
            return _mapper.Map<List<SubjectDto>>(subjects);
        }

        public async Task<SubjectDto> AddAsync(SubjectPostDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("חובה להזין שם למקצוע");

            dto.Name = dto.Name.Trim();

            var existing = await _repository.GetByNameAsync(dto.Name);
            if (existing != null)
                throw new InvalidOperationException("מקצוע בשם הזה כבר קיים");

            var subject = _mapper.Map<Subject>(dto);
            var added = await _repository.AddAsync(subject);
            return _mapper.Map<SubjectDto>(added);
        }
    }
}