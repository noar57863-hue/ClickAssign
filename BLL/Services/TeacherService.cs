using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _repository;
        private readonly IImageService _imageService;
        private readonly IMapper _mapper;

        public TeacherService(ITeacherRepository repository, IImageService imageService, IMapper mapper)
        {
            _repository = repository;
            _imageService = imageService;
            _mapper = mapper;
        }

        public async Task<TeacherDto?> GetByIdAsync(int id)
        {
            var teacher = await _repository.GetByIdAsync(id);
            return _mapper.Map<TeacherDto?>(teacher);
        }

        public async Task<List<TeacherDto>> GetAllAsync()
        {
            var teachers = await _repository.GetAllAsync();
            return _mapper.Map<List<TeacherDto>>(teachers);
        }

        public async Task<TeacherDto> AddAsync(TeacherPostDto teacherDto)
        {
            var teacher = _mapper.Map<Teacher>(teacherDto);
            teacher.PasswordHash = BCrypt.Net.BCrypt.HashPassword(teacherDto.Password);

            if (teacherDto.ImageFile != null)
                teacher.Image = await _imageService.SaveAsync(teacherDto.ImageFile);

            try
            {
                var added = await _repository.AddAsync(teacher);
                return _mapper.Map<TeacherDto>(added);
            }
            catch
            {
                // אם השמירה במסד נכשלה, לא משאירים קובץ יתום
                if (teacher.Image != null)
                    _imageService.Delete(teacher.Image);
                throw;
            }
        }

        public async Task<List<TeacherDto>> GetLookingForWorkAsync()
        {
            var teachers = await _repository.GetLookingForWorkAsync();
            return _mapper.Map<List<TeacherDto>>(teachers);
        }
    }
}