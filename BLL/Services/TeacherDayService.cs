using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class TeacherDayService : ITeacherDayService
    {
        private readonly ITeacherDayRepository _repository;
        private readonly IMapper _mapper;

        public TeacherDayService(ITeacherDayRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<TeacherDayDto?> GetByIdAsync(int id)
        {
            var day = await _repository.GetByIdAsync(id);
            return _mapper.Map<TeacherDayDto?>(day);
        }

        public async Task<List<TeacherDayDto>> GetAllAsync()
        {
            var days = await _repository.GetAllAsync();
            return _mapper.Map<List<TeacherDayDto>>(days);
        }

        public async Task<List<TeacherDayDto>> GetByTeacherIdAsync(int teacherId)
        {
            var days = await _repository.GetByTeacherIdAsync(teacherId);
            return _mapper.Map<List<TeacherDayDto>>(days);
        }

        public async Task<TeacherDayDto> AddAsync(TeacherDayPostDto dto)
        {
            var day = _mapper.Map<TeacherDay>(dto);
            var added = await _repository.AddAsync(day);
            return _mapper.Map<TeacherDayDto>(added);
        }
    }
}